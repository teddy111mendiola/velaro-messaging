#nullable disable

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Services.Mandrill.Requests;
using Velaro.Messaging.Services.Mandrill.Responses;

namespace Velaro.Messaging.Services.Mandrill
{
    public class MandrillClient(string apiKey)
    {
        private static readonly HttpClient _client;

        static MandrillClient()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("https://mandrillapp.com")
            };
        }

        public Task<IEnumerable<EmailMessageResponseItem>> SendMessageTemplateAsync(SendMessageTemplateRequest request)
        {
            return SendRequest<IEnumerable<EmailMessageResponseItem>>("messages/send-template", request);
        }
        
        public Task<IEnumerable<EmailMessageResponseItem>> SendMessageAsync(SendMessageRequest request)
        {
            return SendRequest<IEnumerable<EmailMessageResponseItem>>("messages/send", request);
        }
        
        public Task<TemplateRenderResponse> SendTemplateRenderAsync(TemplateRenderRequest request)
        {
            return SendRequest<TemplateRenderResponse>("templates/render", request);
        }

        private async Task<TResponse> SendRequest<TResponse>(string endpoint, IMandrillRequest sendMessageTemplateRequest)
        {
            sendMessageTemplateRequest.Key = apiKey;
            var json = JsonConvert.SerializeObject(sendMessageTemplateRequest);

            var request = new HttpRequestMessage(HttpMethod.Post, $"/api/1.0/{endpoint}.json")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };

            var response = await _client.SendAsync(request);

            // made an educated? guess that an invalid response will flush the dns cache in the httpclient
            // and the second attempt will be a success
            if (!response.IsSuccessStatusCode)
            {
                //Logger.Info($"Retrying to send to mandrill after recieving a: {response.StatusCode}");
                await Task.Delay(5000);
                response = await _client.SendAsync(request);
            }

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TResponse>(content);
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                throw new MandrillClientException(content);
            }
        }
    }

    public class MandrillClientException : Exception
    {
        public MandrillClientException(string content) :
            base($"Mandrill api request responded with an unsuccessful status code: {content}")
        {
        }
    }
}
