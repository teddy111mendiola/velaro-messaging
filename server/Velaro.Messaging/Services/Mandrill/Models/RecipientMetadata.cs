#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class RecipientMetadata
    {
        [JsonProperty("rcpt")]
        public string Rcpt { get; set; }

        [JsonProperty("values")]
        public Values Values { get; set; }
    }
}