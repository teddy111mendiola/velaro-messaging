using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Integrations.Email
{
    public interface IEmailMessageReceiver
    {
        Task HandleMessageAsync(EmailMessageInput input);
    }

    public class EmailMessageReceiver(
        MessagingContext context,
        ClientHubSender clientHub,
        IRoutingService routingService,
        ContactService contactService,
        IMessageScrubberService scrubberService)
        : IEmailMessageReceiver
    {
        public async Task HandleMessageAsync(EmailMessageInput input)
        {
            var siteId = DetermineTenant(input);
            
            var from = MailHelper.StringToEmailAddress(input.From); //this gets us the name  
            from.Email = input.Sender; // for now, input.Sender is better than what you might get from the MailHelper
            
            var to = MailHelper.StringToEmailAddress(input.To);
            to.Email = input.Recipient; //same here
            
            var conversationCreated = false;

            var contact = await context.Contacts
                .Where(x => x.SiteId == siteId)
                .SingleOrDefaultAsync(x => x.Email == from.Email);

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = siteId,
                    Email = from.Email
                };
                contact.SetName(from.Name);
                await contactService.CreateContactAsync(contact);
            }

            var conversation = await context.EmailConversations
                .Where(x => x.SiteId == siteId)
                .Where(x => x.ContactId == contact.Id)
                .Where(x => x.Status == ConversationStatus.Open)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                conversationCreated = true;

                conversation = new EmailConversation
                {
                    SiteId = siteId,
                    Contact = contact,
                };

                await context.Conversations.AddAsync(conversation);
                await context.SaveChangesAsync();
                
                var routingRequest = new RoutingRequest
                {
                    SiteId = siteId,
                    ConversationBaseId = conversation.Id
                };
                await routingService.RouteConversationAsync(routingRequest);
                await context.Conversations.AddAsync(conversation);
            }

            conversation.Subject = input.Subject;
            conversation.LatestMessageId = input.MessageId;
            conversation.LatestReferences = input.References;

            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.StrippedText);

            var message = new Message
            {
                Text = scrubbedText,
                Contact = contact,
                SiteId = siteId,
                Conversation = conversation,
                Type = MessageType.Contact
            };

            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();

            if (conversationCreated)
            {
                await clientHub.ConversationCreatedAsync(conversation.Id, siteId);
            }

            await clientHub.ReceiveMessageAsync(conversation, message);
        }

        private int DetermineTenant(EmailMessageInput input)
        {
            return 1;
        }
    }

    public class EmailMessageInput
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Recipient { get; set; }
        public string Sender { get; set; }
        public string Subject { get; set; }
        public string StrippedText { get; set; } 
        public string StrippedHtml { get; set; } 
        public string MessageId { get; set; } 
        public string References { get; set; } 
    }
}