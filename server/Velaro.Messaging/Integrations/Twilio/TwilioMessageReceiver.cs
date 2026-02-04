using System;
using System.Collections.Generic;
using System.Linq;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Services;
using Conversation = Velaro.Messaging.Data.Conversations.Conversation;
using Task = System.Threading.Tasks.Task;

namespace Velaro.Messaging.Integrations.Twilio
{
    public interface ITwilioMessageReceiver
    {
        Task HandleMessageAsync(ReceiveTwilioSmsInput input);
    }

    public class TwilioMessageReceiver(
        MessagingContext context,
        ITwilioApi twilioApi,
        ContactService contactService,
        ConversationService conversationService,
        WorkflowJobProcessor workflowJobProcessor,
        ClientHubSender clientHub,
        HttpRequestData httpRequestData,
        IAutomationService automationService,
        AIService aiService,
        IMessageScrubberService scrubberService)
        : ITwilioMessageReceiver
    {
        private static readonly ILoggingService Logger = new LoggingService<TwilioMessageReceiver>();

        public async Task HandleMessageAsync(ReceiveTwilioSmsInput input)
        {
            var conversationCreated = false;

            // find the integration for this phone number

            var integration = await context.TwilioIntegrations.Include(x => x.Team)
                .FirstOrDefaultAsync(x => x.PhoneNumber == input.To);

            if (integration == null)
            {
                throw new Exception($"integration does not exist for twilio number: {input.To}");
            }

            if (integration.Deleted)
            {
                throw new Exception($"integration has been deleted for twilio number: {input.To}");
            }

            // see if a contact exists with this phone number

            var contact = await context.Contacts
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.Phone == input.From)
                .FirstOrDefaultAsync();

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = integration.SiteId,
                    Phone = input.From,
                    FallbackName = input.From
                };

