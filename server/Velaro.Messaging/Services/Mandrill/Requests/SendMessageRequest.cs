#nullable disable

using Newtonsoft.Json;
using Velaro.Messaging.Services.Mandrill.Models;

namespace Velaro.Messaging.Services.Mandrill.Requests
{
    public class SendMessageRequest : IMandrillRequest
    {
        public SendMessageRequest(Message message)
        {
            Message = message;
        }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("message")]
        public Message Message { get; set; }
    }
}
