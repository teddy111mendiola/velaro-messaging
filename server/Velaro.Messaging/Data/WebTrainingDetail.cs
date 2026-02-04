using System;
using System.Collections.Generic;

namespace Velaro.Messaging.Data;

public class WebTrainingDetail
{
    public string Id { get; set; }
    public int SiteId { get; set; }
    public string Name { get; set; }
    public List<string> Urls { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}