using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Controllers.Messenger;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Public
{
    public class SmsController(ISmsService smsService) : MessengerControllerBase
    {
        [HttpPost("Sms/{siteId}")]
        public async Task<ActionResult> HandleStartConversationAsync([FromBody] SmsForm form, int siteId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            //TODO: Tenant refactor
            // var tenant = await GetTenantByLicenseAsync(license);
            //
            // if (tenant == null)
            // {
            //     Logger.Error("Invalid license");
            //     return BadRequest("There was an error starting the conversation.");
            // }

            var startConversationResult = await smsService.StartConversation(form, siteId);

            if (!startConversationResult.success)
            {
                return BadRequest(startConversationResult.error);
            }
            
            return Content($"success");
        }
    }
}