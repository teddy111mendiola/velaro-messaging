using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Logic.Rules;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Workflows
{
    public class WorkflowService(MessagingContext context, ExpressionEvaluator expressionEvaluator)
    {
        private static readonly ILoggingService Logger = new LoggingService<BotProfileService>();

        public async Task<int> CreateAsync(int siteId, int createdById, NewWorkflowForm form)
        {
            var nodes = new Dictionary<int, WorkflowNode>
            {
                {
                    1, new WorkflowNode
                    {
                        Id = 1,
                        Type = "trigger",
                        Trigger = form.Trigger,
                        OverrideRouting = true
                    }
                }
            };

            var workflow = new Workflow
            {
                SiteId = siteId,
                CreatedById = createdById,
                DateCreated = DateTimeOffset.UtcNow,
                LastModified = DateTimeOffset.UtcNow,
                Name = "New Workflow",
                TriggerType = form.Trigger,
                NodesBlob = JsonConvert.SerializeObject(nodes)
            };


            try
            {
                await context.AddAsync(workflow);
                await context.SaveChangesAsync();
                return workflow.Id;
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to add new workflow", e));
                throw;
            }
        }

        public async Task<Workflow> GetAsync(int siteId, int id)
        {
            return await context.Workflows
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateAsync(int siteId, WorkflowViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            try
            {
                var existing = await context.Workflows
                    .Where(x => x.SiteId == siteId)
                    .Where(x => x.Id == viewModel.Id)
                    .FirstOrDefaultAsync();

                if (existing == null)
                {
                    throw new Exception($"Workflow with id {viewModel.Id} not found");
                }

                existing.Name = viewModel.Name;
                existing.TriggerType = viewModel.TriggerType;
                existing.NodesBlob = JsonConvert.SerializeObject(viewModel.Nodes);
                existing.LastModified = DateTimeOffset.UtcNow;
                existing.Enabled = viewModel.Enabled;
                context.Entry(existing).State = EntityState.Modified;
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to update workflow ", e));
                throw;
            }
        }

        public async Task UpdateAsync(int siteId, Workflow workflow)
        {
            if (workflow == null)
            {
                throw new ArgumentNullException(nameof(workflow));
            }

            try
            {
                var existing = await context.Workflows
                    .Where(x => x.SiteId == siteId)
                    .Where(x => x.Id == workflow.Id)
                    .FirstOrDefaultAsync();

                if (existing == null)
                {
                    throw new Exception($"Workflow with id {workflow.Id} not found");
                }

                context.Entry(existing).State = EntityState.Modified;
                context.Entry(existing).CurrentValues.SetValues(workflow);

                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to update workflow ", e));
                throw;
            }
        }

        public async Task DeleteAsync(int siteId, int id)
        {
            try
            {
                var workflow = await context.Workflows.FirstOrDefaultAsync(x => x.SiteId == siteId && x.Id == id);
                if (workflow != null)
                {
                    context.Workflows.Remove(workflow);
                    await context.SaveChangesAsync();
                }
            }
            catch (Exception e)
            {
                Logger.Exception(new Exception("Failed to delete workflow", e));
                throw;
            }
        }

        public async Task<List<WorkflowListItem>> ListForSiteAsync(int siteId)
        {
            return await context.Workflows
                .Where(x => x.SiteId == siteId).Select(x => new WorkflowListItem
                {
                    Id = x.Id,
                    Name = x.Name,
                    DateCreated = x.DateCreated,
                    LastModified = x.LastModified,
                    TriggerType = x.TriggerType,
                    CreatedById = x.CreatedById,
                    Enabled = x.Enabled
                }).AsNoTracking().ToListAsync();
        }

        public async Task<Workflow> GetForConversationStartAsync(Conversation conversation)
        {
            // For IVR conversations, check if the integration has a specific workflow assigned
            if (conversation.Source == "TwilioIvr")
            {
                var integration = await context.TwilioIntegrations
                    .Where(x => x.SiteId == conversation.SiteId && x.IsIvr)
                    .FirstOrDefaultAsync();

                if (integration?.WorkflowId.HasValue == true)
                {
                    // Integration has a specific workflow assigned - use ONLY that workflow
                    Logger.Info($"[Routing] GetForConversationStartAsync - INTEGRATION_SPECIFIC_WORKFLOW: " +
                        $"conversationId={conversation.Id}, integrationWorkflowId={integration.WorkflowId}");

                    var workflow = await context.Workflows
                        .FirstOrDefaultAsync(x => x.Id == integration.WorkflowId.Value && x.SiteId == conversation.SiteId);

                    if (workflow == null)
                    {
                        // Assigned workflow was deleted
                        Logger.Error($"[Routing] GetForConversationStartAsync - WORKFLOW_DELETED: " +
                            $"conversationId={conversation.Id}, integrationWorkflowId={integration.WorkflowId}, " +
                            $"reason=AssignedWorkflowNotFound");
                        return null;
                    }

                    if (!workflow.Enabled)
                    {
                        // Assigned workflow is disabled
                        Logger.Error($"[Routing] GetForConversationStartAsync - WORKFLOW_DISABLED: " +
                            $"conversationId={conversation.Id}, workflowId={workflow.Id}, " +
                            $"workflowName={workflow.Name}, reason=IntegrationAssignedWorkflowDisabled");
                        return null;
                    }

                    Logger.Info($"[Routing] GetForConversationStartAsync - USING_ASSIGNED_WORKFLOW: " +
                        $"conversationId={conversation.Id}, workflowId={workflow.Id}, workflowName={workflow.Name}");
                    return workflow;
                }
            }

            // No specific workflow assigned to this integration - use dynamic lookup
            Logger.Info($"[Routing] GetForConversationStartAsync - NO_INTEGRATION_ASSIGNMENT, using dynamic lookup: " +
                $"conversationId={conversation.Id}, source={conversation.Source}");

            var results = await context.Workflows
                .Where(x => x.SiteId == conversation.SiteId)
                .Where(x => x.TriggerType == "conversation_opened")
                .Where(x => x.Enabled)
                .ToListAsync();

            var result = await results
                .Where(x => x.Nodes[1] != null)
                .Where(x => x.Nodes[1].OverrideRouting)
                .Where(x => x.Nodes[1].Channels.Any(channel =>
                    channel.Equals(conversation.Source, //don't ask me why we still have this part
                        StringComparison.OrdinalIgnoreCase)))
                .FirstOrDefaultAsync(async x =>
                    (await expressionEvaluator.EvaluateAsync(x.Nodes[1].TriggerExpression, conversation)).Passed);

            return result;
        }
    }

    public class WorkflowListItem
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public int CreatedById { get; set; }
        public DateTimeOffset DateCreated { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public string TriggerType { get; set; }
        public bool Enabled { get; set; }
    }

    public class NewWorkflowForm
    {
        public string Trigger { get; set; }
    }

    public class WorkflowListItemViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset DateCreated { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public string TriggerType { get; set; }
        public bool Enabled { get; set; }

        public WorkflowListItemViewModel(MessagingContext context, WorkflowListItem workflow)
        {
            Id = workflow.Id;
            Name = workflow.Name;
            CreatedBy = context.WorkspaceUsers.FirstOrDefault(x => x.Id == workflow.CreatedById)?.DisplayName;
            DateCreated = workflow.DateCreated;
            LastModified = workflow.LastModified;
            TriggerType = workflow.TriggerType;
            Enabled = workflow.Enabled;
        }

        public static List<WorkflowListItemViewModel> FromEntities(MessagingContext context,
            List<WorkflowListItem> workflows)
        {
            return workflows.Select(x => new WorkflowListItemViewModel(context, x)).ToList();
        }
    }

    public class WorkflowViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public string TriggerType { get; set; }
        public bool Enabled { get; set; }
        public Dictionary<int, WorkflowNode> Nodes { get; set; }

        public WorkflowViewModel()
        {
        }

        public WorkflowViewModel(Workflow workflow)
        {
            Id = workflow.Id;
            Name = workflow.Name;
            TriggerType = workflow.TriggerType;
            Enabled = workflow.Enabled;
            Nodes = workflow.Nodes;
        }
    }
}