                await contactService.CreateContactAsync(contact);
            }

            // see if they're currently in an open conversation

            var conversation = await context.Conversations.Include(x => x.Team)
                .Include(conversationBase => conversationBase.AutomationJob)
                .ThenInclude(automationJob => automationJob.AIConfiguration)
                .Include(conversation => conversation.Messages)
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.ContactId == contact.Id)
                .Where(x => x.Source == ConversationSource.TwilioSms)
                .FirstOrDefaultAsync(x => x.EndTimestamp == null);

            // handle STOP, UNSUBSCRIBE, etc.
            if (input.IsStopMessage())
            {
                Logger.Info($"received STOP message from {input.From}");

                await HandleStopMessageAsync(
                    siteId: integration.SiteId,
                    tenantPhoneNumber: integration.PhoneNumber,
                    contactPhoneNumber: input.From,
                    conversation: conversation
                );

                return;
            }

            //handle START
            if (input.IsStartMessage())
            {
                Logger.Info($"received START message from {input.From}");

                await HandleStartMessageAsync(siteId: integration.SiteId,
                    tenantPhoneNumber: integration.PhoneNumber, contactPhoneNumber: input.From,
                    conversation: conversation);

                return;
            }

            // create a new conversation if they're not in one.
            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Body);

            var message = new Message
            {
                Text = scrubbedText,
                Contact = contact,
                SiteId = integration.SiteId,
                Conversation = conversation,
                Type = MessageType.Contact,
            };

            if (conversation == null)
            {
                conversationCreated = true;

                var model = new CreateConversationModel
                {
                    SiteId = integration.SiteId,
                    ContactId = contact.Id,
                    TeamId = integration.TeamId,
                    Source = integration.IsIvr ? ConversationSource.TwilioIvr : ConversationSource.TwilioSms,
                };

                var (contactId, conversationBaseId) = await conversationService.StartAsync(model);
                conversation = context.Conversations.Where(x => x.Id == conversationBaseId)
                    .Include(x => x.Team)
                    .Include(x => x.Contact).Include(conversationBase => conversationBase.AutomationJob)
                    .ThenInclude(automationJob => automationJob.AIConfiguration)
                    .Include(conversation => conversation.Messages)
                    .FirstOrDefault();
            }

            if (conversation == null)
            {
                throw new Exception($"conversation does not exist for contact {contact.Id}");
            }

            foreach (var mediaObject in input.MediaObjects)
            {
                Logger.Info($"attaching {mediaObject}");

                message.Attachments.Add(new MessageAttachment
                {
                    Type = MessageAttachmentTypes.MapFromContentType(mediaObject.ContentType),
                    Url = mediaObject.Url
                });
            }
            var lastMessage = conversation.Messages.OrderByDescending(x => x.Timestamp).FirstOrDefault();
            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            if (!conversationCreated)
                await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();

            await clientHub.ReceiveMessageAsync(conversation, message);

            if (conversationCreated)
            {
                await clientHub.ConversationCreatedAsync(conversation.Id, conversation.SiteId);
            }
            else
            {
                if (!string.IsNullOrEmpty(conversation.AutomationJob?.Id) && lastMessage?.Type != MessageType.Contact)
                {
                    if (conversation.AutomationJob?.AIConfiguration != null || conversation.AutomationJob?.AIConfiguration?.Id != null)
                    {
                        await aiService.HandleChatCompletionAsync(conversation,
                            conversation.AutomationJob.AIConfiguration);
                    }
                    else
                    {
                        await automationService.ContinueAutomationAsync(conversation, message.Text);
                    }
                }

                if (!string.IsNullOrEmpty(conversation.WorkflowJob?.Id) && lastMessage?.Type != MessageType.Contact)
                {
                    if (conversation.AutomationJob?.AIConfiguration != null || conversation.AutomationJob?.AIConfiguration?.Id != null)
                    {
                        await aiService.HandleChatCompletionAsync(conversation,
                            conversation.AutomationJob.AIConfiguration);
                    }
                    else
                    {
                        BackgroundJob.Enqueue(() =>
                            workflowJobProcessor.ContinueJobAsync(conversation.WorkflowJob.Id, message.Text,
                                httpRequestData));
                    }
                }
            }
        }

        private async Task HandleStopMessageAsync(int siteId, string tenantPhoneNumber, string contactPhoneNumber,
            Conversation conversation)
        {
            if (conversation == null)
            {
                Logger.Info("Conversation does not exist yet.");
                return;
            }

            var existing = await context.SmsStopMessages
                .Where(x => x.SiteId == siteId)
                .SingleOrDefaultAsync(x => x.PhoneNumber == contactPhoneNumber);

            if (existing != null)
            {
                Logger.Info($"stop message already exists for {contactPhoneNumber}");
                return;
            }

            await context.SmsStopMessages.AddAsync(new SmsStopMessage
            {
                SiteId = siteId,
                PhoneNumber = contactPhoneNumber
            });

            Logger.Info($"creating stop message record for {contactPhoneNumber}");

            var systemMessage = new Message
            {
                SiteId = siteId,
                Text = "STOP message received from visitor.",
                Conversation = conversation,
                Type = MessageType.System,
                Color = Colors.Crimson500
            };

            await context.Messages.AddAsync(systemMessage);

            await context.SaveChangesAsync();

            await clientHub.ReceiveMessageAsync(conversation, systemMessage);

            // send one last sms back to the user to let them know they've unsubscribed.

            Logger.Info($"sending stop message confirmation to {contactPhoneNumber}");

            twilioApi.SendMessage(
                from: tenantPhoneNumber,
                to: contactPhoneNumber,
                body:
                "You have successfully been unsubscribed. You will not receive any more messages from this number. Reply START to resubscribe."
            );
        }

        private async Task HandleStartMessageAsync(int siteId, string tenantPhoneNumber, string contactPhoneNumber,
            Conversation conversation)
        {
            var conversationExists = conversation != null;

            var existing = await context.SmsStopMessages
                .Where(x => x.SiteId == siteId)
                .SingleOrDefaultAsync(x => x.PhoneNumber == contactPhoneNumber);

            if (existing == null)
            {
                Logger.Info($"Stop message does not exist for {contactPhoneNumber}");
                return;
            }

            context.SmsStopMessages.Remove(existing);

            Logger.Info($"removing stop message record for {contactPhoneNumber}");

            // let user know they were resubscribed successfully.

            Logger.Info($"sending start message confirmation to {contactPhoneNumber}");

            twilioApi.SendMessage(
                from: tenantPhoneNumber,
                to: contactPhoneNumber,
                body:
                "You have successfully been re-subscribed to messages from this number. Reply STOP to unsubscribe."
            );

            var systemMessage = new Message
            {
                SiteId = siteId,
                Text = "START message received from visitor.",
                Conversation = conversation,
                Type = MessageType.System
            };

            if (conversationExists)
            {
                await context.Messages.AddAsync(systemMessage);
            }

            await context.SaveChangesAsync();

            if (conversationExists)
            {
                await clientHub.ReceiveMessageAsync(conversation, systemMessage);
            }
        }
    }

    public class ReceiveTwilioSmsInput
    {
        public string ToCountry { get; set; }
        public string ToState { get; set; }
        public string SmsMessageSid { get; set; }
        public string ToCity { get; set; }
        public string FromZip { get; set; }
        public string SmsSid { get; set; }
        public string FromState { get; set; }
        public string SmsStatus { get; set; }
        public string FromCity { get; set; }
        public string Body { get; set; }
        public string FromCountry { get; set; }
        public string To { get; set; }
        public string ToZip { get; set; }
        public string MessageSid { get; set; }
        public string AccountSid { get; set; }
        public string From { get; set; }
        public string ApiVersion { get; set; }
        public List<MediaObject> MediaObjects { get; set; } = new();

        public bool IsStopMessage()
        {
            var normalized = Body.Trim().ToLowerInvariant();

            return normalized == "stop" ||
                   normalized == "stopall" ||
                   normalized == "unsubscribe" ||
                   normalized == "cancel" ||
                   normalized == "end" ||
                   normalized == "quit";
        }

        public bool IsStartMessage()
        {
            var normalized = Body.Trim().ToLowerInvariant();

            return normalized == "start" ||
                   normalized == "unstop";
        }
    }

    public class MediaObject
    {
        public string Url { get; set; }
        public string ContentType { get; set; }
    }
}