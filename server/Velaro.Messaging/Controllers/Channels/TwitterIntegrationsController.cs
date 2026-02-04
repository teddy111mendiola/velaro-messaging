using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers.Channels
{
    public class TwitterIntegrationsController(MessagingContext context, ITwitterApi twitterApi) : ClientControllerBase
    {
        [HttpGet("Twitter/Integrations")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.TwitterIntegrations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Deleted == false)
                .Select(x => new
                {
                    x.Id,
                    x.ScreenName,
                    GroupName = x.Team.Name
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpGet("Twitter/Integrations/{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var integration = await context.TwitterIntegrations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NotFound();
            }

            return Ok(new TwitterIntegrationViewModel(integration));
        }

        [HttpPut("Twitter/Integrations/{id}")]
        public async Task<IActionResult> PutAsync(int id, IntegrationForm form)
        {
            var integration = await context.TwitterIntegrations
                .Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NoContent();
            }

            integration.Team = await context.Teams
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == form.GroupId);

            await context.SaveChangesAsync();

            return Ok(new TwitterIntegrationViewModel(integration));
        }
        
        [HttpDelete("Twitter/Integrations/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var integration = await context.TwitterIntegrations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NoContent();
            }

            await twitterApi.DeleteWebhookAsync(integration.WebhookId, integration.Token, integration.TokenSecret);

            integration.Deleted = true;
            integration.DeletedBy = User?.Identity?.Name;

            await context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class IntegrationForm
    {
        public int? GroupId { get; set; }
    }
}
