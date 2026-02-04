using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerTransferController(
        TransferService transferService,
        MessagingContext context)
        : MessengerControllerBase
    {
        [HttpPost("Messenger/TransferFromAIToAgent/{id:long}")]
        public async Task<IActionResult> PostAsync( long id)
        {
            var conversation = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);
            
            if (conversation == null)
            {
                return NotFound();
            }
            var request = new TransferRequest
            {
                ConversationBaseId = conversation.Id,
                SiteId = conversation.SiteId,
                TeamId = conversation.TeamId,
                OnlyToAgents = true
            };
            await transferService.TransferConversationAsync(request);
            return Ok();
        }
    }
}