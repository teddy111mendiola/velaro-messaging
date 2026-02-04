using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteErrorResponse
    {
        [JsonProperty("error")]
        public NetsuiteError NetsuiteError { get; set; }
    }
}