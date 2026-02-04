using System;
using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Twitter.Models
{
    public class TwitterWebhookModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }

        [JsonProperty("valid")]
        public bool Valid { get; set; }

        [JsonProperty("created_timestamp")]
        public DateTimeOffset CreatedTimestamp { get; set; }
    }
}