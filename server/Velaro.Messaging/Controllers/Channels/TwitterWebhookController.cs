using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers.Channels
{
    [ApiController]
    [Route("twitter/webhook")]
    public class TwitterWebhookController(ITwitterWebhookHandler handler) : ControllerBase
    {
        [HttpGet]
        public IActionResult HandleChallenge([FromQuery(Name = "crc_token")] string crcToken)
        {
            // Twitter Challenge-Response Checks documentation:
            // https://developer.twitter.com/en/docs/twitter-api/enterprise/account-activity-api/guides/securing-webhooks

            var encoding = new UTF8Encoding();
            var keyByte = encoding.GetBytes(AppSettings.TwitterApiSecretKey);
            var hmacsha256 = new HMACSHA256(keyByte);
            var messageBytes = encoding.GetBytes(crcToken);
            var hashmessage = hmacsha256.ComputeHash(messageBytes);
            var token = Convert.ToBase64String(hashmessage);

            return Ok(new
            {
                response_token = $"sha256={token}"
            });
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(dynamic json)
        {
            await handler.HandleAsync(json);
            return Ok();
        }
    }
}
