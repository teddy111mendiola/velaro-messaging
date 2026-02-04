using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ConversationAttributesController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("")]
        public async Task<IActionResult> ListAsync(long conversationBaseId)
        {
            var att = await context.ConversationAttributes
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .Where(x => x.ConversationBase.SiteId == SiteId)
                .ToListAsync();
            return Ok(att.Select(x => new { x.Name, x.Value }));
        }
    }
}