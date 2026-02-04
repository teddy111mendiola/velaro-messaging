using System;
using System.Linq;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Integrations.Web
{
    public interface IWebMessageSender
    {
        Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation);
    }

    public class WebMessageSender(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        IMessageService messageService,
        IMessageScrubberService scrubberService)
        : IWebMessageSender
    {
        public async Task<SendMessageOutput> SendAsync(SendMessageInput input, Conversation conversation)
        {
            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Text);

            var message = new Message
            {
                UserId = input.IsAutoResponse ? null : input.UserId,
                SiteId = input.SiteId,
                Text = scrubbedText,
                Conversation = conversation,
                IsAutoResponse = input.IsAutoResponse,
                Language = conversation.AssignedUser?.Language ?? conversation.Contact.Language,
                Type = MessageType.User,
                Attachments = input.Attachments.Select(x => x.ToEntity()).ToList(),
            };

            await context.Messages.AddAsync(message);


            conversation.LastMessageText = message.Text;
            conversation.LastMessageTimestamp = message.Timestamp;

            try
            {
                await context.SaveChangesAsync();

                // Always create translations for messenger customers if message language differs from contact language
                if (!LanguageService.IsLanguageSame(message.Language, conversation.Contact.Language))
                {
                    await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                        conversation.Contact.Language, conversation.AssignedUser?.Language ?? message.Language);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            await clientHub.ReceiveMessageAsync(conversation, message);

            // Always send translated message to messenger customer if message language differs from contact language
            if (!LanguageService.IsLanguageSame(message.Language, conversation.Contact.Language))
            {
                var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversation.SiteId,
                    conversation.Id, message.Id,
                    conversation.Contact.Language);

                await messengerHub.ReceiveMessageAsync(translatedMessage);
            }
            else
            {
                await messengerHub.ReceiveMessageAsync(message);
            }

            return new SendMessageOutput { Success = true };
        }
    }
}