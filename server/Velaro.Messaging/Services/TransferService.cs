using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services;

public class TransferService(
    MessagingContext context,
    Lazy<IAutomationService> automationService,
    Lazy<WorkflowService> workflowService,
    ClientHubSender clientHub,
    MessengerHubSender messengerHub,
    IRoutingService routingService,
    IAssignmentService assignmentService)
{
    public async Task TransferConversationAsync(TransferRequest request)
    {
        var conversationBase = await context.ConversationBases
            .Where(x => x.SiteId == request.SiteId)
            .Where(x => x.Id == request.ConversationBaseId)
            .Include(x => x.Team)
            .SingleOrDefaultAsync();

        if (conversationBase is null)
        {
            throw new Exception("Conversation not found during transfer");
        }

        await RemoveCurrentAssignments(conversationBase);

        //start transfer
        conversationBase.TeamId = request.TeamId ?? conversationBase.TeamId;
        await context.SaveChangesAsync();

        if (request.UserId.HasValue)
        {
            await assignmentService.CreateAssignmentAsync(request.ConversationBaseId, request.SiteId, request.UserId,
                request.InitiatingUserId);
        }
        else
        {
            //normal routing
            await routingService.RouteConversationAsync(new RoutingRequest
            {
                SiteId = request.SiteId,
                ConversationBaseId = request.ConversationBaseId,
                InitiatingUserId = request.InitiatingUserId,
                TeamId = request.TeamId,
                SkillId = request.SkillId,
                OnlyToAgents = request.OnlyToAgents
            });
        }
    }

    private async Task RemoveCurrentAssignments(ConversationBase conversationBase)
    {
        //remove the assigned user
        if (conversationBase.AssignedUserId != null)
        {
            await assignmentService.RemoveAssignmentAsync(conversationBase);
        }

        //remove automation - will remove soon when workflows are done
        var automationJob = conversationBase.AutomationJob;
        if (automationJob != null)
        {
            if (!automationJob.AIConfigurationId.HasValue)
            {
                await automationService.Value.StopAutomationAsync(conversationBase as Conversation);
                await clientHub.AutomationDoneAsync(conversationBase);
                await messengerHub.AutomationDoneAsync(conversationBase.ContactId);
            }

            conversationBase.AutomationJob = null;
        }

        //remove workflow
        var workflowJob = conversationBase.WorkflowJob;
        if (workflowJob != null)
        {
            conversationBase.WorkflowJobs.Remove(workflowJob);
            //might need to do other stuff here eventually
        }
    }
}

public class TransferRequest
{
    public long ConversationBaseId { get; set; }
    public int SiteId { get; set; }
    public int? TeamId { get; set; }
    public int? SkillId { get; set; }
    public int? UserId { get; set; }
    public int? InitiatingUserId { get; set; }
    public bool OnlyToAgents { get; set; } //force this transfer to go to humans
}