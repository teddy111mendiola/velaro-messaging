using System;

namespace Velaro.Messaging.Data
{
    /// <summary>
    /// Configurable error messages for IVR error scenarios
    /// Allows workspace-level customization of caller-facing error messages
    /// </summary>
    public class IVRErrorMessageConfiguration
    {
        public int Id { get; set; }

        /// <summary>
        /// Site ID - 0 for global defaults, specific ID for workspace override
        /// </summary>
        public int SiteId { get; set; }

        /// <summary>
        /// Team ID - null for site-wide, specific ID for team override
        /// </summary>
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }

        /// <summary>
        /// Error category from IVRErrorCategory constants
        /// </summary>
        public string ErrorCategory { get; set; }

        /// <summary>
        /// Message spoken to caller
        /// </summary>
        public string CallerMessage { get; set; }

        /// <summary>
        /// Optional: Alternative phone number or contact method to provide
        /// </summary>
        public string AlternativeContact { get; set; }

        /// <summary>
        /// Whether to offer callback option (future enhancement)
        /// </summary>
        public bool OfferCallback { get; set; } = false;

        /// <summary>
        /// Whether to offer voicemail option (future enhancement)
        /// </summary>
        public bool OfferVoicemail { get; set; } = false;

        /// <summary>
        /// Maximum retry attempts before escalating to this error (for INPUT_TIMEOUT and INVALID_INPUT)
        /// </summary>
        public int? MaxRetryAttempts { get; set; }

        /// <summary>
        /// Retry message spoken to caller on first retry
        /// </summary>
        public string RetryMessage { get; set; }

        /// <summary>
        /// Whether to send alert to admins for this error category
        /// </summary>
        public bool SendAdminAlert { get; set; } = false;

        /// <summary>
        /// Whether this error should gracefully disconnect
        /// </summary>
        public bool DisconnectAfterMessage { get; set; } = true;

        // Audit fields
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string CreatedBy { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
