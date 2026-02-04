using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Integrations.Common
{
    public interface IAutoResponder
    {
        Task HandleAutoResponse(Conversation conversation);
    }

    public class AutoResponder(MessagingContext context, IMessageSender messageSender) : IAutoResponder
    {
        public async Task HandleAutoResponse(Conversation conversation)
        {
            var autoResponses = await context.AutoResponses
                .Where(x => x.SiteId == conversation.SiteId)
                .ToListAsync();

            var autoResponseService = new AutoResponseService(autoResponses);

            var autoResponse = autoResponseService.GetAutoResponseForDate(DateTime.UtcNow);

            if (autoResponse != null)
            {
                await SendAutoResponseAsync(conversation, autoResponse);
            }
        }

        private async Task SendAutoResponseAsync(Conversation conversation, AutoResponse autoResponse)
        {
            await messageSender.SendAsync(new SendMessageInput
            {
                Text = autoResponse.MessageText,
                ConversationBaseId = conversation.Id,
                SiteId = conversation.SiteId,
                IsAutoResponse = true
            });
        }
    }
}
