using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Common;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IFormstackApi
    {
        Task<FormstackApi.FormstackData> GetFormsListAsync(FormstackConfig config);
    }
    
    public class FormstackApi(HttpClient httpClient, MessagingContext context) : IFormstackApi
    {
        private readonly IntegrationLogger _integrationLogger = new(context);
        private readonly string _integrationType = "Formstack";
        private readonly string baseUrl = "https://www.formstack.com/api/v2/";
        private static readonly ILoggingService Logger = new LoggingService<FormstackApi>();

        public async Task<FormstackData> GetFormsListAsync(FormstackConfig config)
        {
            var url = baseUrl + "form.json";
            var token = EncryptionService.Decrypt(config.Token);
            var request = CreateFormstackRequest(HttpMethod.Get, url, token);
            var response = new HttpResponseMessage();
            try
            {
                response = await httpClient.SendAsync(request);
            }
            catch (Exception e)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, "An error occurred during form list retrieval for Formstack Configuration" );
            }
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<FormstackData>(responseContent);
        }

        public HttpRequestMessage CreateFormstackRequest(HttpMethod method, string url, string token)
        {
            var request = new HttpRequestMessage(method, url);
            request.Headers.Add("Accept", "application/json");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",token);
            return request;
        }
        
        public class FormstackData
        {
            [JsonProperty("forms")]
            public List<FormData> FormData { get; set; }
            
        }

        public class FormData
        {
            [JsonProperty("id")]
            public string Id { get; set; }
            [JsonProperty("name")]
            public string Name { get; set; }
            [JsonProperty("submissions")]
            public int TotalSubmissions { get; set; }
            [JsonProperty("url")]
            public string Url { get; set; }
            [JsonProperty("deleted")]
            public string Deleted { get; set; }
        }
        
    }
}