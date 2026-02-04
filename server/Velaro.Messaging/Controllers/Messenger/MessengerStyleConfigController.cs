using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerStyleConfigController(MessagingContext context, TriggerRuleRunner triggerRuleRunner)
        : MessengerControllerBase
    {
        private readonly ILoggingService _logger = new LoggingService<MessengerStyleConfigController>();

        [HttpGet("Messenger/StyleConfig")]
        public async Task<IActionResult> GetAsync()
        {
            if (SiteId <= 0)
            {
                _logger.Warn("Missing siteId in messenger controller.");
                return BadRequest("Missing siteId.");
            }

            var deployment = context.Deployments
                .Where(x => x.SiteId == SiteId).Where(x => x.IsDeleted == false)
                .FirstOrDefault(x => x.DeploymentId == DeploymentId);

            if (deployment == null)
            {
                return BadRequest("Deployment not found.");
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == ContactId)
                .FirstOrDefaultAsync();

            var result = await triggerRuleRunner.RunDetermineStyleConfigRuleAsync(SiteId, contact);

            MessengerStyleConfig config;
            if (result == null)
            {
                //no valid config? Check the domain field as a backup
                config = await context.MessengerStyleConfigs
                    .Where(x => x.SiteId == SiteId && x.Domain == Domain)
                    .FirstOrDefaultAsync() ?? new MessengerStyleConfig();
            }
            else
            {
                config = await context.MessengerStyleConfigs
                    .Where(x => x.SiteId == SiteId && x.Name == result.StyleConfig)
                    .FirstOrDefaultAsync() ?? new MessengerStyleConfig();
            }

            var model = new
            {
                config.BackgroundColor,
                config.ActionColor,
                config.LauncherPosition,
                config.SideSpacing,
                config.BottomSpacing,
                config.ShowAgentTyping,
                config.ShowAgentMessageStatus,
                config.LogoUrl
            };

            return Ok(model);
        }
    }
}