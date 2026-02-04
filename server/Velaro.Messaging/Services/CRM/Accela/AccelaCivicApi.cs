using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Accela;
using Velaro.Messaging.Integrations.AccelaCivic;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.CRM.Accela
{
    public interface IAccelaCivicApi
    {
        Task<string> GetValidAccessTokenAsync(AccelaCivicConfig config);
        Task<object> GetRecordAsync(AccelaCivicConfig config, string recordId = "");
        Task<AccelaCivicTokenResponse> RefreshAccessTokenAsync(AccelaCivicConfig config);
        Task<object> ExecuteAsync(AccelaCivicConfig config, object payload, string endpoint, HttpMethod method, string id = null);
    }

    public class AccelaCivicApi(HttpClient httpClient, MessagingContext context, IAccelaCivicSendEmailNotification emailService) : IAccelaCivicApi
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private static readonly ILoggingService Logger = new LoggingService<AccelaCivicApi>();
        private readonly string _integrationType = "AccelaCivic";

        public async Task<string> GetValidAccessTokenAsync(AccelaCivicConfig config)
        {
            var accessToken = config.AccessToken;
            var refreshToken = config.RefreshToken;
            var tokenExpireDate = config.TokenExpireAt;
            var refreshTokenExpireDate = config.RefreshTokenExpireAt;

            var tokenExpired = DateTime.UtcNow > tokenExpireDate;
            var refreshTokenExpired = DateTime.UtcNow > refreshTokenExpireDate;

            if (tokenExpired && refreshTokenExpired)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, "Tokens expired.");
                await emailService.SendEmailAsync(config.EmailAddress, config.AgencyName);
                throw new Exception("Access and Refresh tokens are both expired. Please Re-Authenticate your account.");
            }

            if (tokenExpired)
            {
                AccelaCivicTokenResponse newToken = null;
                try
                {
                    newToken = await RefreshAccessTokenAsync(config);
                }
                catch (Exception ex)
                {
                    // Log and notify on exception during refresh
                    await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, $"Token refresh failed: {ex.Message}");

                    await emailService.SendEmailAsync(config.EmailAddress, config.AgencyName);

                    throw new Exception("Failed to refresh access token.", ex);
                }

                config.AccessToken = newToken.AccessToken;
                config.RefreshToken = newToken.RefreshToken;
                config.UpdatedAt = DateTime.UtcNow;
                config.TokenExpireAt = DateTime.UtcNow.AddSeconds(newToken.ExpiresIn > 0 ? newToken.ExpiresIn : 900);
                config.RefreshTokenExpireAt = DateTime.UtcNow.AddHours(8);

                context.AccelaCivicConfigs.Update(config);
                await context.SaveChangesAsync();
            }

            return config.AccessToken;
        }

        public async Task<AccelaCivicTokenResponse> RefreshAccessTokenAsync(AccelaCivicConfig config)
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "refresh_token"),
                new KeyValuePair<string, string>("client_id", config.ClientId),
                new KeyValuePair<string, string>("client_secret", config.ClientSecret),
                new KeyValuePair<string, string>("refresh_token", config.RefreshToken),
                new KeyValuePair<string, string>("agency_name", config.AgencyName)
            });

            var response = await httpClient.PostAsync($"https://auth.accela.com/oauth2/token", content);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {

                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, json);
                throw new Exception(json);
            }

            return JsonConvert.DeserializeObject<AccelaCivicTokenResponse>(json);
        }

        public async Task<object> GetRecordAsync(AccelaCivicConfig config, string recordId = "")
        {
            var token = await GetValidAccessTokenAsync(config);

            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(token);

            var response = await httpClient.GetAsync($"https://apis.accela.com/v4/records/{token}");
            var json = await response.Content.ReadAsStringAsync();

            await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, "GetRecord", json);

            if (!response.IsSuccessStatusCode)
            {
                Logger.Warn($"GetRecord failed: {json}");
                throw new Exception($"GetRecord failed: {json}");
            }

            return JsonConvert.DeserializeObject<object>(json);
        }

        //optional parameter id for getting specific record and contact
        public async Task<object> ExecuteAsync(
            AccelaCivicConfig config,
                object payload,
                string endpoint,
                HttpMethod method,
                string id = null)
        {
            var url = $"https://apis.accela.com/v4/{endpoint}";
            if (!string.IsNullOrWhiteSpace(id))
            {
                url = $"{url.TrimEnd('/')}/{id.TrimStart('/')}";
            }

            var token = await GetValidAccessTokenAsync(config);

            var request = new HttpRequestMessage(method, url);

            if (payload != null && (method == HttpMethod.Post || method == HttpMethod.Put || method.Method == "PATCH"))
            {
                var json = JsonConvert.SerializeObject(payload);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            request.Headers.Authorization = new AuthenticationHeaderValue(token);
            request.Headers.Add("Accept", "application/json");

            var response = await httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error calling Accela API: {content}");

            return JsonConvert.DeserializeObject(content);
        }
    }
}
