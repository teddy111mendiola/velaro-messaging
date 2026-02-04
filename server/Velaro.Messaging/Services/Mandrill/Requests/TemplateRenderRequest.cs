#nullable disable

using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Services.Mandrill.Models;

namespace Velaro.Messaging.Services.Mandrill.Requests
{
    public class TemplateRenderRequest : IMandrillRequest
    {
        public TemplateRenderRequest(string templateName)
        {
            TemplateName = templateName;
        }

        [JsonProperty("key")]
        public string Key { get; set; }

        [JsonProperty("template_name")]
        public string TemplateName { get; set; }

        [JsonProperty("template_content")]
        public TemplateContent TemplateContent { get; set; }

        [JsonProperty("merge_vars")]
        public IEnumerable<GlobalMergeVar> MergeVars { get; set; }
    }
}
