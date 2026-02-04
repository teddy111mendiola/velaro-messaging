using System.Net.Http;

namespace Velaro.Messaging.Integrations.Twitter
{
    public interface ITwitterClientFactory
    {
        TwitterClient CreateClient();
    }

    public class TwitterClientFactory(IHttpClientFactory httpClientFactory) : ITwitterClientFactory
    {
        public TwitterClient CreateClient()
        {
            return new(httpClientFactory);
        }
    }
}
