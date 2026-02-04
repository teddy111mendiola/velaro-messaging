#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class Headers
    {
        [JsonProperty("ReplyTo")]
        public string ReplyTo { get; set; }
    }
}