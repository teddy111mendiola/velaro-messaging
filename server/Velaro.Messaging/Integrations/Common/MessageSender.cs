using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Email;
using Velaro.Messaging.Integrations.Facebook;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Messaging.Integrations.Web;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Integrations.Common
{
    public interface IMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input);
    }

    public class MessageSender(
        MessagingContext context,
        IFacebookMessageSender facebookMessageSender,
        ITwitterMessageSender twitterMessageSender,
        IWebMessageSender webMessageSender,
        ITwilioMessageSender twilioMessageSender,
        IEmailMessageSender emailMessageSender,
        IWhatsAppMessageSender whatsAppMessageSender,
        IHubContext<ClientHub> clientHub,
        IMessageService messageService)
        : IMessageSender
    {
        private readonly IMessageService _messageService = messageService;

        public async Task<SendMessageOutput> SendAsync(SendMessageInput input)
        {
            var conversation = await context.Conversations
                .Where(x => x.SiteId == input.SiteId)
                .Include(x => x.AssignedUser)
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .Include(x => x.WorkflowJobs)
                .FirstOrDefaultAsync(x => x.Id == input.ConversationBaseId);

            if (conversation == null)
            {
                throw new Exception("conversation is null.");
            }

            if (string.IsNullOrEmpty(conversation.Source))
            {
                return new SendMessageOutput
                {
                    Success = false,
                    ErrorMessage = "conversation source not found."
                };
            }

            if (conversation.FirstResponseTimestamp == null && !input.IsAutoResponse)
            {
                conversation.FirstResponseTimestamp = DateTimeOffset.UtcNow;
            }

            if (conversation.UnassignWarningTimestamp != null)
            {
                conversation.UnassignWarningTimestamp = null;
                var conversationViewModel = new InboxViewModel(conversation);
                await clientHub.Clients.TeamGroup(conversation.Team.Id)
                    .SendAsync("unassign-warning", new {conversation = conversationViewModel});
            }

            return conversation.Source switch
            {
                ConversationSource.Facebook => await facebookMessageSender.SendAsync(input, conversation),
                ConversationSource.Twitter => await twitterMessageSender.SendAsync(input, conversation),
                ConversationSource.Web => await webMessageSender.SendAsync(input, conversation),
                ConversationSource.TwilioSms => await twilioMessageSender.SendAsync(input, conversation),
                ConversationSource.Email => await emailMessageSender.SendAsync(input, conversation),
                ConversationSource.WhatsApp => await whatsAppMessageSender.SendAsync(input, conversation),
                _ => throw new NotImplementedException()
            };
        }
    }
}
