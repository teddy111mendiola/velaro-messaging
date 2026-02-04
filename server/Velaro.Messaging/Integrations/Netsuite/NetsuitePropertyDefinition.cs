using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuitePropertyDefinition
    {
        [JsonProperty("type")]
        public string Type { get; set; }
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("format")]
        public string Format { get; set; }
    }
}