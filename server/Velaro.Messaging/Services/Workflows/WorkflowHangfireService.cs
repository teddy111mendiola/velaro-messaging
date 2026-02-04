using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Cache;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Shared.Services;

// ReSharper disable MemberCanBePrivate.Global

namespace Velaro.Messaging.Services.Workflows
{
    public class WorkflowHangfireService(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        ConversationService conversationService,
        IOpenAIService openAIService,
        BotProfileService botProfileService,
        TransferService transferService,
        AIService aiService,
        RedisCache redisCache)
    {
        private static readonly ILoggingService Logger = new LoggingService<WorkflowHangfireService>();

        private string CacheKey(string jobId) => $"WorkflowHangfireQueuedJobs_{jobId}";
        private TimeSpan MessageDelay => TimeSpan.FromSeconds(1);
        private TimeSpan DataDelay => TimeSpan.FromMilliseconds(500);

        public async Task StartAsync(string workflowJobId, WorkflowRunOutput runOutput)
        {
            Logger.Info($"In Hangfire Start for {workflowJobId}");

            var queue = await GetQueueAsync(workflowJobId);
            var firstJob = !queue.Any();
            queue.Enqueue(runOutput);
            await SetQueueAsync(workflowJobId, queue);

            if (!firstJob)
            {
                Logger.Info($"NOT FIRST JOB for {workflowJobId}");
                //if this is not the first job, we don't need to start it. it will be continued by the previous job
                return;
            }

            //this is the first job so we can start it immediately
            BackgroundJob.Schedule(() => SequentiallySendMessagesAsync(0, workflowJobId, runOutput),
                MessageDelay);
        }

        [Queue("messaging")]
        public async Task SequentiallySendMessagesAsync(int index, string jobId,
            WorkflowRunOutput output)
        {
            var job = GetJob(jobId);

            var messages = output.BotMessages;
            var hasMessages = messages.Count > 0;
            if (hasMessages)
            {
                //process the message at our current index
                await messengerHub.IsTypingAsync(job.ConversationBase as Conversation);
                var currentHangfireId = BackgroundJob.Schedule(() => ProcessMessageAsync(jobId, messages[index]),
                    MessageDelay);

                var isLast = index == messages.Count - 1;
                if (!isLast)
                {
                    //process the next message
                    BackgroundJob.ContinueJobWith(currentHangfireId,
                        () => SequentiallySendMessagesAsync(index + 1, jobId, output));
                }
                else
                {
                    //once all messages are done, update the conversation with data or quick replies
                    BackgroundJob.ContinueJobWith(currentHangfireId,
                        () => ProcessDataAsync(jobId, output));
                }
            }
            else
            {
                //go right to processing data if there are no messages
                //adding delay to test fix for  workflows getting stuck
                BackgroundJob.Schedule(() => ProcessDataAsync(jobId, output), DataDelay);
            }
        }

        [Queue("messaging")]
        public async Task ProcessMessageAsync(string jobId, string text)
        {
            var job = GetJob(jobId);
            if (job.ConversationBase is not Conversation conversation)
            {
                Logger.Warn($"Conversation null for job {jobId} in ProcessMessageAsync");
                return;
            }

            //if workflow is ai enhanced, reword the message to be unique to each visitor
            if (job?.AIEnhanced == true)
            {
                //This code is not ideal, it's just grabbing the tone from the AI configuration for the site
                //In the future, we will probably put this on the workflow itself, but this works for now since it's for a single site
                var tone = "professional";

                if (conversation?.SiteId != null)
                {
                    try
                    {
                        tone = await context.AIConfigurations
                            .AsNoTracking()
                            .Where(x => x.SiteId == conversation.SiteId)
                            .Select(x => x.Tone)
                            .SingleOrDefaultAsync()
                            ?? tone;
                    }
                    catch (Exception ex)
                    {
                        Logger.Warn($"Failed to retrieve AI tone configuration. Falling back to default tone. Error: {ex.Message}");
                    }
                }

                if (!string.IsNullOrWhiteSpace(text))
                {
                    text = await openAIService.GenerateToneAdjustedMessageAsync(text, tone);
                }
            }

            var message = new Message
            {
                SiteId = conversation.SiteId,
                Text = text,
                ConversationBaseId = conversation.Id,
                Type = MessageType.Bot,
                BotId = job.Bot.Id
            };
            await context.Messages.AddAsync(message);

            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Failed to save message in workflow hangfire service", e);
            }

            Logger.Info($"sending {text} for job {jobId}");
            await messengerHub.ReceiveMessageAsync(message);
            await clientHub.ReceiveMessageAsync(conversation, message);
        }

