using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteTokenResponse
    {
        [JsonProperty("roleId")]
        public int RoleId { get; set; }

        [JsonProperty("appName")]
        public string AppName { get; set; }

        [JsonProperty("tokenSecret")]
        public string TokenSecret { get; set; }

        [JsonProperty("tokenId")]
        public string TokenId { get; set; }

        [JsonProperty("accountId")]
        public string AccountId { get; set; }
    }
}