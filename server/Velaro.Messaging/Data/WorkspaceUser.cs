using System;
using System.Collections.Generic;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class WorkspaceUser
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int VelaroUserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string DisplayName { get; set; }
        public string Phone { get; set; }
        public string Picture { get; set; }
        public bool IsDeleted { get; set; }
        public string Status { get; set; } = UserStatus.Offline;
        public DateTime? LastAutoAssignment { get; set; }
        public string Language { get; set; } = "en";
        public string Timezone { get; set; } = "GMT Standard Time";
        public string Country { get; set; } = "United States";
        public string LicenseStatus { get; set; } = UserLicenseStatus.Invited;
        public bool SoundEnabled { get; set; } = true;
        public string NewConversationSound { get; set; } = "new_message_1.mp3";
        public string NewMessageSound { get; set; } = "new_message_1.mp3";
        public bool ChatTranslationsEnabled { get; set; }
        public bool RepeatAlertsEnabled { get; set; }
        public int MaxChats { get; set; } = 4;
        public List<string> Roles { get; set; } = new();
        public virtual NotificationSettings NotificationSettings { get; set; }

        public virtual ICollection<ConversationBase> AssignedConversationBases { get; set; } =
            new List<ConversationBase>();

        public virtual ICollection<TeamUser> TeamUsers { get; set; } = new List<TeamUser>();
        public virtual ICollection<ConversationView> ConversationViews { get; set; } = new List<ConversationView>();
        public virtual ICollection<ContactNote> ContactNotes { get; set; } = new List<ContactNote>();
        public virtual ICollection<ConversationNote> ConversationNotes { get; set; } = new List<ConversationNote>();
        public virtual ICollection<SkillUser> SkillUser { get; set; } = new List<SkillUser>();
    }
}