using System;

namespace Velaro.Messaging.Data
{
    public class NetSuiteConfig
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string DisplayName { get; set; }
        public string Company { get; set; }
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string RestletUrl { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public string UpdatedBy { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public virtual Team Team { get; set; }

    }

    public class NetSuiteCreateField
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Control { get; set; }
    }
}
