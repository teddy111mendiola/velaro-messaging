#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class Values
    {
        [JsonProperty("user_id")]
        public int UserId { get; set; }
    }
}