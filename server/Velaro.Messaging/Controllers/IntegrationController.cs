using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class IntegrationController(ReadOnlyMessagingContext readOnlyContext) : ClientControllerBase
    {
        private readonly ReadOnlyMessagingContext _readOnlyContext = readOnlyContext;
        private readonly ICrmService _crmService = new CrmService(readOnlyContext);

        [HttpGet("Crms")]
        public async Task<IActionResult> GetAllCrmConfigDetails()
        {
            return Ok(await _crmService.GetCrmsForTenant(SiteId));
        }
        
        [HttpGet("Logs/{integrationType}")]
        public async Task<IActionResult> GetIntegrationLogs(string integrationType)
        {
            return Ok(_crmService.GetIntegrationLogsForTenant(SiteId, integrationType));
        }
    }
}