using System;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services;

public class ConversationService(
    MessagingContext context,
    IRoutingService routingService,
    ISentimentAnalyzer sentimentAnalyzer,
    IAutoResponder autoResponder,
    ClientHubSender clientHub,
    MessengerHubSender messengerHub,
    IMessageService messageService,
    IArchiveService archiveService,
    TriggerRuleRunner ruleRunner,
    WorkflowService workflowService,
    Lazy<WorkflowJobProcessor> workflowJobProcessor,
    ContactService contactService,
    BotProfileService botProfileService,
    HttpRequestData httpRequestData) : ConversationBaseService(context, routingService,
    clientHub, contactService)
{
    protected override void BeforeRoute(ConversationBase conversationBase, CreateConversationModel model)
    {
        var conversation = conversationBase as Conversation;

        conversation.Source = model.Source;
        conversation.GeoCountryCode = model.GeoCountryCode;
        conversation.CountryName = model.CountryName;
        conversation.CityName = model.CityName;
        conversation.Latitude = model.Latitude;
        conversation.Longitude = model.Longitude;
        conversation.IpAddress = model.IpAddress;

        if (model.InitialMessage == null) return;
        var initialMessage = model.InitialMessage;
        initialMessage.Conversation = conversation;
        initialMessage.Language = model.Language;
        conversation?.Messages.Add(initialMessage);
    }

    protected override async Task AfterRouteConversationAsync(ConversationBase conversationBase)
    {
        var conversation = conversationBase as Conversation;
        await autoResponder.HandleAutoResponse(conversation);
    }

    protected override ConversationBase Instantiate()
    {
        return new Conversation();
    }

    public override async Task ResolveAsync(ConversationBase conversation, WorkspaceUser workspaceUser,
        string resolvedReason,
        string topic)
    {
        await ResolveAsync(conversation.SiteId, conversation.Id, workspaceUser, resolvedReason, topic);
    }

    public override async Task ResolveAsync(int siteId, long conversationBaseId, WorkspaceUser workspaceUser,
        string resolvedReason,
        string topic)
    {
        var conversation = await context.Conversations
            .Include(x => x.Messages)
            .Include(x => x.Contact)
            .Include(x => x.Team)
                .ThenInclude(x => x.RoutingConfig)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .Include(x => x.AssignedUser)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == conversationBaseId)
            .FirstOrDefaultAsync();

        if (conversation == null)
        {
            throw new Exception("conversation to resolve was not found");
        }

        // SAFETY: Only update if not already resolved (makes this method idempotent)
        if (conversation.Status != ConversationStatus.Resolved)
        {
            conversation.Status = ConversationStatus.Resolved;
            conversation.ResolvedBy = workspaceUser?.DisplayName ?? "System";
            conversation.EndTimestamp = DateTimeOffset.UtcNow;
            conversation.ResolvedReason = resolvedReason;
            if (!string.IsNullOrEmpty(topic))
            {
                conversation.Topic = topic;
            }
        }

        if (conversation.AutomationJobId != null)
        {
            //  await _automationService.Value.StopAutomationAsync(conversation);
        }

        var eventData = new
        {
            ResolvedBy = conversation.ResolvedBy,
        };

        var eventDataBlob = JsonConvert.SerializeObject(eventData);

        var eventTimeline = new EventTimeline
        {
            ContactId = conversation.ContactId,
            EventType = EventType.ConversationResolved,
            CustomDataBlob = eventDataBlob
        };

        context.EventTimelines.Add(eventTimeline);

        WorkflowJob workflowJob = null;
        var result = await ruleRunner.RunUseWorkflowOnResolveRuleAsync(conversation.SiteId, conversation);
        if (result != null)
        {
            var workflow = await workflowService.GetAsync(conversation.SiteId, result.WorkflowId);
            if (workflow == null)
            {
                throw new Exception("Workflow not found for UseWorkflowOnResolveRule");
            }

            var botProfile = await botProfileService.GetRandomAsync(conversation.SiteId);

            workflowJob = new WorkflowJob
            {
                SiteId = conversation.SiteId,
                WorkflowName = workflow.Name,
                WorkflowNodesBlob = workflow.NodesBlob,
                BotId = botProfile.Id,
                Bot = botProfile,
                ConversationBase = conversation,
                ConversationBaseId = conversation.Id,
                AIEnhanced = workflow.AIEnhanced
            };

            await context.AddAsync(workflowJob);
        }

        // CRITICAL: Save changes BEFORE running SentimentAnalyzer to avoid concurrency exception
        // SentimentAnalyzer runs parallel tasks with separate contexts that update conversation.Sentiment
        // If we don't save first, the SentimentAnalyzer updates will conflict with our Status/EndTimestamp changes
        // because conversation has concurrency tokens (Status, AssignedUserId, TeamId, StartTimestamp, EndTimestamp)
        await context.SaveChangesAsync();

        // Enqueue workflow job AFTER saving (workflowJob.Id is now populated by EF)
        if (workflowJob != null)
        {
            BackgroundJob.Enqueue(() => workflowJobProcessor.Value.StartJobAsync(workflowJob.Id, httpRequestData));
        }

        // Run sentiment analysis after saving - it uses its own contexts for updates
        await sentimentAnalyzer.AIAnalyzeAsync(conversation);
        await archiveService.Archive(conversation);
        await clientHub.ConversationResolvedAsync(conversation);
        await messengerHub.ConversationResolvedAsync(conversation);
    }

    protected override async Task<ConversationBase> GetAsync(int siteId, long conversationBaseId)
    {
        var conversation = await context.Conversations
            .Include(x => x.Contact)
            .Include(x => x.Team)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == conversationBaseId)
            .FirstOrDefaultAsync();

        return conversation;
    }

    public override async Task ProcessNewAssignedAgentAsync(ConversationBase conversationBase,
        WorkspaceUser assigningUser = null,
        bool isAutoRouted = false)
    {
        ArgumentNullException.ThrowIfNull(conversationBase);

        var conversation = conversationBase as Conversation;
        await clientHub.ConversationAssignedAsync(conversation, assigningUser);
        await messengerHub.ConversationAssignedAsync(conversation);

        var agentJoinMessage = new Message()
        {
            Text = $"{conversation.AssignedUser.DisplayName} has joined the conversation",
            Contact = conversation.Contact,
            SiteId = conversation.SiteId,
            Conversation = conversation,
            Type = MessageType.System
        };
        conversation.LastMessageText = agentJoinMessage.Text;
        conversation.Messages.Add(agentJoinMessage);
        await context.SaveChangesAsync();

        if (!LanguageService.IsLanguageSame(conversation.AssignedUser.Language, conversation.Contact.Language) &&
            conversation.AssignedUser.ChatTranslationsEnabled)
        {
            await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                conversation.AssignedUser.Language, conversation.Contact.Language);

            var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversation.SiteId,
                conversation.Id, agentJoinMessage.Id,
                conversation.Contact.Language);

            await clientHub.ReceiveMessageAsync(conversation, translatedMessage);
        }
        else
        {
            await messengerHub.ReceiveMessageAsync(agentJoinMessage);
            await clientHub.ReceiveMessageAsync(conversation, agentJoinMessage);
        }
    }
}