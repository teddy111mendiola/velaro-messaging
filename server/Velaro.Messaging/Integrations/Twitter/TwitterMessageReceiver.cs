using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Integrations.Twitter
{
    public interface ITwitterMessageReceiver
    {
        Task ReceiveMessagesAsync(TwitterProfile profile, List<Message> messages);
    }

    public class TwitterMessageReceiver(
        MessagingContext context,
        ClientHubSender clientHub,
        IRoutingService routingService,
        ContactService contactService)
        : ITwitterMessageReceiver
    {
        public async Task ReceiveMessagesAsync(TwitterProfile profile, List<Message> messages)
        {
            foreach (var message in messages)
            {
                await HandleMessageAsync(profile, message);
            }

            await context.SaveChangesAsync();
        }

        private async Task HandleMessageAsync(TwitterProfile profile, Message message)
        {
            var conversationCreated = false;

            var integration = await context.TwitterIntegrations
                .FirstOrDefaultAsync(x => x.UserId == message.SourceRecipientId);

            if (integration == null)
            {
                throw new Exception($"integration does not exist for twitter page: {message.SourceRecipientId}");
            }

            if (integration.Deleted)
            {
                throw new Exception($"integration has been deleted for twitter page: {message.SourceRecipientId}");
            }

            var contactTwitterDetail = await context.ContactTwitterDetails
                .Include(x => x.Contact)
                .Where(x => x.TwitterId == message.SourceSenderId)
                .Where(x => x.Contact.SiteId == integration.SiteId)
                .FirstOrDefaultAsync();

            var contact = contactTwitterDetail?.Contact;

            // create a new contact if none exists.

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = integration.SiteId,
                    Picture = profile.ProfileImageUrl,
                };
                contact.SetName(profile.Name);
                await contactService.CreateContactAsync(contact);
            }
            
            if (contactTwitterDetail == null)
            {
                contact = new Contact
                {
                    SiteId = integration.SiteId,
                    Picture = profile.ProfileImageUrl,
                };
                contact.SetName(profile.Name);
                contactTwitterDetail = new ContactTwitterDetail
                {
                    TwitterId = message.SourceSenderId,
                    Contact = contact
                };

                await context.ContactTwitterDetails.AddAsync(contactTwitterDetail);
            }

            var conversation = await context.Conversations
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.ContactId == contact.Id)
                .FirstOrDefaultAsync(x => x.EndTimestamp == null);

            // create a new conversation if they're not in one.

            if (conversation == null)
            {
                conversationCreated = true;

                conversation = new Conversation
                {
                    SiteId = integration.SiteId,
                    TeamId = integration.GroupId.GetValueOrDefault(),
                    Contact = contact,
                    Source = ConversationSource.Twitter,
                };

                await context.Conversations.AddAsync(conversation);
                await context.SaveChangesAsync();
                
                var conversationTwitterIntegration = new ConversationTwitterIntegration
                {
                    Conversation = conversation,
                    TwitterIntegration = integration
                };

                var routingRequest = new RoutingRequest
                {
                    ConversationBaseId = conversation.Id,
                    SiteId = conversation.SiteId
                };
                await routingService.RouteConversationAsync(routingRequest);
                await context.Conversations.AddAsync(conversation);
                await context.ConversationTwitterIntegrations.AddAsync(conversationTwitterIntegration);
            }

            message.SiteId = integration.SiteId;
            message.ContactId = contact.Id;
            message.Conversation = conversation;

            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            await context.Messages.AddAsync(message);

            if (conversationCreated)
            {
                await clientHub.ConversationCreatedAsync(conversation.Id, conversation.SiteId);

            }
            await clientHub.ReceiveMessageAsync(conversation, message);
        }
    }
}
