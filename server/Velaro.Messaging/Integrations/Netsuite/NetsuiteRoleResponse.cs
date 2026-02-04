using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteRoleResponse
    {
        [JsonProperty("account")]
        public NetsuiteAccount NetsuiteAccount { get; set; }

        [JsonProperty("role")]
        public NetsuiteRole NetsuiteRole { get; set; }

        [JsonProperty("dataCenterURLs")]
        public NetsuiteDataCenterUrLs NetsuiteDataCenterUrLs { get; set; }
    }
}