using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Extensions;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Workflows
{
    public class WorkflowJobProcessor(
        MessagingContext context,
        WorkflowHangfireService workflowHangfireService,
        IMessageSender messageSender,
        Lazy<ConversationService> conversationService,
        WorkflowJobRunner workflowJobRunner,
        Lazy<WhatsAppWorkflowService> whatsAppWorkflowService,
        TransferService transferService,
        AIService aiService,
        BotProfileService botProfileService,
        ClientHubSender clientHub,
        ContactService contactService)
    {
        private static readonly ILoggingService Logger = new LoggingService<WorkflowJobProcessor>();

        [Queue("messaging")]
        public async Task<WorkflowRunOutput> StartJobAsync(string workflowJobId, HttpRequestData request)
        {
            return await ContinueJobAsync(workflowJobId, string.Empty, request);
        }

        [Queue("messaging")]
        public async Task<WorkflowRunOutput> ContinueJobAsync(string workflowJobId, string utterance,
            HttpRequestData request)
        {
            var job = await GetJobAsync(workflowJobId);
            if (job == null)
            {
                var error = $"Workflow job not found: {workflowJobId}";
                Logger.Warn(error);
                return new WorkflowRunOutput
                {
                    Status = WorkflowStatus.Error,
                    Error = error,
                };
            }

            if (!job.Running)
            {
                return await RunJobAsync(job, utterance, request);
            }

            Logger.Info($"ignoring utterance: {utterance} - workflow job {workflowJobId} is still running.");
            return null;
        }

        private async Task<WorkflowRunOutput> RunJobAsync(WorkflowJob job, string utterance, HttpRequestData request)
        {
            var input = new WorkflowRunInput(job)
            {
                Utterance = utterance,
                HttpRequestData = request
            };
            Logger.Info("Starting Run. persisting running to true", new Dictionary<object, object>
            {
                { "workflowJobId", job.Id },
                { "utterance", utterance },
            });
            job.Running = true;
            await context.SaveChangesAsync();

            var output = await workflowJobRunner.RunAsync(input);
            await ProcessRunOutputAsync(job, output, utterance, request);
            return output;
        }

        private async Task<WorkflowJob> GetJobAsync(string jobId)
        {
            return await context.WorkflowJobs
                .Include(x => x.ConversationBase)
                .ThenInclude(x => x.Contact)
                .ThenInclude(x => x.ContactAttributes)
                .FirstOrDefaultAsync(x => x.Id == jobId);
        }

        private async Task ProcessRunOutputAsync(WorkflowJob job, WorkflowRunOutput output, string utterance,
            HttpRequestData request)
        {
            Logger.Info(
                $"In ProcessRunOutputAsync for {job.Id}, currentNode: {output.CurrentNodeId}, utterance: {utterance}");
            ProcessNewData(job, output);
            output.BotMessages = MacroReplacer.ReplaceMacros(output.BotMessages, (key) => GetDataValue(job, key),
                MacroReplacer.WrapperType.AngleBrackets);

            if (output.Status == WorkflowStatus.Error)
            {
                Logger.Warn("workflow error", new Dictionary<object, object>
                {
                    { "error", output.Error }
                });
                await Console.Error.WriteLineAsync(output.Error);
                if (job.ConversationBase.Source == ConversationSource.TwilioIvr)
                {
                    await ProcessMessagesAsync(job, new List<string> { "I'm sorry, I don't understand that." });
                }

                return;
            }

            job.Status = output.Status;
            job.CurrentNodeId = output.CurrentNodeId;
            job.ReturningToNode = output.ReturningToNode;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return;
            }

            await clientHub.ContactUpdatedAsync(job.ConversationBase.Contact);

            var conversation = job.ConversationBase as Conversation;

            job.Running = false;
            //Channel specific logic
            switch (job.ConversationBase.Source)
            {
                case ConversationSource.WhatsApp:
                    await whatsAppWorkflowService.Value.ProcessJobUpdateAsync(conversation, output);
                    break;
                case ConversationSource.TwilioSms:
                {
                    foreach (var message in output.BotMessages.Select(botMessage => new SendMessageInput
                             {
                                 ConversationBaseId = job.ConversationBase.Id,
                                 SiteId = job.ConversationBase.SiteId,
                                 Text = botMessage,
                                 IsAutoResponse = false
                             }))
                    {
                        await messageSender.SendAsync(message);
                    }

                    if (output.CloseConversation)
                    {
                        await conversationService.Value.ResolveAsync(conversation, null, ResolvedReason.BotClosed,
                            job.ConversationBase.TopicOrDefault);
                    }

                    //transfer to agent
                    if (output.TeamId.HasValue)
                    {
                        await transferService.TransferConversationAsync(new TransferRequest
                        {
                            ConversationBaseId = job.ConversationBase.Id,
                            SiteId = job.ConversationBase.SiteId,
                            TeamId = output.TeamId.Value,
                            UserId = output.AgentId,
                            OnlyToAgents = true
                        });
                    }

                    break;
                }
                case ConversationSource.TwilioIvr:
                    await ProcessMessagesAsync(job, output.BotMessages);
                    if (output.CloseConversation)
                    {
                        await conversationService.Value.ResolveAsync(conversation, null, ResolvedReason.BotClosed,
                            job.ConversationBase.TopicOrDefault);
                    }

                    //transfer to ai
                    if (output.AIConfigId.HasValue)
                    {
                        var config = await context.AIConfigurations.FirstOrDefaultAsync(x =>
                            x.SiteId == conversation.SiteId && x.Id == output.AIConfigId.Value);

                        if (config == null)
                        {
                            throw new Exception("AI Configuration not found");
                        }

                        conversation.AutomationJob = new AutomationJob
                        {
                            Id = Guid.NewGuid().ToString(),
                            Bot = await botProfileService.GetRandomAsync(conversation.SiteId),
                            AutomationStatus = "in_progress",
                            AIConfiguration = config
                        };
                        await aiService.CreateAiChatAsync(conversation);
                        conversation.WorkflowJobs.Remove(job);
                        await context.SaveChangesAsync();
                    }

                    if (output.CloseConversation)
                    {
                        await conversationService.Value.ResolveAsync(conversation, null, "Bot-Closed",
                            job.ConversationBase.TopicOrDefault);
                    }

                    break;
                default:
                    //start background work of sending out messages sequentially followed by quick replies or a data request
                    job.Running = true;
                    await workflowHangfireService.StartAsync(job.Id, output);
                    break;
            }

            Logger.Info($"persisting running flag as {job.Running} in ProcessRunOutputAsync",
                new Dictionary<object, object>
                {
                    { "siteId", job.SiteId },
                    { "jobId", job.Id },
                    { "utterance", utterance },
                });
            //save the status of the running flag
            await context.SaveChangesAsync();

            if (output.Status == WorkflowStatus.WaitForUpdate)
            {
                //if we're WaitForUpdate, that means we want to continue the workflow. 
                //we're only here temporarily to set data 
                await RunJobAsync(job, utterance, request);
            }
        }

        private void ProcessNewData(WorkflowJob job, WorkflowRunOutput output)
        {
            if (output.DataToAdd == null || !output.DataToAdd.Any())
            {
                return;
            }

            foreach (var dataField in output.DataToAdd)
            {
                AddToWorkflow(job, dataField);
                AddToConversation(job.ConversationBase, dataField);
                AddToContact(job.ConversationBase?.Contact, dataField);
            }
        }

        private void AddToContact(Contact contact, NewWorkflowProp dataField)
        {
            if (!dataField.SaveAsContactProp || contact == null)
            {
                return;
            }

            contactService.UpdateContact(contact, dataField.Name, dataField.Value);
        }

        private void AddToConversation(ConversationBase conversationBase, NewWorkflowProp dataField)
        {
            if (!dataField.SaveAsConversationProp || conversationBase == null)
            {
                return;
            }

            var existing = conversationBase.Attributes.FirstOrDefault(x => x.Name == dataField.Name);
            if (existing != null)
            {
                existing.Value = dataField.Value;
            }
            else
            {
                conversationBase.Attributes.Add(new ConversationAttribute
                {
                    ConversationBase = conversationBase,
                    Name = dataField.Name,
                    Value = dataField.Value
                });
            }
        }

        private void AddToWorkflow(WorkflowJob job, NewWorkflowProp dataField)
        {
            if (!dataField.SaveAsWorkflowProp)
            {
                return;
            }

            var data = job.Data;
            data.WorkflowAttributes[dataField.Name] = dataField.Value;
            job.Data = data;
        }

        private string GetDataValue(WorkflowJob job, string name)
        {
            return job.ConvertForEval().GetDataValue(name);
        }

        private async Task ProcessMessagesAsync(WorkflowJob job, List<string> messages)
        {
            var conversation = job.ConversationBase as Conversation;
            messages.RemoveAll(message => message.Length == 0);
            await messages.Select(text => new Message
            {
                SiteId = job.ConversationBase.SiteId,
                Text = text,
                Conversation = conversation,
                Type = MessageType.Bot,
                Bot = job.Bot
            }).ToList().ForEachAsync(async (m) => await ProcessMessageAsync(conversation, m));
        }

        private async Task ProcessMessageAsync(Conversation conversation, Message message)
        {
            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            await context.Messages.AddRangeAsync(message);
            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Failed to save message in workflow job processor", e);
            }
        }
    }
}