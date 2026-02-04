#nullable disable

using Newtonsoft.Json;
using Velaro.Messaging.Services.Mandrill.Constants;

namespace Velaro.Messaging.Services.Mandrill.Responses
{
    public class EmailMessageResponseItem
    {
        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("reject_reason")]
        public string RejectReason { get; set; }

        [JsonProperty("_id")]
        public string Id { get; set; }

        public bool IsUnsubscribed()
        {
            return Status == SendMessageStatus.Rejected && RejectReason == SendMessageRejectReason.Unsub;
        }
    }
}
