using System.Threading.Tasks;
using Velaro.Shared;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteAuthService
    {
        Task<NetSuiteTokenResult> GetRequestTokenAsync();

        Task<NetSuiteTokenResult> GetAccessTokenAsync(
            string company,
            string token,
            string tokenSecret,
            string verifier);
    }

    public class NetSuiteAuthService(IOAuth1Service oauth1Service) : INetSuiteAuthService
    {
        public async Task<NetSuiteTokenResult> GetRequestTokenAsync()
        {
            var response = await oauth1Service.GetRequestTokenAsync(
                url: "https://system.netsuite.com/rest/requesttoken",
                //url: "https://tstdrv923779.restlets.api.netsuite.com/rest/requesttoken",
                callbackUrl: AppSettings.NetSuiteCallbackUrl,
                consumerKey: AppSettings.NetSuiteConsumerKey,
                consumerSecret: AppSettings.NetSuiteConsumerSecret);

            return new NetSuiteTokenResult
            {
                Token = response["oauth_token"],
                TokenSecret = response["oauth_token_secret"],
            };
        }

        public async Task<NetSuiteTokenResult> GetAccessTokenAsync(
            string company,
            string token,
            string tokenSecret,
            string verifier)
        {
            var response = await oauth1Service.GetAccessTokenAsync(
                url: $"https://{company.ToLower()}.restlets.api.netsuite.com/rest/accesstoken",
                token: token,
                tokenSecret: tokenSecret,
                verifier: verifier,
                consumerKey: AppSettings.NetSuiteConsumerKey,
                consumerSecret: AppSettings.NetSuiteConsumerSecret);

            return new NetSuiteTokenResult
            {
                Token = response["oauth_token"],
                TokenSecret = response["oauth_token_secret"],
            };
        }
    }

    public class NetSuiteTokenResult
    {
        public string Token { get; set; }
        public string TokenSecret { get; set; }
    }
}
