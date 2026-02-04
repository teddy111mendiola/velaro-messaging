using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Messaging.Integrations.Facebook.Models;

namespace Velaro.Messaging.Integrations.Facebook
{
    public class FakeFacebookApi : IFacebookApi
    {
        public Task<IEnumerable<FacebookPageInfo>> GetPagesAsync(string userId, string userAccessToken)
        {
            IEnumerable<FacebookPageInfo> info = new List<FacebookPageInfo>
            {
                new FacebookPageInfo
                {
                    Id = "test",
                    Name = "foo",
                    AccessToken = "foo"
                }
            };

            return Task.FromResult(info);
        }

        public Task UnsubscribeWebhooksAsync(string pageId, string pageAccessToken)
        {
            throw new System.NotImplementedException();
        }

        public Task<FacebookProfile> GetProfileAsync(string id, string accessToken)
        {
            var profile = new FacebookProfile
            {
                Id = id,
                FirstName = "mister",
                LastName = "test",
                ProfilePic = "picture"
            };

            return Task.FromResult(profile);
        }

        public Task SendMessageTextAsync(string pageAccessToken, string recipientPsid, string text)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> GetLongLivedUserAccessTokenAsync(string shortLivedAccessToken)
        {
            throw new System.NotImplementedException();
        }

        public Task SubscribeWebhooksAsync(string pageId, string pageAccessToken)
        {
            return Task.CompletedTask;
        }
    }
}
