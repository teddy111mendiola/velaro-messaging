using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteProperty: NetsuitePropertyDefinition
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }
    }
}