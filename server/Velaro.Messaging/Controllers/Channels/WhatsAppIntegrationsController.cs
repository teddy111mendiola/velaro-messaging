using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers.Channels
{
    public class WhatsAppIntegrationsController(MessagingContext context) : ClientControllerBase
    {
        private readonly IHubContext<ClientHub> _clientHub;

        [HttpGet("WhatsApp/Integrations")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.WhatsAppIntegrations
                .Where(x => x.SiteId == SiteId)
                .Select(x => new
                {
                    x.Id,
                    x.SiteId,
                    x.TeamId,
                    x.PageId,
                    x.PageName,
                    x.AccessToken,
                    x.AuthToken,
                    x.BusinessId,
                    x.PhoneId,
                    x.Deleted,
                    x.DeletedBy
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpDelete("WhatsApp/Integrations/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {

            var integration = await context.WhatsAppIntegrations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NoContent();
            }

            context.WhatsAppIntegrations.Remove(integration);
            await context.SaveChangesAsync();

            return Ok();
        }
        
        
    }
    
}