using System;

namespace Velaro.Messaging.Data
{
    public class NetSuiteMapping
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int NetSuiteConfigId { get; set; }
        public string RecordType { get; set; }
        public string NetSuiteField { get; set; }
        public string Label { get; set; }
        public string LinkedTo { get; set; }
        public bool Create { get; set; }
        public bool UsedForSearching { get; set; }
        public bool ShowWhenSelected { get; set; }
        public bool ShowInSearch { get; set; }
        public string Control { get; set; }
        public string DefaultValue { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public string UpdatedBy { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }

    }
}