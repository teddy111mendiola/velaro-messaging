using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Integrations.Facebook;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers.Channels
{
    [ApiController]
    public class FacebookWebhookController(IFacebookWebhookHandler handler) : ControllerBase
    {
        [HttpGet, Route("Facebook/Webhook")]
        public IActionResult Get(
            [FromQuery(Name = "hub.mode")] string mode,
            [FromQuery(Name = "hub.verify_token")] string token,
            [FromQuery(Name = "hub.challenge")] string challenge)
        {
            
            if (mode == "subscribe" && token == AppSettings.FacebookWebhookVerifyToken)
            {
                return Ok(challenge);
            }
            
            return StatusCode(403);
        }

        [HttpPost, Route("Facebook/Webhook")]
        public async Task<IActionResult> PostAsync(dynamic json)
        {
            await handler.HandleAsync(json);
            return Ok();
            //return Ok("EVENT_RECEIVED");
        }
    }
}
