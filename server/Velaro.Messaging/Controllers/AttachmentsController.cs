using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    public class AttachmentsController(
        MessagingContext context,
        BlobStorageService blobStorageService,
        IHubContext<ClientHub> clientHub,
        IHubContext<MessengerHub> messengerHub)
        : ClientControllerBase
    {
        [HttpDelete("Attachments/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var attachment = await context.MessageAttachments
                .Include(x => x.Message)
                .ThenInclude(x => x.Conversation)
                .ThenInclude(x => x.Team)
                .Where(x => x.Message.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (attachment == null)
            {
                return NoContent();
            }

            var conversation = attachment.Message.Conversation;
            context.MessageAttachments.Remove(attachment);

            if (attachment.BlobName != null)
            {
                await blobStorageService.DeleteAttachmentAsync(attachment.BlobName);
            }

            await context.SaveChangesAsync();

            await clientHub.Clients.TeamGroup(conversation.Team.Id)
                .SendAsync("delete-attachment", new
                {
                    conversationBaseId = attachment.Message.ConversationBaseId,
                    messageId = attachment.MessageId,
                    attachmentId = id,
                });

            if (conversation.Source == ConversationSource.Web)
            {
                await messengerHub.Clients.ContactGroup(conversation.ContactId)
                    .SendAsync("delete-attachment", new
                    {
                        conversationBaseId = attachment.Message.ConversationBaseId,
                        messageId = attachment.MessageId,
                        attachmentId = id,
                    });
            }

            return Ok(new { });
        }
    }
}