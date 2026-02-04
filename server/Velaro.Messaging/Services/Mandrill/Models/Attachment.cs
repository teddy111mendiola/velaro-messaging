#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class Attachment
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }
}