using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Integrations.Facebook.Models;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.Facebook
{
    public class FacebookApi(IFacebookClient facebookClient) : IFacebookApi
    {
        public async Task SubscribeWebhooksAsync(string pageId, string pageAccessToken)
        {
            await facebookClient.PostAsync(
                $"{pageId}/subscribed_apps",
                pageAccessToken,
                new { subscribed_fields = "messages" });
        }

        public async Task UnsubscribeWebhooksAsync(string pageId, string pageAccessToken)
        {
            await facebookClient.DeleteAsync(
                $"{pageId}/subscribed_apps",
                pageAccessToken);
        }

        public async Task<IEnumerable<FacebookPageInfo>> GetPagesAsync(string userId, string userAccessToken)
        {
            var json = await facebookClient.GetAsync($"{userId}/accounts", userAccessToken);
            var jobject = JsonConvert.DeserializeObject<JObject>(json);
            var pages = new List<FacebookPageInfo>();

            foreach (var item in jobject["data"])
            {
                pages.Add(new FacebookPageInfo
                {
                    Id = item["id"].ToString(),
                    Name = item["name"].ToString(),
                    AccessToken = item["access_token"].ToString()
                });
            }

            return pages;
        }

        public async Task<FacebookProfile> GetProfileAsync(string id, string accessToken)
        {
            var json = await facebookClient.GetAsync($"{id}", accessToken);
            return JsonConvert.DeserializeObject<FacebookProfile>(json);
        }

        public async Task SendMessageTextAsync(string pageAccessToken, string recipientPsid, string text)
        {
            var json = await facebookClient.PostAsync($"me/messages", pageAccessToken, new
            {
                messaging_type = "RESPONSE",
                recipient = new
                {
                    id = recipientPsid
                },
                message = new
                {
                    text
                }
            });
        }

        public async Task<string> GetLongLivedUserAccessTokenAsync(string shortLivedAccessToken)
        {
            var json = await facebookClient.GetAsync("oauth/access_token", null,
                new Dictionary<string, string>
                {
                    {"grant_type", "fb_exchange_token"},
                    {"client_id", AppSettings.FacebookAppId},
                    {"client_secret", AppSettings.FacebookAppSecret},
                    {"fb_exchange_token", shortLivedAccessToken}
                });

            var obj = JsonConvert.DeserializeObject<dynamic>(json);
            return obj.access_token;
        }
    }
}
