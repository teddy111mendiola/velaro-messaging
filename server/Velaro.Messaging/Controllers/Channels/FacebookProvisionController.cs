using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Facebook;

namespace Velaro.Messaging.Controllers.Channels
{
    [ApiController]
    public class FacebookProvisionController(MessagingContext context, IFacebookApi facebookApi) : ClientControllerBase
    {
        [HttpPost, Route("Facebook/Provision")]
        public async Task<IActionResult> ProvisionAsync(ProvisionModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // get long lived user access token

            var longLivedUserAccessToken = await facebookApi.GetLongLivedUserAccessTokenAsync(model.UserAccessToken);
            var pages = await facebookApi.GetPagesAsync(model.UserId, longLivedUserAccessToken);

            // results in long lived page access token which does not expire

            foreach (var page in pages)
            {
                var integration = await context.FacebookIntegrations
                    .Where(x => x.SiteId == SiteId)
                    .FirstOrDefaultAsync(x => x.PageId == page.Id);

                if (integration == null)
                {
                    await context.AddAsync(new FacebookIntegration
                    {
                        SiteId = SiteId,
                        PageId = page.Id,
                        PageName = page.Name,
                        AccessToken = page.AccessToken
                    });
                }
                else
                {
                    integration.PageName = page.Name;
                    integration.AccessToken = page.AccessToken;
                    integration.Deleted = false;
                    integration.DeletedBy = null;
                }

                await facebookApi.SubscribeWebhooksAsync(page.Id, page.AccessToken);
            }

            await context.SaveChangesAsync();

            return Ok(new {success = true});
        }
    }

    public class ProvisionModel
    {
        [Required]
        public string UserId { get; set; } = "";

        [Required]
        public string UserAccessToken { get; set; } = "";
    }
}
