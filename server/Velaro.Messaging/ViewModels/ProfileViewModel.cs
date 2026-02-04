using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;
using Velaro.Shared;

namespace Velaro.Messaging.ViewModels
{
    public class ProfileViewModel
    {
        public ProfileViewModel()
        {
        }

        public ProfileViewModel(WorkspaceUser user)
        {
            Id = user.Id;
            Email = user.Email;
            Picture = user.Picture;
            DisplayName = user.DisplayName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Language = user.Language;
            Phone = user.Phone;
            Timezone = user.Timezone;
            Country = user.Country;
            SoundEnabled = user.SoundEnabled;
            NewConversationSound = user.NewConversationSound;
            NewMessageSound = user.NewMessageSound;
            TeamIds = user.TeamUsers.Select(x => x.TeamId);
            SkillIds = user.SkillUser.Select(x => x.SkillId);
            Roles = user.Roles;
            ChatTranslationsEnabled = user.ChatTranslationsEnabled;
            RepeatAlertsEnabled = user.RepeatAlertsEnabled;
        }

        public int Id { get; set; }
        public string Email { get; set; }
        public string Picture { get; set; }
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Language { get; set; }
        public string Phone { get; set; }
        public string Timezone { get; set; }
        public string Country { get; set; }
        public bool SoundEnabled { get; set; }
        public string NewConversationSound { get; set; }
        public string NewMessageSound { get; set; }
        public string SoundUrl { get; set; } = AppSettings.SoundsUrl;
        public IEnumerable<int> TeamIds { get; set; }
        public IEnumerable<int> SkillIds { get; set; }
        public List<string> Roles { get; set; }
        public bool ChatTranslationsEnabled { get; set; }
        public bool RepeatAlertsEnabled { get; set;}
    }
}
