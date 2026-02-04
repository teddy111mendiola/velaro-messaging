using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Newtonsoft.Json;
using Velaro.Messaging.Integrations.Twitter.Models;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.Twitter
{
    public interface ITwitterApi
    {
        Task<string> GetRequestTokenAsync();
        Task<TwitterAccessTokenResponse> GetAccessTokenAsync(string token, string verifier);
        Task<TwitterWebhookModel> CreateWebhookAsync(string token, string tokenSecret, string webhookUrl);
        Task<IEnumerable<TwitterWebhookModel>> GetWebhooksAsync(string token, string tokenSecret);
        Task DeleteWebhookAsync(string webhookId, string token, string tokenSecret);
        Task CreateWebhookSubscriptionAsync(string token, string tokenSecret);
        Task SendDirectMessageAsync(string token, string tokenSecret, string recipientUserId, string text);
    }

    public class TwitterApi(ITwitterClientFactory twitterClientFactory) : ITwitterApi
    {
        public async Task<string> GetRequestTokenAsync()
        {
            var responseString = await twitterClientFactory.CreateClient()
                .WithOAuthCallback(AppSettings.TwitterCallbackUrl)
                .PostAsync("oauth/request_token");

            var responseValues = HttpUtility.ParseQueryString(responseString);
            return responseValues["oauth_token"];
        }

        public async Task<TwitterAccessTokenResponse> GetAccessTokenAsync(string token, string verifier)
        {
            var responseString = await twitterClientFactory.CreateClient()
                .WithOAuthToken(token)
                .WithOAuthVerifier(verifier)
                .PostAsync("oauth/access_token");

            var responseValues = HttpUtility.ParseQueryString(responseString);

            return new TwitterAccessTokenResponse
            {
                Token = responseValues["oauth_token"],
                TokenSecret = responseValues["oauth_token_secret"],
                UserId = responseValues["user_id"],
                ScreenName = responseValues["screen_name"]
            };
        }

        public async Task<TwitterWebhookModel> CreateWebhookAsync(string token, string tokenSecret, string webhookUrl)
        {
            var endpoint = new StringBuilder()
                .Append("1.1/account_activity/all/")
                .Append(AppSettings.TwitterDevEnvironment)
                .Append("/webhooks.json?url=")
                .Append(Uri.EscapeDataString(webhookUrl))
                .ToString();

            var twitterClient = twitterClientFactory.CreateClient()
                .WithOAuthParam("url", webhookUrl)
                .WithOAuthToken(token)
                .WithOAuthTokenSecret(tokenSecret);

            var responseString = await twitterClient.PostAsync(endpoint);
            return JsonConvert.DeserializeObject<TwitterWebhookModel>(responseString);
        }

        public async Task CreateWebhookSubscriptionAsync(string token, string tokenSecret)
        {
            var endpoint = new StringBuilder()
                .Append("1.1/account_activity/all/")
                .Append(AppSettings.TwitterDevEnvironment)
                .Append("/subscriptions.json")
                .ToString();

            var twitterClient = twitterClientFactory.CreateClient()
                .WithOAuthToken(token)
                .WithOAuthTokenSecret(tokenSecret);

            var responseString = await twitterClient.PostAsync(endpoint);
        }

        public async Task SendDirectMessageAsync(string token, string tokenSecret, string recipientUserId, string text)
        {
            const string endpoint = "1.1/direct_messages/events/new.json";

            var twitterClient = twitterClientFactory.CreateClient()
                .WithOAuthToken(token)
                .WithOAuthTokenSecret(tokenSecret);

            var json = JsonConvert.SerializeObject(new
            {
                @event = new
                {
                    type = "message_create",
                    message_create = new
                    {
                        target = new {recipient_id = recipientUserId},
                        message_data = new {text}
                    }
                }
            });

            var responseString = await twitterClient.PostJsonAsync(endpoint, json);
        }

        public async Task<IEnumerable<TwitterWebhookModel>> GetWebhooksAsync(string token, string tokenSecret)
        {
            var endpoint = new StringBuilder()
                .Append("1.1/account_activity/all/")
                .Append(AppSettings.TwitterDevEnvironment)
                .Append("/webhooks.json")
                .ToString();

            var twitterClient = twitterClientFactory.CreateClient()
                .WithOAuthToken(token)
                .WithOAuthTokenSecret(tokenSecret);

            var responseString = await twitterClient.GetAsync(endpoint);
            return JsonConvert.DeserializeObject<IEnumerable<TwitterWebhookModel>>(responseString);
        }

        public async Task DeleteWebhookAsync(string webhookId, string token, string tokenSecret)
        {
            var endpoint = new StringBuilder()
                .Append("1.1/account_activity/all/")
                .Append(AppSettings.TwitterDevEnvironment)
                .Append("/webhooks/")
                .Append(webhookId)
                .Append(".json")
                .ToString();

            var twitterClient = twitterClientFactory.CreateClient()
                .WithOAuthToken(token)
                .WithOAuthTokenSecret(tokenSecret);

            var responseString = await twitterClient.DeleteAsync(endpoint);
        }
    }
}
