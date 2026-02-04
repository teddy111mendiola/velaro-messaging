#nullable disable

using System.Collections.Generic;
using Newtonsoft.Json;

namespace Velaro.Messaging.Services.Mandrill.Models
{
    public class MergeVar
    {
        [JsonProperty("rcpt")]
        public string Rcpt { get; set; }

        [JsonProperty("vars")]
        public List<GlobalMergeVar> Vars { get; set; }
    }
}