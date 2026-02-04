using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.WebUtilities;
using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Facebook
{
    public class FacebookClient(IHttpClientFactory httpClientFactory, string graphVersion = "v6.0")
        : IFacebookClient
    {
        public async Task<string> GetAsync(string endpoint, string accessToken, IDictionary<string, string> data = null)
        {
            if (data == null)
            {
                data = new Dictionary<string, string>();
            }

            if (accessToken != null)
            {
                data["access_token"] = accessToken;
            }

            var url = QueryHelpers.AddQueryString(GetUrl(endpoint), data);
            var response = await httpClientFactory.CreateClient().GetAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new FacebookClientException(response.StatusCode, responseContent);
            }

            return responseContent;
        }

        public async Task<string> PostAsync(string endpoint, string accessToken, object data)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "access_token", accessToken }
            };

            var url = QueryHelpers.AddQueryString(GetUrl(endpoint), queryParams);
            var requestJson = JsonConvert.SerializeObject(data);
            var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
            var response = await httpClientFactory.CreateClient().PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new FacebookClientException(response.StatusCode, responseContent);
            }

            return responseContent;
        }

        public async Task<string> DeleteAsync(string endpoint, string accessToken)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "access_token", accessToken }
            };

            var url = QueryHelpers.AddQueryString(GetUrl(endpoint), queryParams);
            var response = await httpClientFactory.CreateClient().DeleteAsync(url);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new FacebookClientException(response.StatusCode, responseContent);
            }

            return responseContent;
        }

        private string GetUrl(string endpoint)
        {
            var baseUri = new Uri("https://graph.facebook.com");
            var versionedUri = new Uri(baseUri, graphVersion);
            return new Uri(versionedUri, endpoint).ToString();
        }
    }

    [Serializable]
    public class FacebookClientException : Exception
    {
        public FacebookClientException()
        {
        }

        public FacebookClientException(string message) : base(message)
        {
        }

        public FacebookClientException(HttpStatusCode statusCode, string responseContent) : base(
            FormatMessage(statusCode, responseContent))
        {
            StatusCode = statusCode;
            ResponseContent = responseContent;

            try
            {
                var obj = JsonConvert.DeserializeObject<dynamic>(ResponseContent);
                ErrorType = obj.error.type;
                ErrorMessage = obj.error.message;
                ErrorCode = obj.error.code;
                ErrorSubCode = obj.error.error_subcode;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        public FacebookClientException(string message, Exception innerException) : base(message, innerException)
        {
        }

        protected FacebookClientException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public string ResponseContent { get; set; }
        public HttpStatusCode StatusCode { get; set; }
        public string ErrorType { get; set; }
        public string ErrorMessage { get; set; }
        public int ErrorCode { get; set; }
        public int ErrorSubCode { get; set; }

        private static string FormatMessage(HttpStatusCode statusCode, string responseContent)
        {
            return $"statusCode: {statusCode}, responseContent: {responseContent}";
        }
    }
}
