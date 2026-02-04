using System;

namespace Velaro.Messaging.ViewModels
{
    public class PronunciationLexiconViewModel
    {
        public int Id { get; set; }
        public int? SiteId { get; set; }
        public int? TeamId { get; set; }
        public string CorrectedText { get; set; }
        public string Misrecognitions { get; set; }
        public string Type { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public string Notes { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }
}
