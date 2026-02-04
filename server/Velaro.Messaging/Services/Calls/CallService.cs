using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Controllers.Public;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Services.Calls;

public class CallService(
    MessagingContext context,
    IRoutingService routingService,
    ClientHubSender clientHub,
    MessengerHubSender messengerHub,
    ContactService contactService,
    CallProvider callProvider, IArchiveService archiveService) : ConversationBaseService(context, routingService,
    clientHub, contactService)
{
    public async Task OnAgentCallUpdateAsync(int siteId, long callId, TwilioEventCallback data)
    {
        var call = await GetCallAsync(siteId, callId);
        var agentWorker = new AgentCallWorker();

        switch (data.CallStatus)
        {
            case "initiated":
                agentWorker.OnCallInitiated(call);
                break;
            case "no-answer":
                agentWorker.OnCallNoAnswer(call);
                break;
            case "in-progress":
                break;
            case "completed":
                agentWorker.OnCallCompleted(call);
                break;
            default:
                throw new Exception("Invalid call status");
        }
        await clientHub.CallUpdatedAsync(call);
        await messengerHub.CallStateUpdatedAsync(call);
        await context.SaveChangesAsync();
    }

    public async Task OnVisitorCallUpdateAsync(int siteId, long callId, TwilioEventCallback data)
    {
        var call = await GetCallAsync(siteId, callId);
        var contactWorker = new ContactCallWorker();

        switch (data.CallStatus)
        {
            case "initiated":
                contactWorker.OnCallInitiated(call);
                break;
            case "no-answer":
                contactWorker.OnCallNoAnswer(call);
                break;
            case "in-progress":
                break;
            case "completed":
                contactWorker.OnCallCompleted(call);
                break;
            default:
                throw new Exception("Invalid call status");
        }
        await clientHub.CallUpdatedAsync(call);
        await messengerHub.CallStateUpdatedAsync(call);
        await context.SaveChangesAsync();
    }

    public async Task OnContactGatherAsync(int siteId, long callId, TwilioGatherCallback data)
    {
            var call = await GetCallAsync(siteId, callId);
            var contactWorker = new ContactCallWorker();
            contactWorker.OnCallAnswered(call);
            await contactWorker.AddToConferenceAsync(call);
            var externalId = await callProvider.CallAgentAsync(call);
            call.AgentExternalId = externalId;
            await context.SaveChangesAsync();
    }
    
    public async Task OnAgentGatherAsync(int siteId, long callId, TwilioGatherCallback data)
    {
        var call = await GetCallAsync(siteId, callId);
        var agentWorker = new AgentCallWorker();
        agentWorker.OnCallAnswered(call);
        await agentWorker.AddToConferenceAsync(call);
        await clientHub.CallUpdatedAsync(call);
        await messengerHub.CallStateUpdatedAsync(call);
        await context.SaveChangesAsync();
    }

    public async Task AcceptCall(long callId, int siteId)
    {
        var call = await GetCallAsync(siteId, callId);

        if (call.AssignedUser == null)
        {
            throw new Exception("Agent not assigned to call");
        }

        var contactPhone = call.Contact.Phone;

        if (contactPhone.IsNullOrEmpty())
        {
            throw new Exception("Contact phone number not found");
        }

        if (!IsValidPhoneNumber(contactPhone))
        {
            throw new Exception("Contact phone number is invalid");
        }
        
        var agentPhone = call.AssignedUser.Phone;

        if (agentPhone.IsNullOrEmpty())
        {
            throw new Exception("Agent phone number not found");
        }

        if (!IsValidPhoneNumber(agentPhone))
        {
            throw new Exception("Agent phone number is invalid");
        }

        var externalId = await callProvider.CallContactAsync(call);
        call.ContactExternalId = externalId;
        await context.SaveChangesAsync();
    }

    protected override void BeforeRoute(ConversationBase conversationBase, CreateConversationModel model)
    {
        var call = conversationBase as Call;
        call.CallState = CallState.Created;
    }

    protected override Task AfterRouteConversationAsync(ConversationBase conversationBase)
    {
        return Task.CompletedTask;
    }

    protected override ConversationBase Instantiate()
    {
        return new Call();
    }

    public override async Task ResolveAsync(int siteId, long conversationBaseId, WorkspaceUser workspaceUser,
        string resolvedReason, string topic)
    {
        var call = await context.Calls
            .Include(x => x.Contact)
            .Include(x => x.Team)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == conversationBaseId)
            .FirstOrDefaultAsync();

        if (call == null)
        {
            throw new Exception("conversation to resolve was not found");
        }

        call.Status = ConversationStatus.Resolved;
        call.ResolvedBy = workspaceUser?.DisplayName ?? "System";
        call.EndTimestamp = DateTimeOffset.UtcNow;
        call.ResolvedReason = resolvedReason;
        if (!string.IsNullOrEmpty(topic))
        {
            call.Topic = topic;
        }

        if (call.AutomationJobId != null)
        {
            //  await _automationService.Value.StopAutomationAsync(conversation);
        }

        var eventData = new
        {
            ResolvedBy = call.ResolvedBy,
        };

        var eventDataBlob = JsonConvert.SerializeObject(eventData);

        var eventTimeline = new EventTimeline
        {
            ContactId = call.ContactId,
            EventType = EventType.ConversationResolved,
            CustomDataBlob = eventDataBlob
        };

        context.EventTimelines.Add(eventTimeline);

        await context.SaveChangesAsync();
        await archiveService.Archive(call);
        await clientHub.ConversationResolvedAsync(call);
        await messengerHub.ConversationResolvedAsync(call);
    }

    public override async Task ResolveAsync(ConversationBase conversation, WorkspaceUser workspaceUser,
        string resolvedReason,
        string topic)
    {
        await ResolveAsync(conversation.SiteId, conversation.Id, workspaceUser, resolvedReason, topic);
    }

    protected override async Task<ConversationBase> GetAsync(int siteId, long conversationBaseId)
    {
        var call = await context.Calls
            .Include(x => x.Contact)
            .Include(x => x.Team)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == conversationBaseId)
            .FirstOrDefaultAsync();

        return call;
    }

    public override Task ProcessNewAssignedAgentAsync(ConversationBase conversationBase,
        WorkspaceUser assigningUser = null,
        bool isAutoRouted = false)
    {
        throw new NotImplementedException();
    }

    //This function checks if a phone number is valid and contains no spaces, hyphens, or parentheses. It does allow for a + at the beginning of the number.
    private static bool IsValidPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        // Regular expression for validating a phone number
        string pattern = @"^\+?[0-9]{10,15}$";
        Regex regex = new Regex(pattern);

        return regex.IsMatch(phoneNumber);
    }

    public async Task<Call> GetCallAsync(int siteId, long callId)
    {
        var call = await context.Calls.Include(x => x.Contact)
            .Include(x => x.AssignedUser)
            .Where(x => x.Id == callId)
            .Where(x => x.SiteId == siteId)
            .FirstOrDefaultAsync();
        
        if (call == null)
        {
            throw new Exception("Call not found");
        }

        return call;
    }
}

public class CreateCallModel
{
    public int SiteId { get; set; }
    public int TeamId { get; set; }
    public long? ContactId { get; set; }
    public string PhoneNumber { get; set; }
}