using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Integrations.Web
{
    public interface IWebMessageReceiver
    {
        Task HandleMessageAsync(WebMessageInput input);
    }

    public class WebMessageReceiver(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        IAutoResponder autoResponder,
        WebAutomationService automationService,
        IMessageService messageService,
        IGoogleTranslateService googleTranslateService,
        WorkflowJobProcessor workflowJobProcessor,
        AIService aiService,
        HttpRequestData httpRequestData,
        IMessageScrubberService scrubberService)
        : IWebMessageReceiver
    {
        public async Task HandleMessageAsync(WebMessageInput input)
        {
            var conversation = await context.Conversations
                .Include(x => x.Team)
                .Include(x => x.Messages)
                .Include(x => x.AssignedUser)
                .Include(x => x.Contact)
                .Include(x => x.Attributes)
                .Where(x => x.SiteId == input.SiteId)
                .Where(x => x.Id == input.ConversationBaseId)
                .Include(x => x.AutomationJob.AIConfiguration)
                .Include(x => x.WorkflowJobs)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                throw new Exception("conversation is null");
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == input.SiteId)
                .SingleOrDefaultAsync(x => x.Id == input.ContactId);

            //Grab the last message before we add a new one
            var lastMessage = conversation.Messages.OrderByDescending(x => x.Timestamp).FirstOrDefault();

            var messageLanguage = await googleTranslateService.DetectLanguage(input.Text);

            if (string.IsNullOrEmpty(contact.Language))
            {
                contact.Language = messageLanguage;
                conversation.Contact.Language = messageLanguage;
            }

            var scrubbedText = scrubberService.ScrubMessage(input.Text);

            var message = new Message
            {
                Text = scrubbedText,
                Contact = contact,
                SiteId = input.SiteId,
                Conversation = conversation,
                Type = MessageType.Contact,
                Language = messageLanguage,
                Attachments = input.Attachments.Select(x => new MessageAttachment
                {
                    Type = x.Type,
                    Url = x.Url,
                    ContentType = x.ContentType,
                    FileName = x.FileName,
                    BlobName = x.BlobName,
                    VirusScanResult = x.VirusScanResult
                }).ToList()
            };

            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();

            // Translate and send message to agents if translation is enabled
            if (conversation.AssignedUser != null &&
                !string.IsNullOrEmpty(conversation.AssignedUser.Language) &&
                !string.IsNullOrEmpty(conversation.Contact?.Language) &&
                !LanguageService.IsLanguageSame(conversation.AssignedUser.Language, conversation.Contact.Language))
            {
                if (conversation.AssignedUser.ChatTranslationsEnabled)
                {
                    await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                        conversation.AssignedUser.Language, conversation.Contact.Language);

                    var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversation.SiteId,
                        conversation.Id, message.Id, conversation.AssignedUser.Language);

                    await clientHub.ReceiveMessageAsync(conversation, translatedMessage);
                }
                else
                {
                    await clientHub.ReceiveMessageAsync(conversation, message);
                }
            }
            else
            {
                await clientHub.ReceiveMessageAsync(conversation, message);
            }

            await messengerHub.ReceiveMessageAsync(message, input.TempId);

            if (!string.IsNullOrEmpty(conversation.AutomationJob?.Id) && conversation.AssignedUserId == null)
            {
                if (conversation.AutomationJob.AIConfiguration != null)
                {
                    await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
                }
                else if (lastMessage?.ContactId == null)
                {
                    await automationService.ContinueAutomationAsync(conversation, input.Text);
                }
            }

            if (conversation.WorkflowJob != null)
            {
                BackgroundJob.Enqueue(() =>
                    workflowJobProcessor.ContinueJobAsync(conversation.WorkflowJob.Id, input.Text, httpRequestData));
            }
            else
            {
                await autoResponder.HandleAutoResponse(conversation);
            }
        }
    }

    public class WebMessageInput
    {
        public int SiteId { get; set; }
        public long ConversationBaseId { get; set; }
        public string TempId { get; set; }
        public string Text { get; set; }
        public long ContactId { get; set; }
        public List<WebMessageAttachment> Attachments { get; set; } = new();
    }

    public class WebMessageAttachment
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string BlobName { get; set; }
        public string Type { get; set; }
        public string Url { get; set; }
        public string VirusScanResult { get; set; }
    }
}