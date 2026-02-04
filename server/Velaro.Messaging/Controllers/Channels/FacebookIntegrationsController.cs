using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Facebook;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Channels
{
    public class FacebookIntegrationsController(MessagingContext context, IFacebookApi facebookApi)
        : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<FacebookIntegrationsController>();

        [HttpGet("Facebook/Integrations")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.FacebookIntegrations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Deleted == false)
                .Select(x => new
                {
                    x.Id,
                    x.PageId,
                    x.PageName,
                    GroupName = x.Team.Name
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpGet("Facebook/Integrations/{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var integration = await context.FacebookIntegrations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NotFound();
            }

            return Ok(new FacebookIntegrationViewModel(integration));
        }

        [HttpPut("Facebook/Integrations/{id}")]
        public async Task<IActionResult> PutAsync(int id, IntegrationForm form)
        {
            var integration = await context.FacebookIntegrations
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

            return Ok(new FacebookIntegrationViewModel(integration));
        }

        [HttpDelete("Facebook/Integrations/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var integration = await context.FacebookIntegrations.FindAsync(id);

            try
            {
                if (integration.AccessToken != null)
                {
                    await facebookApi.UnsubscribeWebhooksAsync(integration.PageId, integration.AccessToken);
                }
            }
            catch (FacebookClientException ex)
            {
                if (ex.ErrorType == "OAuthException" && ex.ErrorCode == 100)
                {
                    Logger.Warn( "unsubscribe may have failed.");
                }
                else
                {
                    throw;
                }
            }

            integration.AccessToken = null;
            integration.Deleted = true;
            integration.DeletedBy = User.Identity!.Name;

            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
