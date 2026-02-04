using System;
using System.Collections.Generic;

namespace Velaro.Messaging.Data.Scrapers;

public class ScraperJob
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string JobId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public int Progress { get; set; }
    public int PagesScraped { get; set; }
    public int TotalUrls { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? Error { get; set; }
    public string? OutputFile { get; set; }
    public string? Config { get; set; }
    public string? CheckpointData { get; set; }
    public DateTimeOffset? CheckpointAt { get; set; }
    public bool CanResume { get; set; }

    public virtual ICollection<ScrapedPage> ScrapedPages { get; set; } = new List<ScrapedPage>();
    public virtual ICollection<ScraperError> ScraperErrors { get; set; } = new List<ScraperError>();
}
