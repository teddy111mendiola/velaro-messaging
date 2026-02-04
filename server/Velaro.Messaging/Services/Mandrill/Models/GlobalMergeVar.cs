#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class GlobalMergeVar
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("content")]
        public dynamic Content { get; set; }
    }
}
