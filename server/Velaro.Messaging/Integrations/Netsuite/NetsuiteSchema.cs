using System.Collections.Generic;
using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteSchema
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("properties")]
        public Dictionary<string, NetsuitePropertyDefinition> Properties { get; set; }

        [JsonProperty("x-ns-filterable")]
        public string[] XNsFilterable { get; set; }
    }
}