using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Accela
{
    public class AccelaCivicTokenRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("grant_type")]
        public string GrantType { get; set; } = "client_credentials";

        [JsonProperty("agency_name")]
        public string AgencyName { get; set; }

        [JsonProperty("environment")]
        public string Environment { get; set; } = "PROD";
    }
}
