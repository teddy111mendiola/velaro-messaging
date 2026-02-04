using System;

namespace Velaro.Messaging.Data
{
    /// <summary>
    /// Stores pronunciation corrections for IVR speech recognition and TTS.
    /// Allows customer-specific pronunciation rules without code changes.
    /// </summary>
    public class PronunciationLexicon
    {
        public int Id { get; set; }

        /// <summary>
        /// SiteId for customer-specific rules. Null for global/default rules.
        /// </summary>
        public int? SiteId { get; set; }

        /// <summary>
        /// Optional TeamId for team-specific rules within a site
        /// </summary>
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }

        /// <summary>
        /// The correct word or phrase that should be used
        /// Example: "matrix", "A P I", "Eleven Labs"
        /// </summary>
        public string CorrectedText { get; set; }

        /// <summary>
        /// Comma-separated list of misrecognitions/variations that map to CorrectedText
        /// Example: "m8trix,m 8 trix,m eight trix"
        /// Case-insensitive matching will be applied
        /// </summary>
        public string Misrecognitions { get; set; }

        /// <summary>
        /// Type of correction: "Speech" (input from user), "TTS" (output to user), or "Both"
        /// </summary>
        public LexiconType Type { get; set; } = LexiconType.Both;

        /// <summary>
        /// Whether this rule is currently active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Display order for UI management (lower numbers first)
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// Optional notes about why this correction exists
        /// Example: "Company name pronunciation for Casino M8trix"
        /// </summary>
        public string Notes { get; set; }

        // Audit fields
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
    }

    /// <summary>
    /// Specifies when the pronunciation correction should be applied
    /// </summary>
    public enum LexiconType
    {
        /// <summary>
        /// Apply when normalizing speech input from users (Speech-to-Text)
        /// </summary>
        Speech = 1,

        /// <summary>
        /// Apply when normalizing TTS output to users (Text-to-Speech)
        /// </summary>
        TTS = 2,

        /// <summary>
        /// Apply for both speech input and TTS output
        /// </summary>
        Both = 3
    }
}
