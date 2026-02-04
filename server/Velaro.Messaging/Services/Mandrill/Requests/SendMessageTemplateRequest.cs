#nullable disable

using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Services.Mandrill.Models;

namespace Velaro.Messaging.Services.Mandrill.Requests
{
    public class SendMessageTemplateRequest : IMandrillRequest
    {
        public SendMessageTemplateRequest(Message message, string templateName)
        {
            Message = message;
            TemplateName = templateName;
        }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("template_name")]
        public string TemplateName { get; set; }

        [JsonProperty("template_content")]
        public IEnumerable<TemplateContent> TemplateContent { get; set; }

        [JsonProperty("message")]
        public Message Message { get; set; }

        [JsonProperty("async")]
        public bool Async { get; set; }

        [JsonProperty("ip_pool")]
        public string IpPool { get; set; }

        [JsonProperty("send_at")]
        public string SendAt { get; set; }
    }
}
