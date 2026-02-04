using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Shared;

namespace Velaro.Messaging.Integrations.Twitter
{
    public class TwitterClient(IHttpClientFactory httpClientFactory)
    {
        private static readonly string ConsumerKey = AppSettings.TwitterApiKey;
        private static readonly string ConsumerSecret = AppSettings.TwitterApiSecretKey;

        private readonly Dictionary<string, string> _oauthParams = new();
        private static readonly Uri BaseAddress = new("https://api.twitter.com/");
        private string _oauthTokenSecret = "";

        public TwitterClient WithOAuthCallback(string url)
        {
            return WithOAuthParam("oauth_callback", url);
        }

        public TwitterClient WithOAuthToken(string token)
        {
            return WithOAuthParam("oauth_token", token);
        }

        public TwitterClient WithOAuthTokenSecret(string secret)
        {
            _oauthTokenSecret = secret;
            return this;
        }

        public TwitterClient WithOAuthVerifier(string verifier)
        {
            return WithOAuthParam("oauth_verifier", verifier);
        }

        public TwitterClient WithOAuthParam(string key, string value)
        {
            _oauthParams.Add(key, value);
            return this;
        }

        public async Task<string> GetAsync(string endpoint)
        {
            var httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = BaseAddress;
            httpClient.DefaultRequestHeaders.Add("Authorization", BuildOAuthHeaderString(endpoint, "GET"));

            var response = await httpClient.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                throw new TwitterClientException(response.StatusCode, responseContent);
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> PostAsync(string endpoint)
        {
            var httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = BaseAddress;
            httpClient.DefaultRequestHeaders.Add("Authorization", BuildOAuthHeaderString(endpoint, "POST"));

            var content = new FormUrlEncodedContent(new List<KeyValuePair<string, string>>());
            var response = await httpClient.PostAsync(endpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                throw new TwitterClientException(response.StatusCode, responseContent);
            }

            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> PostJsonAsync(string endpoint, string json)
        {
            var httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = BaseAddress;
            httpClient.DefaultRequestHeaders.Add("Authorization", BuildOAuthHeaderString(endpoint, "POST"));

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(endpoint, content);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                throw new TwitterClientException(response.StatusCode, responseContent);
            }

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> DeleteAsync(string endpoint)
        {
            var httpClient = httpClientFactory.CreateClient();
            httpClient.BaseAddress = BaseAddress;
            httpClient.DefaultRequestHeaders.Add("Authorization", BuildOAuthHeaderString(endpoint, "DELETE"));

            var response = await httpClient.DeleteAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                throw new TwitterClientException(response.StatusCode, responseContent);
            }

            return await response.Content.ReadAsStringAsync();
        }

        private string BuildOAuthHeaderString(string endpoint, string method)
        {
            _oauthParams["oauth_nonce"] = Guid.NewGuid().ToString("N");
            _oauthParams["oauth_signature_method"] = "HMAC-SHA1";
            _oauthParams["oauth_timestamp"] = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
            _oauthParams["oauth_consumer_key"] = ConsumerKey;
            _oauthParams["oauth_version"] = "1.0";

            var parameterCollectionValues = _oauthParams.Select(parameter =>
                    Uri.EscapeDataString(parameter.Key) + "=" +
                    Uri.EscapeDataString(parameter.Value))
                .OrderBy(kv => kv)
                .ToArray();

            var parameterCollection = string.Join("&", parameterCollectionValues);
            var urlWithoutQueryString = endpoint.Split("?")[0];

            var baseString = method;
            baseString += "&";
            baseString += Uri.EscapeDataString(BaseAddress + urlWithoutQueryString);
            baseString += "&";
            baseString += Uri.EscapeDataString(parameterCollection);

            var signingKey = Uri.EscapeDataString(ConsumerSecret) + "&" + Uri.EscapeDataString(_oauthTokenSecret);
            var hasher = new HMACSHA1(new ASCIIEncoding().GetBytes(signingKey));

            _oauthParams["oauth_signature"] =
                Convert.ToBase64String(hasher.ComputeHash(new ASCIIEncoding().GetBytes(baseString)));

            var headerStringValues = _oauthParams.Select(parameter =>
                    Uri.EscapeDataString(parameter.Key) + "=" + "\"" +
                    Uri.EscapeDataString(parameter.Value) + "\"")
                .ToArray();

            return "OAuth " + string.Join(", ", headerStringValues);
        }
    }
    
    [Serializable]
    public class TwitterClientException : Exception
    {
        public TwitterClientException()
        {
        }

        public TwitterClientException(string message) : base(message)
        {
        }

        public TwitterClientException(HttpStatusCode statusCode, string responseContent) : base(
            FormatMessage(statusCode, responseContent))
        {
            StatusCode = statusCode;
            ResponseContent = responseContent;

            try
            {
                var obj = JsonConvert.DeserializeObject<dynamic>(ResponseContent);
                var firstError = obj.errors?[0];
                ErrorCode = firstError?.code;
                ErrorMessage = firstError?.message;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        public TwitterClientException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected TwitterClientException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public string ResponseContent { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string ErrorMessage { get; set; }
        public int? ErrorCode { get; set; }

        private static string FormatMessage(HttpStatusCode statusCode, string responseContent)
        {
            return $"statusCode: {statusCode}, responseContent: {responseContent}";
        }
    }
}
