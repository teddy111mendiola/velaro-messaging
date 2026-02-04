using System;
using Newtonsoft.Json;

namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteDataCenterUrLs
    {
        [JsonProperty("webservicesDomain")]
        public Uri WebservicesDomain { get; set; }

        [JsonProperty("restDomain")]
        public Uri RestDomain { get; set; }

        [JsonProperty("systemDomain")]
        public Uri SystemDomain { get; set; }
    }
}