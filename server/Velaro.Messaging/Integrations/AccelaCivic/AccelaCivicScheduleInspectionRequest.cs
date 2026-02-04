using Newtonsoft.Json;

public class AccelaCivicScheduleInspectionRequest
{
    [JsonProperty("recordId")]
    public string RecordId { get; set; }

    [JsonProperty("inspectionTypeId")]
    public string InspectionTypeId { get; set; }

    [JsonProperty("scheduleDate")]
    public string ScheduleDate { get; set; }

    [JsonProperty("scheduleTime")]
    public string ScheduleTime { get; set; }

    [JsonProperty("contact")]
    public AccelaContact Contact { get; set; }
}

public class AccelaContact
{
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string phone { get; set; }
}
