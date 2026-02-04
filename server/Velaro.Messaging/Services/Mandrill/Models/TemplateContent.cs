#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class TemplateContent
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }
}