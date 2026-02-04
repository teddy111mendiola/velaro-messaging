using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerLanguageConfigController(
        MessagingContext context,
        HttpRequestData httpRequestData,
        TriggerRuleRunner triggerRuleRunner)
        : MessengerControllerBase
    {
        private readonly HttpRequestData _httpRequestData = httpRequestData;
        private static readonly ILoggingService Logger = new LoggingService<MessengerLanguageConfigController>();

        [HttpGet("Messenger/LanguageConfig")]
        public async Task<IActionResult> GetAsync()
        {
            var deployment = context.Deployments
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .FirstOrDefault(x => x.DeploymentId == DeploymentId);

            if (deployment == null)
            {
                return BadRequest("Deployment not found.");
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == ContactId)
                .FirstOrDefaultAsync();

            var result = await triggerRuleRunner.RunDetermineLanguageConfigRuleAsync(SiteId, contact);

            MessengerLanguageConfig config;

            if (result == null)
            {
                config = await context.MessengerLanguageConfigs
                    .Where(x => x.SiteId == SiteId && x.Domain == Domain)
                    .FirstOrDefaultAsync() ?? new MessengerLanguageConfig();
            }
            else
            {
                config = await context.MessengerLanguageConfigs
                    .Where(x => x.SiteId == SiteId && x.Name == result.LanguageConfig)
                    .FirstOrDefaultAsync() ?? new MessengerLanguageConfig();
            }

            var model = MessengerLanguageConfigModel.FromEntity(config);
            return Ok(model);
        }
    }
}