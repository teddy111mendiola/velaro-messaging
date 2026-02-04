using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Routing;

namespace Velaro.Messaging.Data
{
    public class Team
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? RoutingConfigId { get; set; }
        public int VelaroGroupId { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool TransferToAgentButtonEnabled { get; set; }
        public bool EndConversationButtonEnabled { get; set; }
        [Obsolete("Moved to RoutingConfig")] public bool AutoRoute { get; set; }
        [Obsolete("Moved to RoutingConfig")] public bool AutoReassign { get; set; }
        [Obsolete("Moved to RoutingConfig")] public string RoutingType { get; set; }
        [Obsolete("Moved to RoutingConfig")] public bool AutoUnassign { get; set; }
        [Obsolete("Moved to RoutingConfig")] public int UnassignWarningTime { get; set; }
        [Obsolete("Moved to RoutingConfig")] public int UnassignTime { get; set; }
        [Obsolete("Moved to RoutingConfig")] public bool AutoResolve { get; set; }
        [Obsolete("Moved to RoutingConfig")] public int AutoResolveTime { get; set; }
        [Obsolete("Moved to RoutingConfig")] public bool BotAutoReassignment { get; set; }
        [Obsolete("Moved to RoutingConfig")] public int BotAutoReassignmentTime { get; set; }

        [JsonIgnore] public virtual RoutingConfig RoutingConfig { get; set; } = new();
        [JsonIgnore] public virtual ICollection<AutoResponse> AutoResponses { get; set; } = new List<AutoResponse>();
        [JsonIgnore] public virtual ICollection<TeamUser> TeamUsers { get; set; } = new List<TeamUser>();

        [JsonIgnore]
        public virtual ICollection<ConversationBase> ConversationBases { get; set; } = new List<ConversationBase>();

        [JsonIgnore]
        public virtual ICollection<TwitterIntegration> TwitterIntegrations { get; set; } =
            new List<TwitterIntegration>();

        [JsonIgnore]
        public virtual ICollection<FacebookIntegration> FacebookIntegrations { get; set; } =
            new List<FacebookIntegration>();

        [JsonIgnore]
        public virtual ICollection<CannedResponse> CannedResponses { get; set; } = new List<CannedResponse>();

        [JsonIgnore] public virtual ICollection<BotProfile> BotProfiles { get; set; } = new List<BotProfile>();

        [JsonIgnore]
        public virtual ICollection<MessageTranslation> MessageTranslations { get; set; } =
            new List<MessageTranslation>();

        [JsonIgnore]
        public virtual ICollection<TwilioIntegration> TwilioIntegrations { get; set; } = new List<TwilioIntegration>();

        [JsonIgnore]
        public virtual ICollection<WhatsAppIntegration> WhatsAppIntegrations { get; set; } =
            new List<WhatsAppIntegration>();
    }
}