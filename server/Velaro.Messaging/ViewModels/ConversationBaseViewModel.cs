using System;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.ViewModels
{
    public class ConversationBaseViewModel(ConversationBase conversationBase)
    {
        public long Id { get; set; } = conversationBase.Id;
        public int? AssignedUserId { get; set; } = conversationBase.AssignedUserId;

        public string? AssignedBotName { get; set; } =
            conversationBase?.AutomationJob?.Bot.Name ?? conversationBase?.WorkflowJob?.Bot.Name;
        public DateTimeOffset? StartTimestamp { get; set; } = conversationBase.StartTimestamp;
        public DateTimeOffset? EndTimestamp { get; set; } = conversationBase.EndTimestamp;
        public int? GroupId { get; set; } = conversationBase.TeamId;
        public string Source { get; set; } = conversationBase.Source;
        public string Topic { get; set; } = conversationBase.TopicOrDefault;
        public string Status { get; set; } = conversationBase.Status;
        public string GroupName { get; set; } = conversationBase.Team?.Name;
        public ContactViewModel Contact { get; set; } = conversationBase.Contact == null
            ? null
            : new ContactViewModel(conversationBase.Contact);

        public AssignedUserViewModel AssignedUser { get; set; } = conversationBase.AssignedUser == null
            ? null
            : new AssignedUserViewModel(conversationBase.AssignedUser);

        public string AutomationJobId { get; set; } = conversationBase.AutomationJobId;
        public string AutomationJobStatus { get; set; } = conversationBase.AutomationJob?.AutomationStatus;
        public string ResolvedBy { get; set; } = conversationBase.ResolvedBy;
        public string ResolvedReason { get; set; } = conversationBase.ResolvedReason;
        public string Type { get; set; } = conversationBase.Type;
        public string ContactStatus { get; set; }
        public string GeoCountryCode { get; set; } = conversationBase.GeoCountryCode;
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