using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerActivityController(MessagingContext context, ClientHubSender clientHub)
        : MessengerControllerBase
    {
        [HttpPost("Messenger/Activity")]
        public async Task<IActionResult> PostAsync([FromBody] ActivityModel model)
        {
            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == model.ContactId);

            if (contact == null)
            {
                return NotFound();
            }

            contact.LastActivity = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return NoContent();
        }


        [HttpPost("Messenger/Activity/VisitorTyping/{id}")]
        public async Task<IActionResult> VisitorTypingAsync(int id)
        {
            var conversation = await context.Conversations
                .Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (conversation == null)
            {
                return NotFound();
            }

            await clientHub.IsTypingAsync(conversation);

            return Ok();
        }

        [HttpPost("Messenger/Activity/VisitorLeftChat/{id}")]
        public async Task<IActionResult> VisitorLeftChat(int id)
        {
            var conversation = await context.Conversations
                .Include(x => x.Team)
                .Include(x => x.Contact)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (conversation == null)
            {
                return NotFound();
            }

            conversation.ContactStatus = ContactStatus.Exited;

            if (conversation.Status == ConversationStatus.Open)
            {
                var systemMessage = new Message
                {
                    SiteId = conversation.SiteId,
                    Text = conversation.Contact?.DisplayName + " has left the chat",
                    Conversation = conversation,
                    Type = MessageType.System,
                    Color = Colors.Crimson500
                };
                conversation.LastMessageText = systemMessage.Text;
                await context.Messages.AddAsync(systemMessage);
                await clientHub.ReceiveMessageAsync(conversation, systemMessage);
                await clientHub.ContactLeftChatAsync(conversation);
            }

            await context.SaveChangesAsync();
            return Ok();
        }
    }

    public class ActivityModel
    {
        public long ContactId { get; set; }
    }
}