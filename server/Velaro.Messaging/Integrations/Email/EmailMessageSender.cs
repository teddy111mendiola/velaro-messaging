using System;
using System.Linq;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Integrations.Email
{
    
    public interface IEmailMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
    }

    public class EmailMessageSender(
        MessagingContext context,
        ClientHubSender clientHub,
        IEmailService emailService,
        IMessageService messageService,
        IMessageScrubberService scrubberService)
        : IEmailMessageSender
    {
        public async Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation)
        {
            if (conversation.AssignedUser == null)
            {
                throw new Exception("user is null.");
            }

            if (conversation.Contact == null)
            {
                throw new Exception("contact is null.");
            }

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
                Type = MessageType.User
            };

            await context.Messages.AddAsync(message);
            

            await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                conversation.Contact.Language, conversation.AssignedUser.Language);
            
            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            await context.SaveChangesAsync();

            await clientHub.ReceiveMessageAsync(conversation, message);
            
           //send the email
           await emailService.SendEmailAsync((EmailConversation)conversation, input.Text);
           
            return new SendMessageOutput {Success = true};
        }
    }
}
