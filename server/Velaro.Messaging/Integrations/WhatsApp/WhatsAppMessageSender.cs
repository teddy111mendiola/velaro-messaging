using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.WhatsApp
{
    public interface IWhatsAppMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
        Task<SendMessageOutput> SendBotMessageAsync(Message message);
    }

    public class WhatsAppMessageSender(
        MessagingContext context,
        IHubContext<ClientHub> hub,
        IWhatsAppApi whatsAppApi,
        IMessageService messageService,
        ClientHubSender clientHub,
        IMessageScrubberService scrubberService)
        : IWhatsAppMessageSender
    {
        private readonly IHubContext<ClientHub> _hub = hub;
        private static readonly ILoggingService Logger = new LoggingService<WhatsAppMessageSender>();

        public async Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation)
        {
            var message = await InitializeMessage(input, conversation);
            await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();
            await clientHub.ReceiveMessageAsync(conversation, message);
            
            if (!LanguageService.IsLanguageSame(message.Language, conversation.Contact.Language) && conversation.AssignedUser.ChatTranslationsEnabled)
            {
                await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                    conversation.Contact.Language, conversation.AssignedUser.Language);
                
                var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversation.SiteId, conversation.Id, message.Id,
                    conversation.Contact.Language);
                message.Text = translatedMessage.Text;
            }
            
            if (conversation.WorkflowJob != null)
            {
                message.Bot = conversation.WorkflowJob.Bot;
                message.Type = MessageType.Bot;
            }
            
            return await SendAsync(message);
        }

        public async Task<SendMessageOutput> SendBotMessageAsync(Message message)
        {
            return await SendAsync(message);
        }

        private async Task<SendMessageOutput> SendAsync(Message message)
        {
            var conversation = message.Conversation;

            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            var integration = await context.WhatsAppIntegrations
                .Where(x => x.SiteId == conversation.SiteId && x.TeamId == conversation.TeamId)
                .FirstOrDefaultAsync();

            if (integration == null)
            {
                throw new Exception($"no WhatsApp integration found for {message.SiteId}");
            }

            var tenantPhoneNumber = integration.PageId;
            var contactPhoneNumber = Regex.Replace(conversation.Contact.Phone, "[^0-9a-zA-Z]+", "");
            var receivedStopMessage = await HasReceivedStopMessageAsync(message.SiteId, contactPhoneNumber);

            if (receivedStopMessage)
            {
                return new SendMessageOutput
                {
                    Success = false,
                    ErrorMessage = "Received STOP message from contact."
                };
            }

            // MMS documentation if we eventually want to attach images. For now, we'll just send attachment links.
            // https://support.WhatsApp.com/hc/en-us/articles/360018832773-WhatsApp-Programmable-SMS-Supported-File-Types-and-Size-Limits-for-MMS-Media-Messages
            Logger.Info($"Attemping to Send Message via WhatsApp for tenant: {message.SiteId} to number: {contactPhoneNumber} with message text {message.Text}");

            var isDoc = await CheckIfUrlIsDocument(message.Text);

            if (isDoc)
            {
                await whatsAppApi.SendMMSMessage(
                    siteId: message.SiteId,
                    teamId: message.Conversation.TeamId,
                    recipientPhone: contactPhoneNumber,
                    contentUrl: message.Text
                );
            }
            else
            {
                await whatsAppApi.SendTextMessage(
                    siteId: message.SiteId,
                    teamId: message.Conversation.TeamId,
                    recipientPhone: contactPhoneNumber,
                    message: message.Text
                );
            }

            foreach (var attachment in message.Attachments)
            {
                await whatsAppApi.SendMMSMessage(
                    siteId: message.SiteId,
                    teamId: message.Conversation.TeamId,
                    recipientPhone: contactPhoneNumber,
                    contentUrl: attachment.Url
                );
            }

            // we moved this save changes a level up to account for translation - leaving this here commented out just in case its impacting something we cant think of
            //await _context.SaveChangesAsync();

            return new SendMessageOutput
            {
                Success = true
            };
        }

        private async Task<bool> HasReceivedStopMessageAsync(int siteId, string phoneNumber)
        {
            return await context.SmsStopMessages
                .Where(x => x.SiteId == siteId)
                .AnyAsync(x => x.PhoneNumber == phoneNumber);
        }
        
        private async Task<bool> CheckIfUrlIsDocument(string textInput)
        {
            var isUri = Uri.IsWellFormedUriString(textInput, UriKind.RelativeOrAbsolute);
            var isDoc = false;
            if (isUri)
            {
                isDoc = textInput.EndsWith("pdf");
            }
            return isDoc;
        }

        private async Task<Message> InitializeMessage(SendMessageInput input, Conversation conversation)
        {
            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Text);

            return new Message
            {
                UserId = input.UserId,
                SiteId = input.SiteId,
                Text = scrubbedText,
                Conversation = conversation,
                IsAutoResponse = input.IsAutoResponse,
                //Language = conversation.AssignedUser.Language,
                Type = MessageType.User,
                Attachments = input.Attachments.Select(x => x.ToEntity()).ToList()
            };
        }
    }
}
