using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteRole
    {
        [JsonProperty("internalId")]
        public long InternalId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}