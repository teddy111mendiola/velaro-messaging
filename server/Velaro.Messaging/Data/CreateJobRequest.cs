using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.Data;

public class CreateJobRequest
    {
        public string Name { get; set; }
        public List<string> Urls { get; set; }
        public int CrawlDepth { get; set; } = 1;
        public int MaxPages { get; set; } = 25;
        public bool IncludeExternal { get; set; } = false;
        public string ExcludedCssSelectors { get; set; } = "";
        public bool AiCrawl { get; set; } = false;
        public string AiCrawlPrompt { get; set; } = "";
        public float CrawlResultDelay { get; set; } = 1.0f;
        public string CrawlUrlExclusion { get; set; } = "";
        public string CrawlUrlFilter { get; set; } = "";
        public string Language { get; set; }
        public bool ExcludeNavigationUrls { get; set; } = false;
    }