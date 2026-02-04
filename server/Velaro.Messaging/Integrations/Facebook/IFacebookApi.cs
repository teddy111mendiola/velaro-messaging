using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Messaging.Integrations.Facebook.Models;

namespace Velaro.Messaging.Integrations.Facebook
{
    public interface IFacebookApi
    {
        Task<IEnumerable<FacebookPageInfo>> GetPagesAsync(string userId, string userAccessToken);
        Task SubscribeWebhooksAsync(string pageId, string pageAccessToken);
        Task UnsubscribeWebhooksAsync(string pageId, string pageAccessToken);
        Task<FacebookProfile> GetProfileAsync(string id, string accessToken);
        Task SendMessageTextAsync(string pageAccessToken, string recipientPsid, string text);
        Task<string> GetLongLivedUserAccessTokenAsync(string shortLivedAccessToken);
    }
}
