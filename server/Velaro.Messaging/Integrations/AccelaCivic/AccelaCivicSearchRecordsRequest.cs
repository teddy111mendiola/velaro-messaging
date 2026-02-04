using Newtonsoft.Json;
using System.Collections.Generic;

public class AccelaCivicSearchRecordsRequest
{
    [JsonProperty("module")]
    public string Module { get; set; }

    [JsonProperty("status")]
    public List<string> Status { get; set; }

    [JsonProperty("limit")]
    public int? Limit { get; set; }
}
