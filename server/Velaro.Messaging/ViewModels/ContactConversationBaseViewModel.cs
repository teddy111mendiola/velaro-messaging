using System;
using System.Linq;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.ViewModels
{
    public abstract class ContactConversationBaseViewModel
    {
        public long Id { get; set; }
        public int? AssignedUserId { get; set; }
        public DateTimeOffset? StartTimestamp { get; set; }
        public int TeamId { get; set; }
        public string Status { get; set; }
        public string Type { get; set; }
        public AutomationJobViewModel AutomationJob { get; set; }
        public WorkflowJobViewModel WorkflowJob { get; set; }
        public AssignedUserViewModel AssignedUser { get; set; }
        public bool AIConversation { get; set; }
        public bool EndConversationButtonEnabled { get; set; }
        public bool TransferToAgentButtonEnabled { get; set; }
        public bool SubmittedPostchatSurvey { get; set; }
        public bool SubmittedUnavailableSurvey { get; set; }
        // Geo fields
        public string GeoCountryCode { get; set; }
        public string CountryName { get; set; }
        public string IpAddress { get; set; }
        public string CityName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        // Language field
        public string ContactLanguage { get; set; }

        protected ContactConversationBaseViewModel(ConversationBase conversationBase)
        {
            Id = conversationBase.Id;
            AssignedUserId = conversationBase.AssignedUserId;
            StartTimestamp = conversationBase.StartTimestamp;
            TeamId = conversationBase.TeamId;
            Status = conversationBase.Status;
            Type = conversationBase.Type;
            AssignedUser = conversationBase.AssignedUser == null
                ? null
                : new AssignedUserViewModel(conversationBase.AssignedUser);
            if (conversationBase.AssignedUser != null)
            {
                AssignedUser = new AssignedUserViewModel(conversationBase.AssignedUser);
            }

            if (conversationBase.AutomationJob != null && conversationBase.AssignedUser == null)
            {
                AssignedUser = new AssignedUserViewModel(conversationBase.AutomationJob.Bot);
                AutomationJob = new AutomationJobViewModel(conversationBase.AutomationJob);
            }

            if (conversationBase.WorkflowJob != null)
            {
                AssignedUser = new AssignedUserViewModel(conversationBase.WorkflowJob.Bot);
                WorkflowJob = new WorkflowJobViewModel(conversationBase.WorkflowJob);
            }
            if (conversationBase.SurveySubmissions != null)
            {
                SubmittedPostchatSurvey = conversationBase.SurveySubmissions.Any(x => x.Type == "postchat");
                SubmittedUnavailableSurvey = conversationBase.SurveySubmissions.Any(x => x.Type == "unavailable");
            }
            AIConversation = conversationBase.AutomationJob?.AIConfiguration != null || conversationBase.AutomationJob?.AIConfigurationId != null;
            EndConversationButtonEnabled = conversationBase.Team.EndConversationButtonEnabled;
            TransferToAgentButtonEnabled = conversationBase.Team.TransferToAgentButtonEnabled;
            GeoCountryCode = conversationBase.GeoCountryCode;
            CountryName = conversationBase.CountryName;
            IpAddress = conversationBase.IpAddress;
            CityName = conversationBase.CityName;
            Latitude = conversationBase.Latitude;
            Longitude = conversationBase.Longitude;
            ContactLanguage = conversationBase.Contact?.Language;
        }
    }

    public class ContactConversationViewModel(Conversation conversationBase)
        : ContactConversationBaseViewModel(conversationBase)
    {
        public string ContactStatus { get; set; } = conversationBase.ContactStatus;
    }

    public class ContactCallViewModel(Call call)
        : ContactConversationBaseViewModel(call)
    {
        public string CallState { get; set; } = call.CallState;
    }
}