using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Internal
{
    [Route("[controller]")]
    public class V10Controller(MessagingContext messagingContext, ConfigContext configContext, SyncService syncService)
        : ControllerBase
    {
        [HttpPost("Activate")]
        public async Task<IActionResult> ActivateUserAsync([FromBody] PostActivateUserModel model)
        {
            var workspaceUser = await messagingContext.WorkspaceUsers
                .Where(x => x.SiteId == model.SiteId)
                .Where(x => x.Id == model.WorkspaceUserId)
                .FirstOrDefaultAsync();

            if (workspaceUser == null)
            {
                return BadRequest("Workspace user not found");
            }

            var aspNetUser = await configContext.ApplicationUsers
                .Where(x => x.UserName == workspaceUser.Email)
                .FirstOrDefaultAsync();

            if (aspNetUser == null)
            {
                return BadRequest("AspNetUser not found");
            }

            workspaceUser.LicenseStatus = UserLicenseStatus.Active;
            workspaceUser.VelaroUserId = aspNetUser.UserId;

            await messagingContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("Upgrade")]
        public async Task<IActionResult> UpgradeAsync([FromBody] UpgradePostModel model)
        {
            if (model == null)
            {
                return BadRequest("Model is null");
            }

            if (model.SiteId == 0)
            {
                return BadRequest($"SiteId is 0.");
            }

            var siteId = model.SiteId;

            var site = configContext.Sites.FirstOrDefault(x => x.SiteId == siteId);

            if (site == null)
            {
                return BadRequest($"No site found for site id {siteId}");
            }

            var companyId = site.CompanyId;

            await syncService.Sync(siteId, companyId);
            return Ok();
        }
    }

    public class PostActivateUserModel
    {
        public int WorkspaceUserId { get; set; }
        public int SiteId { get; set; }
    }

    public class UpgradePostModel
    {
        public int SiteId { get; set; }
    }
}