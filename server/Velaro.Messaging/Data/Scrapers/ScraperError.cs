using System;

namespace Velaro.Messaging.Data.Scrapers;

public class ScraperError
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public int ScraperJobId { get; set; }
    public string ErrorCategory { get; set; } = ScraperErrorCategories.Unknown;
    public string ErrorMessage { get; set; } = string.Empty;
    public string? Url { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public int? HttpStatusCode { get; set; }
    public string? ErrorDetails { get; set; }

    public virtual ScraperJob ScraperJob { get; set; } = null!;
}

public static class ScraperErrorCategories
{
    public const string Timeout = "timeout";
    public const string HttpError = "http_error";
    public const string NetworkError = "network_error";
    public const string ParseError = "parse_error";
    public const string RateLimit = "rate_limit";
    public const string Unknown = "unknown";
}
