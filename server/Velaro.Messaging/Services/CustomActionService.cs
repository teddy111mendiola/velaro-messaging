using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services
{
    public interface ICustomActionService
    {
        Task<CustomActionOutput> ExecuteAsync(CustomActionInput input);
    }

    public class CustomActionService : ICustomActionService
    {
        private static HttpClient _client;

        public CustomActionService(HttpClient client)
        {
            _client = client;
        }

        public async Task<CustomActionOutput> ExecuteAsync(CustomActionInput input)
        {
            try
            {
                var request = new HttpRequestMessage(new HttpMethod(input.Method), input.Url);

                if (input.Data != null)
                {
                    request.Content = new StringContent(input.Data, Encoding.UTF8, "application/json");
                }
                
                if (input.Headers != null)
                {
                    foreach (var header in input.Headers)
                    {
                        request.Headers.Add(header.Key, header.Value);
                    }
                }

                var response = await _client.SendAsync(request);

                var output = new CustomActionOutput
                {
                    Result = response.Content
                };
                return output;
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing custom action", ex);
            }
        }
    }

    public class CustomActionInput
    {
        public string Url { get; set; }
        public string Method { get; set; }

        public List<HttpHeader> Headers { get; set; }
        public string Data { get; set; }
    }

    public class CustomActionOutput
    {
        public HttpContent Result { get; set; }
    }
}