#nullable disable

using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Responses
{
    public class TemplateRenderResponse
    {
        [JsonProperty("html")]
        public string Html { get; set; }
    }
}
