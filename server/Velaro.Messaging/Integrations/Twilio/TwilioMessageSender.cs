using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Integrations.Twilio
{
    public interface ITwilioMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
        Task<SendMessageOutput> SendBotMessageAsync(Message message);
    }

    public class TwilioMessageSender(
        MessagingContext context,
        IHubContext<ClientHub> hub,
        ITwilioApi twilioApi,
        IMessageService messageService,
        ClientHubSender clientHub,
        IMessageScrubberService scrubberService)
        : ITwilioMessageSender
    {
        private readonly IHubContext<ClientHub> _hub = hub;

        public async Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation)
        {
            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Text);

            var message = new Message
            {
                UserId = input.UserId,
                SiteId = input.SiteId,
                Text = scrubbedText,
                Conversation = conversation,
                IsAutoResponse = input.IsAutoResponse,
                Attachments = input.Attachments.Select(x => x.ToEntity()).ToList(),
                Type = MessageType.User,
            };

            if (conversation.WorkflowJob != null)
            {
                message.Bot = conversation.WorkflowJob.Bot;
                message.Type = MessageType.Bot;
            }

            await context.Messages.AddAsync(message);

            if (conversation.AssignedUser != null)
            {
                if (conversation.AssignedUser.ChatTranslationsEnabled)
                {
                    await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                        conversation.Contact.Language, conversation.AssignedUser.Language);
                }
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
            
            var integration = await context.TwilioIntegrations
                .Where(x => x.SiteId == message.SiteId)
                .FirstOrDefaultAsync();

            if (integration == null)
            {
                throw new Exception($"no twilio integration found for {message.SiteId}");
            }
            
            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            var tenantPhoneNumber = integration.PhoneNumber;
            var contactPhoneNumber = conversation.Contact.Phone;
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
            // https://support.twilio.com/hc/en-us/articles/360018832773-Twilio-Programmable-SMS-Supported-File-Types-and-Size-Limits-for-MMS-Media-Messages

            twilioApi.SendMessage(
                from: tenantPhoneNumber,
                to: contactPhoneNumber,
                body: message.Text
            );

            foreach (var attachment in message.Attachments)
            {
                // todo: URL shortening.
                twilioApi.SendMessage(
                    from: tenantPhoneNumber,
                    to: contactPhoneNumber,
                    body: attachment.Url
                );
            }

            await context.SaveChangesAsync();

            await clientHub.ReceiveMessageAsync(conversation, message);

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
    }
}
