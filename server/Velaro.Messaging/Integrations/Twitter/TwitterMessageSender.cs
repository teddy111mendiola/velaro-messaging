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

namespace Velaro.Messaging.Integrations.Twitter
{
    public interface ITwitterMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
    }

    public class TwitterMessageSender(
        MessagingContext context,
        ITwitterApi twitterApi,
        IHubContext<ClientHub> hub,
        IMessageService messageService,
        IMessageScrubberService scrubberService)
        : ITwitterMessageSender
    {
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
                Type = "user"
            };

            await context.Messages.AddAsync(message);
            
            await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                conversation.Contact.Language, conversation.AssignedUser.Language);
            
            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            var integration = await context.ConversationTwitterIntegrations
                .Where(x => x.ConversationBaseId == conversation.Id)
                .Select(x => x.TwitterIntegration)
                .FirstOrDefaultAsync();

            var recipientUserId = await context.ContactTwitterDetails
                .Where(x => x.ContactId == conversation.ContactId)
                .Select(x => x.TwitterId)
                .SingleOrDefaultAsync();

            await twitterApi.SendDirectMessageAsync(
                integration.Token,
                integration.TokenSecret,
                recipientUserId,
                input.Text);

            await context.SaveChangesAsync();

            await hub.Clients.TenantGroup(integration.SiteId)
                .SendAsync("receive-message", new ClientHubReceiveMessageModel(conversation, message));

            return new SendMessageOutput
            {
                Success = true
            };
        }
    }
}