using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class AutomationController(IAutomationService automationService) : ClientControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> List()
        {
            return Ok(await automationService.FetchAutomationsAsync(SiteId));
        }
    }
}