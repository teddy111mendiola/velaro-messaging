using System;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.ViewModels
{
    public class InboxViewModel(ConversationBase conversationBase)
    {
        public long Id { get; set; } = conversationBase.Id;
        public string Type { get; set; } = conversationBase.Type;
        public int? AssignedUserId { get; set; } = conversationBase.AssignedUserId;
        public string? AutomationJobId { get; set; } = conversationBase?.AutomationJobId;
        public string? AutomationJobStatus { get; set; } = conversationBase?.AutomationJob?.AutomationStatus;
        public string? WorkflowJobId { get; set; } = conversationBase?.WorkflowJob?.Id;
        public string? WorkflowJobStatus { get; set; } = conversationBase?.WorkflowJob?.Status;
        public int TeamId { get; set; } = conversationBase.TeamId;
        public long ContactId { get; set; } = conversationBase.ContactId;
        public string ContactName { get; set; } = conversationBase.Contact?.DisplayName;
        public string ContactPic { get; set; } = conversationBase.Contact?.Picture;
        public string ContactLanguage { get; set; } = conversationBase.Contact?.Language;
        public string LastMessageText { get; set; }
        public DateTimeOffset? StartTimestamp { get; set; } = conversationBase.StartTimestamp;
        public string Source { get; set; } = conversationBase.Source;
        public string Status { get; set; } = conversationBase.Status;
        public string AgentName { get; set; } = conversationBase.AssignedUser?.DisplayName;

        public string AssignmentStatus { get; set; } = conversationBase.AssignedUserId != null
            ? Constants.AssignmentStatus.Assigned
            : conversationBase.AutomationJob?.AutomationStatus == "in_progress"
                ? Constants.AssignmentStatus.BotChat
                : Constants.AssignmentStatus.Incoming;
        public int UnassignTime { get; set; } = conversationBase.Team.RoutingConfig.UnassignTime;
        public string Topic { get; set; } = conversationBase.TopicOrDefault;
        public DateTimeOffset? LastMessageTimestamp { get; set; }
        public DateTimeOffset? FirstResponseTimestamp { get; set; }
        public DateTimeOffset? UnassignWarningTimestamp { get; set; }
        public bool InWorkflow { get; set; } = conversationBase.WorkflowJob?.Id != null;
        public string ContactStatus { get; set; }
        public string ResolvedReason { get; set; } = conversationBase.ResolvedReason;
        public string GeoCountryCode { get; set; } = conversationBase.GeoCountryCode;
        // Geo fields
        public string CountryName { get; set; } = conversationBase.CountryName;
        public string IpAddress { get; set; } = conversationBase.IpAddress;
        public string CityName { get; set; } = conversationBase.CityName;
        public double? Latitude { get; set; } = conversationBase.Latitude;
        public double? Longitude { get; set; } = conversationBase.Longitude;
        public string IVRErrorCode { get; set; } = conversationBase.IVRErrorCode;
        public string IVRErrorMessage { get; set; } = conversationBase.IVRErrorMessage;
        public DateTimeOffset? IVRErrorTimestamp { get; set; } = conversationBase.IVRErrorTimestamp;
    }
}