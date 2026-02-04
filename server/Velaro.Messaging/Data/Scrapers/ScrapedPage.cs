using System;

namespace Velaro.Messaging.Data.Scrapers;

public class ScrapedPage
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public int ScraperJobId { get; set; }
    public string Url { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Content { get; set; }
    public string? Title { get; set; }
    public int CharCount { get; set; }
    public int WordCount { get; set; }
    public DateTimeOffset ScrapedAt { get; set; }
    public string? ContentHash { get; set; }
    public string? ContentType { get; set; }
    public string? Metadata { get; set; }
    public string? Structure { get; set; }
    public bool IsFaq { get; set; }
    public string? FaqPairs { get; set; }
    public bool IsProduct { get; set; }
    public string? ProductInfo { get; set; }
    public string? SensitivityFlags { get; set; }
    public string? ExtractedNumbers { get; set; }
    public string? LanguageCode { get; set; }
    public string? Region { get; set; }
    public string? ContentCleaned { get; set; }
    public string? CleaningStats { get; set; }

    public virtual ScraperJob ScraperJob { get; set; } = null!;
}
