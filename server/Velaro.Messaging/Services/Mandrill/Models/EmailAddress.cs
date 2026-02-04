#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class EmailAddress
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }
    }
}
