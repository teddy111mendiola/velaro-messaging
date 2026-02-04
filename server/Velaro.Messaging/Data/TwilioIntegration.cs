using Velaro.Messaging.Data.Workflows;

namespace Velaro.Messaging.Data
{
    public class TwilioIntegration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int TeamId { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumberSid { get; set; }
        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
        public bool IsIvr { get; set; }
        public virtual Team Team { get; set; }

        /// <summary>
        /// Optional reference to IVR voice configuration for this integration
        /// </summary>
        public int? IVRVoiceConfigurationId { get; set; }
        public virtual IVRVoiceConfiguration IVRVoiceConfiguration { get; set; }

        /// <summary>
        /// Optional specific workflow to use for this IVR integration.
        /// When set, this workflow is used exclusively (no dynamic lookup).
        /// </summary>
        public int? WorkflowId { get; set; }
        public virtual Workflow Workflow { get; set; }
    }
}