        [Queue("messaging")]
        public async Task ProcessDataAsync(string workflowJobId, WorkflowRunOutput output)
        {
            var job = GetJob(workflowJobId);
            var conversation = job.ConversationBase as Conversation;
            Logger.Info($"in process data for job {workflowJobId}");
            try
            {
                var data = job.Data;
                data.QuickReplies = output.QuickReplies;
                data.RequestedData = output.RequestedData;
                job.Data = data;
                await context.SaveChangesAsync();

                if (job.ConversationBase != null)
                {
                    if (output.QuickReplies != null && output.QuickReplies.Any())
                    {
                        await messengerHub.ReceiveQuickRepliesAsync(job.ConversationBase.ContactId,
                            output.QuickReplies);
                    }

                    //allow manipulating the state of the conversation if this is not a background job
                    if (output.CloseConversation)
                    {
                        await conversationService.ResolveAsync(conversation, null, ResolvedReason.BotClosed,
                            job.ConversationBase.TopicOrDefault);
                    }
                }

                //transfer to ai
                if (output.AIConfigId.HasValue)
                {
                    if (conversation == null)
                    {
                        throw new Exception("Conversation is null when transferring from workflow to ai");
                    }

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
                    await context.SaveChangesAsync();
                }

                //transfer to agent
                if (output.TeamId.HasValue)
                {
                    if (conversation == null)
                    {
                        throw new Exception("Conversation is null when transferring from workflow to agent");
                    }

                    await transferService.TransferConversationAsync(new TransferRequest
                    {
                        ConversationBaseId = conversation.Id,
                        SiteId = conversation.SiteId,
                        TeamId = output.TeamId.Value,
                        UserId = output.AgentId,
                        OnlyToAgents = true
                    });
                }

                if (output.Status == WorkflowStatus.Done)
                {
                    var queue = await GetQueueAsync(workflowJobId);
                    if (queue.Count > 1) //the only job in the queue should be for this run
                    {
                        throw new Exception("Workflow is marked as done when there are more runs in queue");
                    }

                    //this workflow is done
                    context.WorkflowJobs.Remove(job);
                    await context.SaveChangesAsync();
                    await redisCache.InvalidateAsync(CacheKey(workflowJobId));
                }
                else
                {
                    await StartNextJobAsync(job);
                }
            }
            catch (Exception e)
            {
                throw new Exception("Failed to process data in workflow service", e);
            }
        }

        private async Task StartNextJobAsync(WorkflowJob job)
        {
            var workflowJobId = job.Id;
            try
            {
                var queue = await GetQueueAsync(workflowJobId);
                queue.Dequeue(); //dequeue this job
                Logger.Info($"removing run from {workflowJobId}");
                if (queue.Any())
                {
                    //do we still have anything in our queue? time to run it
                    Logger.Info($"starting next run for {workflowJobId}");
                    await SetQueueAsync(workflowJobId, queue);
                    await SequentiallySendMessagesAsync(0, workflowJobId, queue.Peek());
                }
                else
                {
                    //remove from cache if no more jobs
                    Logger.Info($"no more runs for {workflowJobId}. persisting running to false");
                    job.Running = false;
                    await context.SaveChangesAsync();
                    await redisCache.InvalidateAsync(CacheKey(workflowJobId));
                }
            }
            catch (Exception e)
            {
                throw new Exception("Failed to start next job in workflow hangfire service", e);
            }
        }

        private WorkflowJob GetJob(string jobId)
        {
            var job = context.WorkflowJobs.SingleOrDefault(x => x.Id == jobId);
            if (job == null)
            {
                throw new Exception("workflow job null in workflow hangfire service");
            }

            return job;
        }

        private async Task<Queue<WorkflowRunOutput>> GetQueueAsync(string jobId)
        {
            var cacheKey = CacheKey(jobId);
            var response = await redisCache.GetAsync<Queue<WorkflowRunOutput>>(cacheKey);

            return response.Found ? response.Item : new Queue<WorkflowRunOutput>();
        }

        private async Task SetQueueAsync(string jobId, Queue<WorkflowRunOutput> queue)
        {
            var cacheKey = CacheKey(jobId);
            await redisCache.SetAsync(cacheKey, queue, TimeSpan.FromDays(20));
        }
    }
}