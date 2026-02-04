using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Velaro.Messaging.Services
{
    public interface INgrokService
    {
        Task<Uri> GetPublicUriAsync();
    }

    public class NgrokService(IHttpClientFactory httpClientFactory) : INgrokService
    {
        public async Task<Uri> GetPublicUriAsync()
        {
            const string requestUri = "http://localhost:4040/api/tunnels/command_line";
            var httpClient = httpClientFactory.CreateClient();
            var resp = await httpClient.GetAsync(requestUri);

            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception("The ngrok api could not be reached.");
            }

            var json = await resp.Content.ReadAsStringAsync();
            var obj = JsonConvert.DeserializeObject<dynamic>(json);
            return new Uri((string)obj.public_url);
        }
    }
}
