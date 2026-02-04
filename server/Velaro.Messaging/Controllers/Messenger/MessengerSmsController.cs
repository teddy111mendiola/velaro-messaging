using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerSmsController(
        MessagingContext context,
        IHubContext<ClientHub> clientHub,
        ITwilioApi twilioApi,
        ISmsService smsService)
        : MessengerControllerBase
    {
        private readonly MessagingContext _context = context;
        private readonly IHubContext<ClientHub> _clientHub = clientHub;
        private readonly ITwilioApi _twilioApi = twilioApi;
        private static readonly ILoggingService Logger = new LoggingService<MessengerSmsController>();
        private readonly IRoutingService _routingService;

        [HttpPost("Messenger/Sms/")]
        public async Task<ActionResult> HandleFormPostAsync([FromBody]SmsForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var siteId =  SiteId;
            
            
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

    public class SmsForm
    {
        [Required] public string Name { get; set; }
        [Required] public string Phone { get; set; }
        [Required] public string Message { get; set; }
        [Required] public string DeploymentId { get; set; }
    }
}
