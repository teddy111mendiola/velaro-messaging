using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IRoutingService
    {
        Task RouteConversationAsync(RoutingRequest routingRequest);
    }

    public class RoutingService(
        Lazy<AutoAssignService> autoAssignService,
        Lazy<IAutomationService> automationService,
        BotProfileService botProfileService,
        MessagingContext context,
        WorkflowService workflowService,
        Lazy<WorkflowJobProcessor> workflowJobProcessor,
        MessengerHubSender messengerHub,
        ClientHubSender clientHub,
        TriggerRuleRunner triggerRuleRunner,
        AIService aiService,
        HttpRequestData httpRequestData)
        : IRoutingService
    {
        private readonly ILoggingService _logger = new LoggingService<RoutingService>();

        /// <summary>
        /// Top level routing service to determine conversation assignment
        /// </summary>
        /// <returns></returns>
        public async Task RouteConversationAsync(RoutingRequest routingRequest)
        {
            var conversationBase = await context.ConversationBases
                 .Include(c => c.Contact)
                 .Include(c => c.Team)
                     .ThenInclude(t => t.RoutingConfig)
                .Where(x => x.SiteId == routingRequest.SiteId)
                .Where(x => x.Id == routingRequest.ConversationBaseId)
                .SingleOrDefaultAsync();

            if (conversationBase is null)
            {
                throw new Exception("Conversation not found during route.");
            }

            if (conversationBase.Status is ConversationStatus.Resolved)
            {
                throw new Exception("Cannot route. Conversation has already been resolved.");
            }

            if (conversationBase.AssignedUserId.HasValue)
            {
                throw new Exception("Cannot route. Conversation already has an assigned user.");
            }

            if (!routingRequest.OnlyToAgents)
            {
                if (await RoutingToWorkflowAsync(conversationBase))
                {
                    return;
                }

                if (await RoutingToAutomationAsync(conversationBase))
                {
                    return;
                }

                if (await RoutingToAiAsync(conversationBase))
                {
                    return;
                }
            }


            if (await RoutingToTeamOrSkillAsync(conversationBase, routingRequest))
            {
                return;
            }

            var initiatingUser = await context.WorkspaceUsers
                .Where(x => x.SiteId == conversationBase.SiteId)
                .SingleOrDefaultAsync(x => x.Id == routingRequest.InitiatingUserId);

            if (routingRequest.SkillId != null)
            {
                await clientHub.SkillAssignmentAsync(conversationBase, routingRequest.SkillId, initiatingUser);
                return;
            }

            if (routingRequest.TeamId != null)
            {
                await clientHub.TeamAssignmentAsync(conversationBase, routingRequest.TeamId,
                    initiatingUser);
                return;
            }

            // Geo-based routing (Demo)
            if (!string.IsNullOrEmpty(conversationBase.GeoCountryCode))
            {
                string targetTeamName = null;
                if (conversationBase.GeoCountryCode == "US") targetTeamName = "US Collections";
                else if (conversationBase.GeoCountryCode == "CA") targetTeamName = "Canada Collections";

                if (targetTeamName != null)
                {
                    var targetTeam = await context.Teams
                        .Where(x => x.SiteId == conversationBase.SiteId && x.Name == targetTeamName)
                        .FirstOrDefaultAsync();

                    if (targetTeam != null)
                    {
                        routingRequest.TeamId = targetTeam.Id;
                        await RoutingToTeamOrSkillAsync(conversationBase, routingRequest);
                        return;
                    }
                }
            }
        }

        private async Task<bool> RoutingToAutomationAsync(ConversationBase conversationBase)
        {
            if (conversationBase.Type != ConversationBaseType.Conversation)
            {
                return false;
            }

            var conversation = (Conversation)conversationBase;
            //if the conversation is already in an automation or has already finished one, don't start another one
            if (conversation.AutomationJob != null)
            {
                return false;
            }

            //check rule
            var result = await triggerRuleRunner.RunUseAutomationRuleAsync(conversationBase.SiteId, conversationBase);
            if (result == null)
            {
                return false;
            }

            await automationService.Value.StartAutomationAsync(conversation, result.Automation);
            _logger.Debug("RoutingToAutomationAsync", new Dictionary<object, object>
            {
                { "conversationId", conversation.Id },
                { "conversationBase.AutomationJob", conversationBase.AutomationJob }
            });
            await context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> RoutingToAiAsync(ConversationBase conversationBase)

        {
            if (conversationBase.Type != ConversationBaseType.Conversation)
            {
                return false;
            }

            var conversation = (Conversation)conversationBase;
            //if the conversation is already in an automation or has already finished one, don't start another one
            if (conversation.AutomationJob != null)
            {
                return false;
            }

            //check rule
            var result = await triggerRuleRunner.RunUseAIRuleAsync(conversation.SiteId, conversation);
            if (result == null)
            {
                return false;
            }

            var config = await context.AIConfigurations.FirstOrDefaultAsync(x =>
                x.SiteId == conversation.SiteId && x.Id == int.Parse(result.AiConfig));
            if (config == null)
            {
                return false;
            }

            //using automation job for the bot profile for now
            conversation.AutomationJob = new AutomationJob
            {
                Id = Guid.NewGuid().ToString(),
                Bot = await botProfileService.GetRandomAsync(conversation.SiteId),
                AIConfiguration = config,
                AIConfigurationId = config.Id,
                AutomationStatus = "in_progress"
            };
            await context.SaveChangesAsync();
            await aiService.CreateAiChatAsync(conversation);
            await context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> RoutingToTeamOrSkillAsync(ConversationBase conversationBase,
            RoutingRequest routingRequest)
        {
            if (routingRequest.SkillId != null)
            {
                var skill = await context.Skills
                    .Where(x => x.SiteId == conversationBase.SiteId)
                    .Where(x => x.Id == routingRequest.SkillId)
                    .SingleOrDefaultAsync();

                if (skill?.RoutingType == null || !skill.AutoRoute)
                {
                    return false;
                }
            }
            else if (conversationBase.Team.RoutingConfig.RoutingAction == RoutingActions.Queue)
            {
                return false;
            }

            await autoAssignService.Value.AutoAssignUserAsync(conversationBase, routingRequest);
            await context.SaveChangesAsync();
            return true;
        }

        private async Task<bool> RoutingToWorkflowAsync(ConversationBase conversationBase)
        {
            if (conversationBase.Type != ConversationBaseType.Conversation)
            {
                return false;
            }

            var conversation = (Conversation)conversationBase;

            Workflow workflow;
            try
            {
                workflow = await workflowService.GetForConversationStartAsync(conversation);
                if (workflow == null)
                {
                    _logger.Info($"[Routing] RoutingToWorkflowAsync - no matching workflow found for conversationId={conversation.Id}, contactId={conversation.ContactId}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"[Routing] RoutingToWorkflowAsync - EXCEPTION evaluating workflow trigger expression for conversationId={conversation.Id}, contactId={conversation.ContactId}, error={ex.Message}, stackTrace={ex.StackTrace}");
                return false;
            }

            var botProfile = await botProfileService.GetRandomAsync(conversationBase.SiteId);

            var workflowJob = new WorkflowJob
            {
                SiteId = conversationBase.SiteId,
                WorkflowName = workflow.Name,
                WorkflowNodesBlob = workflow.NodesBlob,
                BotId = botProfile.Id,
                Bot = botProfile,
                ConversationBase = conversationBase,
                ConversationBaseId = conversationBase.Id,
                AIEnhanced = workflow.AIEnhanced
            };

            await context.AddAsync(workflowJob);
            await context.SaveChangesAsync();

            conversationBase.WorkflowJobs ??= new List<WorkflowJob>();
            conversationBase.WorkflowJobs.Add(workflowJob);

            await messengerHub.ConversationAssignedAsync(conversation);

            BackgroundJob.Enqueue(() => workflowJobProcessor.Value.StartJobAsync(workflowJob.Id, httpRequestData));

            await context.SaveChangesAsync();
            return true;
        }
    }
}