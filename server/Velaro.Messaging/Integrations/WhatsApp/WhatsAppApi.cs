using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.WhatsApp
{
    public interface IWhatsAppApi
    {
        Task<object> SendTextMessage(int siteId, int teamId, string recipientPhone, string message);
        Task<object> SendMMSMessage(int siteId, int teamId, string recipientPhone, string contentUrl);
        Task<object> SendFormMessage(int siteId, int teamId, string recipientPhone, WhatsAppFormContent formContent);
        Task<object> CreateWhatsAppConnection(string accessToken, int siteId, int teamId, string pageName);
        public enum MessageTypes
        {
            Text,
            Mms,
            Form
        }
    }

    public class WhatsAppApi(MessagingContext context, HttpClient httpClient) : IWhatsAppApi
    {
        private static readonly ILoggingService Logger = new LoggingService<WhatsAppApi>();
        private readonly IntegrationLogger _integrationLogger = new(context);
        private readonly string _integrationType = "WhatsApp";

        public async Task<object> SendTextMessage(int siteId, int teamId, string recipientPhone, string message)
        {
            return await SendMessage(siteId, teamId, recipientPhone, message, IWhatsAppApi.MessageTypes.Text);
        }
        
        public async Task<object> SendMMSMessage(int siteId, int teamId, string recipientPhone, string contentUrl)
        {
            return await SendMessage(siteId, teamId, recipientPhone, contentUrl, IWhatsAppApi.MessageTypes.Mms);
        }
        public async Task<object> SendFormMessage(int siteId, int teamId, string recipientPhone, WhatsAppFormContent formContent)
        {
            return await SendMessage(siteId, teamId, recipientPhone, String.Empty, IWhatsAppApi.MessageTypes.Form, formContent);
        }

        private async Task<object> SendMessage(int siteId, int teamId, string recipientPhone, string message,
            IWhatsAppApi.MessageTypes messageType, WhatsAppFormContent formContent = null)
        {

            //Todo - Possible future enhancement for agent initiated
            //The first message we send to a customer NEEDS to be a template message
            //We CANNOT send a text message until the customer has already responded once
            //We CAN get around this if the customer messages us first
            //For now, this is only coded to handle customer sending the first message

            var integration = await context.WhatsAppIntegrations
                .Where(x => x.SiteId == siteId && x.TeamId == teamId && !x.Deleted)
                .FirstOrDefaultAsync();

            if (integration == null)
            {
                throw new Exception($"no WhatsApp integration found for {siteId}");
            }
            
            var url = $"https://graph.facebook.com/v20.0/{integration.PhoneId}/messages";

            var json = await GenerateJson(recipientPhone, message, messageType, siteId, formContent);

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };


            // var headerValue = integration.AccessToken;
            var headerValue = integration.AuthToken;

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", headerValue);
            request.Headers.Add("accept", "application/json");
            Logger.Info($"Attempting to send WhatsApp message {request}");

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                Logger.Error($"Error sending WhatsApp message {respContent}");
                throw new Exception(respContent);
            }

            return JsonConvert.DeserializeObject(respContent);
        }

        public async Task<string> GenerateJson(string recipientPhone, string message, IWhatsAppApi.MessageTypes messageType,
            int siteId, WhatsAppFormContent formContent = null)
        {
            var json = "";

            switch (messageType)
            {
                case IWhatsAppApi.MessageTypes.Text:
                    json = JsonConvert.SerializeObject(new
                    {
                        messaging_product = "whatsapp",
                        to = recipientPhone,
                        type = "text",
                        text = new { body = message }
                    });
                    break;
                case IWhatsAppApi.MessageTypes.Mms:
                    json = JsonConvert.SerializeObject(new
                    {
                        messaging_product = "whatsapp",
                        to = recipientPhone,
                        type = "document",
                        document = new { link = message, filename = GetDocumentNameFromUrl(message)}
                    });
                    break;
                case IWhatsAppApi.MessageTypes.Form:
                    json = await CreateForm(recipientPhone, formContent, siteId);
                    break;
            }

            return json;
        }
        
        private async Task<string> CreateForm(string recipientPhone, WhatsAppFormContent content, int siteId)
        {
            if (content.Rows.Count > 3) // If greater than 3 rows, we need to use list
            {
                for (int i = 0; i < content.Rows.Count; i++)
                {
                    var row = content.Rows[i];

                    if (row.title.Length <= 24) continue;
                    // trim row.title to 24 characters based on whatsapp restrictions
                    await _integrationLogger.LogExecutionMessageAsync(siteId, _integrationType, $"The title {row.title} for list item button is greater than 24 characters, shortening to 24.");
                    row.title = row.title.Substring(0, 24);
                    content.Rows[i] = row;
                }
                return JsonConvert.SerializeObject(new
                {
                    messaging_product = "whatsapp",
                    to = recipientPhone,
                    type = "interactive",
                    interactive = new
                    {
                        type = "list",
                        header = new
                        {
                            type = "text",
                            text = ""
                        },
                        body = new
                        {
                            text = content.FormBody
                        },
                        footer = new
                        {
                            text = ""
                        },
                        action = new
                        {
                            button = content.ButtonLabel,
                            sections = new List<Object>
                            {
                                new
                                {
                                    title = "",
                                    rows = content.Rows
                                },
                            },
                        }
                    }
                });
            }
            // Otherwise, we can use buttons
            var buttons = new List<Object>();
            for (int i = 0; i < content.Rows.Count; i++)
            {
                var row = content.Rows[i];

                if (row.title.Length > 20)
                {
                    // trim row.title to 20 characters based on whatsapp restrictions
                    await _integrationLogger.LogExecutionMessageAsync(siteId, _integrationType,
                        $"The title {row.title} for inline button is greater than 20 characters, shortening to 20.");
                    row.title = row.title.Substring(0, 20);
                }

                buttons.Add(
                    new
                    {
                        type = "reply",
                        reply = new
                        {
                            id = row.id,
                            title = row.title
                        }
                    }
                );
            }
            return JsonConvert.SerializeObject(new
            {
                messaging_product = "whatsapp",
                to = recipientPhone,
                type = "interactive",
                interactive = new
                {
                    type = "button",
                    header = new
                    {
                        type = "text",
                        text = ""
                    },
                    body = new
                    {
                        text = content.FormBody
                    },
                    footer = new
                    {
                        text = ""
                    },
                    action = new
                    {
                        buttons = buttons
                    }
                }
            });
        }
        
        private static string GetDocumentNameFromUrl(string documentUrl)
        {
            var uri = new Uri(documentUrl);
            var documentName = uri.Segments.Last();
            return documentName;
        }

        public async Task<object> CreateWhatsAppConnection(string accessToken, int siteId, int teamId, string pageName)
        {
            var authToken = await GetAuthTokenAsync(accessToken);
            var businessId = await GetBusinessIdAsync(authToken);
            var phoneId = await GetPhoneNumberIdAsync(businessId, authToken);
            //var registeredPhone = await RegisterPhoneNumberAsync(phoneId, authToken);
            var webhook = await SubscribeToWebhooksAsync(businessId, authToken);
            
            var config = new WhatsAppIntegration
            {
                SiteId = siteId, 
                BusinessId = businessId,
                PhoneId = phoneId,
                AccessToken = accessToken,
                AuthToken = authToken,
                TeamId = teamId,
                PageName = pageName
            };
            await context.WhatsAppIntegrations.AddAsync(config);
            await context.SaveChangesAsync();
            return config;
        }
        
        private async Task<string> GetBusinessIdAsync(string accessToken)
        {
            var url = $"https://graph.facebook.com/v20.0/debug_token?input_token={accessToken}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",accessToken);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }
            
            var jsonData = JsonConvert.DeserializeObject<FacebookTokenValidationResponse>(respContent);
            var whatsAppBusiness = jsonData.Data.GranularScopes.FirstOrDefault();
            if(whatsAppBusiness == null)
            {
                throw new WhatsAppNoNumberFoundException("No WhatsApp Business found for this token");
            }
            return whatsAppBusiness.TargetIds.FirstOrDefault();
        }
        
        private async Task<string> GetAuthTokenAsync(string accessCode)
        {
            var url = $"https://graph.facebook.com/v20.0/oauth/access_token?client_id=559088305015876" +
                      $"&client_secret=09d5fe665f026972e2d842e705d64709" +
                      $"&code={accessCode}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }
            
            var tokenResponse = JsonConvert.DeserializeObject<FacebookTokenResponse>(respContent);
            return tokenResponse?.AccessToken;
        }
        
        private async Task<string> GetPhoneNumberIdAsync(string businessId, string accessToken)
        {
            var url = $"https://graph.facebook.com/v20.0/{businessId}/phone_numbers?access_token={accessToken}";
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }
            
            var numbersResponse = JsonConvert.DeserializeObject<WhatsAppBusinessNumbersResponse>(respContent);
            var numbersData = numbersResponse.Data.FirstOrDefault();
            if(numbersData == null)
            {
                throw new WhatsAppNoNumberFoundException("No WhatsApp Business number found for this business");
            }
            return numbersData.Id;
        }
        
        private async Task<string> RegisterPhoneNumberAsync(string phoneNumberId, string accessToken)
        {
            var url = $"https://graph.facebook.com/v20.0/{phoneNumberId}/register";
            
            var json = JsonConvert.SerializeObject(new
            {
                messaging_product = "whatsapp",
                pin = 123456,
            });

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",accessToken);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }
            
            var numbersResponse = JsonConvert.DeserializeObject(respContent);
            return numbersResponse.ToString();
        }
        
        private async Task<string> SubscribeToWebhooksAsync(string businessId, string accessToken)
        {
            var url = $"https://graph.facebook.com/v20.0/{businessId}/subscribed_apps";
            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",accessToken);
            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }
            
            var tokenResponse = JsonConvert.DeserializeObject<FacebookTokenResponse>(respContent);
            return tokenResponse?.AccessToken;
        }

    }

    public class PurchasedPhoneNumber
    {
        public string PhoneNumber { get; set; }
        public string Sid { get; set; }
    }

    public class WhatsAppNoNumberFoundException : Exception
    {
        public WhatsAppNoNumberFoundException()
        {

        }

        public WhatsAppNoNumberFoundException(string message)
            : base(message)
        {

        }
    }

    public class WhatsAppFormContent
    {
        public string FormHeader { get; set; }
        public string FormBody { get; set; }
        public string ButtonLabel { get; set; }
        public List<WhatAppFormSection> Rows { get; set; }
    }

    public class WhatAppFormSection
    {
        public string id { get; set; }
        public string title { get; set; }
        //public string description { get; set; }
    }
    
    public class FacebookTokenResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }
    }
    public class FacebookGranularScope
    {
        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("target_ids")]
        public List<string> TargetIds { get; set; }
    }

    public class FacebookTokenData
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("application")]
        public string Application { get; set; }

        [JsonProperty("data_access_expires_at")]
        public long DataAccessExpiresAt { get; set; }

        [JsonProperty("expires_at")]
        public long ExpiresAt { get; set; }

        [JsonProperty("is_valid")]
        public bool IsValid { get; set; }

        [JsonProperty("issued_at")]
        public long IssuedAt { get; set; }

        [JsonProperty("scopes")]
        public List<string> Scopes { get; set; }

        [JsonProperty("granular_scopes")]
        public List<FacebookGranularScope> GranularScopes { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }
    }

    public class FacebookTokenValidationResponse
    {
        [JsonProperty("data")]
        public FacebookTokenData Data { get; set; }
    }
    
    public class WhatsAppBusinessNumbersData
    {
        [JsonProperty("verified_name")]
        public string VerifiedName { get; set; }

        [JsonProperty("display_phone_number")]
        public string DisplayPhoneNumber { get; set; }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("quality_rating")]
        public string QualityRating { get; set; }
    }

    public class WhatsAppBusinessNumbersResponse
    {
        [JsonProperty("data")]
        public List<WhatsAppBusinessNumbersData> Data { get; set; }
    }

}
