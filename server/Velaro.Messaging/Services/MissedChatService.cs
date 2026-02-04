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
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services;

public class MissedChatService(
    MessagingContext context,
    MessengerHubSender messengerHubSender,
    TriggerRuleRunner triggerRuleRunner,
    WorkflowService workflowService,
    BotProfileService botProfileService,
    WorkflowJobProcessor workflowJobProcessor,
    HttpRequestData httpRequestData)
{
    public async Task HandleMissedChatAsync(ConversationBase conversationBase, string reason)
    {
        var siteId = conversationBase.SiteId;

        //first check to see if we have a workflow on unavailable rule
        var result = await triggerRuleRunner.RunUseWorkflowOnUnavailableRuleAsync(siteId, conversationBase);
        if (result != null)
        {
            var workflow = await workflowService.GetAsync(siteId, result.WorkflowId);
            if (workflow == null)
            {
                throw new Exception("Workflow not found for UseWorkflowOnUnavailableRule");
            }

            var botProfile = await botProfileService.GetRandomAsync(siteId);

            var workflowJob = new WorkflowJob
            {
                SiteId = siteId,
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

            BackgroundJob.Enqueue(() => workflowJobProcessor.StartJobAsync(workflowJob.Id, httpRequestData));
            return;
        }

        context.Attach(conversationBase);
        conversationBase.Status = ConversationStatus.Missed;
        conversationBase.MissedReason = reason;
        await context.SaveChangesAsync();
        await messengerHubSender.ConversationMissedAsync(conversationBase);
    }
}