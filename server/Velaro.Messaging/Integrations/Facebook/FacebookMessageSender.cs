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
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.Facebook
{
    public interface IFacebookMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
    }

    public class FacebookMessageSender(
        MessagingContext context,
        IFacebookApi facebookApi,
        IHubContext<ClientHub> hub,
        IMessageService messageService,
        IMessageScrubberService scrubberService)
        : IFacebookMessageSender
    {

        private static readonly ILoggingService Logger = new LoggingService<FacebookMessageSender>();
        public async Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation)
        {
            Logger.Info($"Attempting to send message for ConversationId: {conversation.Id}, UserId: {input.UserId}");

            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Text);

            var message = new Message
            {
                UserId = input.UserId,
                SiteId = input.SiteId,
                Text = scrubbedText,
                Conversation = conversation,
                IsAutoResponse = input.IsAutoResponse,
                Type = MessageType.User
            };

            await context.Messages.AddAsync(message);
            Logger.Info($"Message added to context for SiteId: {input.SiteId}, Text: {input.Text}");

            await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                conversation.Contact.Language, conversation.AssignedUser.Language);

            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            var accessToken = await context.ConversationFacebookIntegrations
                .Where(x => x.ConversationBaseId == conversation.Id)
                .Select(x => x.FacebookIntegration.AccessToken)
                .FirstOrDefaultAsync();

            if (accessToken == null)
            {
                Logger.Warn($"No access token found for ConversationId: {conversation.Id}");
            }

            var recipientPsid = await context.ContactFacebookDetails
                .Where(x => x.ContactId == conversation.ContactId)
                .Select(x => x.FacebookId)
                .SingleOrDefaultAsync();

            if (recipientPsid == null)
            {
                Logger.Warn($"No FacebookId found for ContactId: {conversation.ContactId}");
            }

            try
            {
                Logger.Info($"Sending Facebook message to PSID: {recipientPsid}");
                await facebookApi.SendMessageTextAsync(accessToken, recipientPsid, text: input.Text);
                Logger.Info("Facebook message sent successfully.");
            }
            catch (FacebookClientException ex)
            {
                // Messages can only be sent back to a visitor within 24 hours of
                // receiving a message from that visitor.
                Logger.Warn($"Facebook API error while sending message. Type: {ex.ErrorType}, Code: {ex.ErrorCode}, Message: {ex.ErrorMessage}");

                if (ex.ErrorType == "OAuthException" && ex.ErrorCode == 10)
                {
                    return new SendMessageOutput
                    {
                        Success = false,
                        ErrorMessage = ex.ErrorMessage
                    };
                }
                
                if (ex.ErrorType == "OAuthException" && ex.ErrorCode == 230)
                {
                    return new SendMessageOutput
                    {
                        Success = false,
                        ErrorMessage = ex.ErrorMessage
                    };
                }
            
                throw;
            }

            await context.SaveChangesAsync();
            Logger.Info("Changes saved to database.");

            await hub.Clients.TenantGroup(input.SiteId)
                .SendAsync("receive-message", new ClientHubReceiveMessageModel(conversation, message));
            Logger.Info($"Client hub notified for SiteId: {input.SiteId}, ConversationId: {conversation.Id}");

            return new SendMessageOutput {Success = true};
        }
    }
}
