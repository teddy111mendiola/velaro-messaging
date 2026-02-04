using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteAccount
    {
        [JsonProperty("internalId")]
        public string InternalId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}