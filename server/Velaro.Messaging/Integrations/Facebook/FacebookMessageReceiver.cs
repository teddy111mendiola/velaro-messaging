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
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.Facebook
{
    public interface IFacebookMessageReceiver
    {
        Task ReceiveMessagesAsync(List<Message> messages);
    }

    public class FacebookMessageReceiver(
        MessagingContext context,
        IFacebookApi facebookApi,
        ClientHubSender clientHub,
        IRoutingService routingService,
        IGoogleTranslateService googleTranslateService,
        ConversationService conversationService,
        ContactService contactService)
        : IFacebookMessageReceiver
    {

        private static readonly ILoggingService Logger = new LoggingService<FacebookMessageReceiver>();

        public async Task ReceiveMessagesAsync(List<Message> messages)
        {
            foreach (var message in messages)
            {
                await HandleMessageAsync(message);
            }

            await context.SaveChangesAsync();
        }

        private async Task HandleMessageAsync(Message message)
        {
            var conversationCreated = false;

            var integration = await context.FacebookIntegrations
                .FirstOrDefaultAsync(x => x.PageId == message.SourceRecipientId);

            if (integration == null)
                throw new Exception($"integration does not exist for facebook page: {message.SourceRecipientId}");

            if (integration.Deleted)
                throw new Exception($"integration has been deleted for facebook page: {message.SourceRecipientId}");

            if (integration.AccessToken == null)
                throw new Exception($"integration token does not exist for facebook page: {message.SourceRecipientId}");

            ContactFacebookDetail contactFacebookDetail = null;
            Contact contact = null;

            contactFacebookDetail = await context.ContactFacebookDetails
                .Include(x => x.Contact)
                .FirstOrDefaultAsync(x =>
                    x.FacebookId == message.SourceSenderId &&
                    x.Contact.SiteId == integration.SiteId);

            if (contactFacebookDetail != null)
            {
                contact = contactFacebookDetail.Contact;
                Logger.Info($"Found existing ContactFacebookDetail for FacebookId: {message.SourceSenderId}, ContactId: {contact.Id}");
            }
            else
            {
                Logger.Info($"Fetching Facebook profile for FacebookId: {message.SourceSenderId}");
                var profile = await facebookApi.GetProfileAsync(message.SourceSenderId, integration.AccessToken);

                contact = await context.Contacts
                    .FirstOrDefaultAsync(x =>
                        x.SiteId == integration.SiteId &&
                        x.FirstName == profile.FirstName &&
                        x.LastName == profile.LastName);

                if (contact == null)
                {
                    Logger.Info($"Creating new Contact: {profile.FirstName} {profile.LastName} for SiteId: {integration.SiteId}");
                    contact = new Contact
                    {
                        SiteId = integration.SiteId,
                        Picture = profile.ProfilePic,
                        FirstName = profile.FirstName,
                        LastName = profile.LastName
                    };

                    await context.Contacts.AddAsync(contact);
                    await context.SaveChangesAsync();
                }


                Logger.Info($"Creating ContactFacebookDetail for ContactId: {contact.Id}, FacebookId: {message.SourceSenderId}");
                contactFacebookDetail = new ContactFacebookDetail
                {
                    FacebookId = message.SourceSenderId,
                    ContactId = contact.Id
                };

                try
                {
                    await context.ContactFacebookDetails.AddAsync(contactFacebookDetail);
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    Logger.Warn($"DbUpdateException when saving ContactFacebookDetail for FacebookId: {message.SourceSenderId}. Retrying fetch. Error: {ex.Message}");
                    contactFacebookDetail = await context.ContactFacebookDetails
                        .Include(x => x.Contact)
                        .FirstOrDefaultAsync(x => x.FacebookId == message.SourceSenderId);

                    contact = contactFacebookDetail?.Contact;
                }
            }

            var conversation = await context.Conversations
                .Where(x => x.SiteId == integration.SiteId && x.ContactId == contact.Id)
                .FirstOrDefaultAsync(x => x.EndTimestamp == null);

            var newConvo = false;
            if (conversation == null)
            {
                Logger.Info($"No active conversation found. Creating new conversation for ContactId: {contact.Id}");
       
                var messageLanguage = "";
                if (string.IsNullOrEmpty(contact.Language))
                {
                    messageLanguage = await googleTranslateService.DetectLanguage(message.Language);
                    contact.Language = messageLanguage;
                }

                var model = new CreateConversationModel
                {
                    SiteId = integration.SiteId,
                    ContactId = contact.Id,
                    TeamId = (int)integration.TeamId,
                    Language = contact.Language,
                    InitialMessage = message,
                    Source = ConversationSource.Facebook
                };


                conversationCreated = true;
                Logger.Info($"Created new conversation for ContactId: {contact.Id}");
                var (createdContactId, createdConvoId) = await conversationService.StartAsync(model);

                conversation = await context.Conversations
                    .Where(x => x.SiteId == integration.SiteId && x.Id == createdConvoId)
                    .Include(x => x.Attributes)
                    .Include(c => c.AutomationJob).ThenInclude(job => job.AIConfiguration)
                    .Include(c => c.Notes)
                    .Include(c => c.Contact)
                    .Include(c => c.AssignedUser)
                    .Include(c => c.Messages)
                    .Include(c => c.WorkflowJobs)
                    .FirstOrDefaultAsync(x => x.EndTimestamp == null);

                if (conversation == null)
                    throw new Exception("conversation not found");

                var conversationFacebookIntegration = new ConversationFacebookIntegration
                {
                    Conversation = conversation,
                    FacebookIntegration = integration
                };

                Logger.Info($"Routing conversation Id: {conversation.Id} for SiteId: {conversation.SiteId}");
                var routingRequest = new RoutingRequest
                {
                    SiteId = conversation.SiteId,
                    ConversationBaseId = conversation.Id
                };

                await routingService.RouteConversationAsync(routingRequest);
                await context.ConversationFacebookIntegrations.AddAsync(conversationFacebookIntegration);
                await context.SaveChangesAsync();

                newConvo = true;
            }

            message.SiteId = integration.SiteId;
            message.ContactId = contact.Id;
            message.Conversation = conversation;

            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            if (!newConvo)
            {
                Logger.Info($"Adding new message to existing conversation Id: {conversation.Id}");
                await context.Messages.AddAsync(message);
            }

            if (conversationCreated)
            {
                Logger.Info($"Notifying client hub: conversation created Id: {conversation.Id}");
                await clientHub.ConversationCreatedAsync(conversation.Id, conversation.SiteId);
            }

            Logger.Info($"Pushing message to client hub for conversation Id: {conversation.Id}");
             await clientHub.ReceiveMessageAsync(conversation, message);
        }
    }
}