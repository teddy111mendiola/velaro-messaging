using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Velaro.Messaging.Services
{
    public interface IOAuth1Service
    {
        /// <summary>
        /// Returns a temporary unauthorized request token
        /// </summary>
        Task<Dictionary<string, string>> GetRequestTokenAsync(
            string url,
            string callbackUrl,
            string consumerKey,
            string consumerSecret);

        /// <summary>
        /// Returns a permanent api access token
        /// </summary>
        Task<Dictionary<string, string>> GetAccessTokenAsync(
            string url,
            string token,
            string tokenSecret,
            string verifier,
            string consumerKey,
            string consumerSecret);
    }

    public class OAuth1Service(HttpClient httpClient) : IOAuth1Service
    {
        public async Task<Dictionary<string, string>> GetRequestTokenAsync(
            string url,
            string callbackUrl,
            string consumerKey,
            string consumerSecret)
        {
            var message = new HttpRequestMessage(HttpMethod.Post, url);
            var timestamp = GetTimeStamp();
            var nonce = GetNonce();

            var oauthParams = new List<(string, string)>
            {
                ("oauth_callback", callbackUrl),
                ("oauth_consumer_key", consumerKey),
                ("oauth_nonce", nonce),
                ("oauth_signature_method", "HMAC-SHA256"),
                ("oauth_timestamp", timestamp),
            };

            var signatureBaseString = GetSignatureBaseString("POST", url, oauthParams);
            var signature = GetSignature(signatureBaseString, consumerSecret);
            var headerValue = GetOAuthHeaderValue(oauthParams, signature);

            message.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);

            var resp = await httpClient.SendAsync(message);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(resp.StatusCode + "\n" + respContent);
            }

            return ParseRequestTokenResponse(respContent);
        }

        public async Task<Dictionary<string, string>> GetAccessTokenAsync(
            string url,
            string token,
            string tokenSecret,
            string verifier,
            string consumerKey,
            string consumerSecret)
        {
            var message = new HttpRequestMessage(HttpMethod.Post, url);
            var timestamp = GetTimeStamp();
            var nonce = GetNonce();

            var oauthParams = new List<(string, string)>
            {
                ("oauth_consumer_key", consumerKey),
                ("oauth_token", token),
                ("oauth_signature_method", "HMAC-SHA256"),
                ("oauth_timestamp", timestamp),
                ("oauth_nonce", nonce),
                ("oauth_verifier", verifier),
            };

            var signatureBaseString = GetSignatureBaseString("POST", url, oauthParams);
            var signature = GetSignature(signatureBaseString, consumerSecret, tokenSecret);
            var headerValue = GetOAuthHeaderValue(oauthParams, signature);

            message.Headers.Authorization = new AuthenticationHeaderValue("OAuth", headerValue);

            var resp = await httpClient.SendAsync(message);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(resp.StatusCode + "\n" + respContent);
            }

            return ParseRequestTokenResponse(respContent);
        }

        private static Dictionary<string, string> ParseRequestTokenResponse(string respContent)
        {
            return respContent
                .Split('&', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                .Select(item =>
                {
                    var parts = item.Split('=');
                    return (parts[0], parts[1]);
                })
                .ToDictionary(x => x.Item1, x => x.Item2);
        }

        public static string GetSignatureBaseString(string httpMethod, string url, IEnumerable<(string, string)> oauthParams)
        {
            var signatureValues = oauthParams
                .OrderBy(x => x.Item1)
                .ThenBy(x => x.Item2)
                .Select(x => NormalizeSignatureValue(x.Item1, x.Item2));

            var urlWithoutQueryString = url.Split("?")[0];

            var items = new[]
            {
                httpMethod,
                UrlEncode(urlWithoutQueryString),
                UrlEncode(string.Join('&', signatureValues))
            };

            return string.Join('&', items);
        }

        public static string GetOAuthHeaderValue(IEnumerable<(string, string)> oauthParams, string signature)
        {
            var items = oauthParams
                .Select(x => NormalizeHeaderValue(x.Item1, x.Item2))
                .ToList();

            items.Add(NormalizeHeaderValue("oauth_signature", signature));

            return string.Join(",", items);
        }

        public static string GetNonce()
        {
            var rand = new Random();
            var nonce = rand.Next(1000000000);
            return nonce.ToString();
        }

        public static string GetTimeStamp()
        {
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }

        private static string NormalizeHeaderValue(string key, string value)
        {
            return $"{key}=\"{UrlEncode(value)}\"";
        }

        private static string NormalizeSignatureValue(string key, string value)
        {
            return $"{key}={value}";
        }

        public static string GetSignature(string message, string consumerSecret, string tokenSecret = "")
        {
            var hash = new HMACSHA256(Encoding.ASCII.GetBytes($"{UrlEncode(consumerSecret)}&{UrlEncode(tokenSecret)}"));
            var bytes = hash.ComputeHash(Encoding.ASCII.GetBytes(message));
            return Convert.ToBase64String(bytes);
        }

        /// <summary>
        /// HttpUtility.UrlEncode outputs encodings in lowercase. The OAuth1.0 spec requires them in uppercase.
        /// </summary>
        private static string UrlEncode(string value)
        {
            const string unreservedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~";

            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            var result = new StringBuilder();

            foreach (var symbol in value)
            {
                if (unreservedChars.IndexOf(symbol) != -1)
                {
                    result.Append(symbol);
                }
                else
                {
                    result.Append('%' + $"{(int) symbol:X2}");
                }
            }

            return result.ToString();
        }
    }
}
