using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Messaging.Services;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Channels
{
    [ApiController]
    [Route("Twitter/OAuth")]
    public class TwitterAuthController(
        MessagingContext context,
        ITwitterApi twitterApi,
        ITwitterRequestTokenService twitterRequestTokenService,
        INgrokService ngrokService)
        : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<TwitterAuthController>();

        private static bool IsDevEnvironment => AppSettings.AspNetCoreEnvironment == "Development";

        [HttpGet("RequestToken")]
        public async Task<IActionResult> RequestTokenAsync()
        {
            var token = await twitterApi.GetRequestTokenAsync();
            await twitterRequestTokenService.PersistTokenAsync(UserId, token);
            return Ok(new { token });
        }

        [HttpPost("AccessToken")]
        public async Task<IActionResult> AccessTokenAsync(
            [FromQuery(Name = "oauth_token")] string token,
            [FromQuery(Name = "oauth_verifier")] string verifier)
        {
            // https://developer.twitter.com/en/docs/authentication/guides/log-in-with-twitter#tab2
            // Upon a successful authentication, your callback_url would receive a request containing the oauth_token
            // and oauth_verifier parameters. Your application should verify that the token matches the request token
            // received in step 1.

            var verified = await twitterRequestTokenService.VerifyTokenAsync(UserId, token);

            if (!verified)
            {
                return Unauthorized("Request token mismatch");
            }

            var response = await twitterApi.GetAccessTokenAsync(token, verifier);
            var webhooks = await twitterApi.GetWebhooksAsync(response.Token, response.TokenSecret);

            // We might not want to do this delete... i'm not too sure how this might behave if someone attempts
            // to sign in with the same twitter account from multiple tenants. Should that be allowed?

            foreach (var existingWebhook in webhooks)
            {
                await twitterApi.DeleteWebhookAsync(existingWebhook.Id, response.Token, response.TokenSecret);
            }

            // create the webhook

            var webhookUrl = await GetWebhookUrlAsync();
            var webhook = await twitterApi.CreateWebhookAsync(response.Token, response.TokenSecret, webhookUrl);

            // add a webhook subscription

            await twitterApi.CreateWebhookSubscriptionAsync(response.Token, response.TokenSecret);

            if (AppSettings.AspNetCoreEnvironment == "Development")
            {
                Logger.Info("Twitter token: " + response.Token);
                Logger.Info("Twitter token secret: " + response.TokenSecret);
            }

            var existingIntegration = await context.TwitterIntegrations
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.UserId == response.UserId);

            if (existingIntegration != null)
            {
                existingIntegration.Deleted = false;
                existingIntegration.DeletedBy = "";
                existingIntegration.WebhookId = webhook.Id;
                existingIntegration.WebhookUrl = webhook.Url;
                existingIntegration.WebhookCreatedTimestamp = webhook.CreatedTimestamp;
            }
            else
            {
                await context.TwitterIntegrations.AddAsync(new TwitterIntegration
                {
                    SiteId = SiteId,
                    Token = response.Token,
                    TokenSecret = response.TokenSecret,
                    ScreenName = response.ScreenName,
                    UserId = response.UserId,
                    WebhookId = webhook.Id,
                    WebhookUrl = webhook.Url,
                    WebhookCreatedTimestamp = webhook.CreatedTimestamp
                });
            }

            await context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<string> GetWebhookUrlAsync()
        {
            var protocol = Request.Scheme;
            var host = Request.Host.Value;

            if (IsDevEnvironment)
            {
                var ngrokUri = await ngrokService.GetPublicUriAsync();
                protocol = ngrokUri.Scheme;
                host = ngrokUri.Host;
            }

            return Url.Action(
                action: "Post",
                controller: "TwitterWebhook",
                values: null,
                protocol: protocol,
                host: host
            );

            throw new System.NotImplementedException();
        }
    }
}