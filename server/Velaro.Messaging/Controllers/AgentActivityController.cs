using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers
{
    public class AgentActivityController(MessagingContext context, MessengerHubSender messengerHub)
        : ClientControllerBase
    {
        [HttpPost("Agent/Activity/AgentTyping/{id}")]
        public async Task<IActionResult> AgentTypingAsync(int id)
        {
            var conversation = await context.Conversations
                .Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (conversation == null)
            {
                return NotFound();
            }

            await messengerHub.IsTypingAsync(conversation);

            return Ok();
        }
    }
}