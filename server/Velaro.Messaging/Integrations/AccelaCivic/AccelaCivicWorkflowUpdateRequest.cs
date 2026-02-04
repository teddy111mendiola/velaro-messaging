using Newtonsoft.Json;

public class AccelaCivicWorkflowUpdateRequest
{
    [JsonProperty("status")]
    public string Status { get; set; }

    [JsonProperty("comments")]
    public string Comments { get; set; }

    [JsonProperty("action")]
    public string Action { get; set; }
}
