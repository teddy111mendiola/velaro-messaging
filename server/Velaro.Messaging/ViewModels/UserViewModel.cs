using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class UserViewModel
    {
        public UserViewModel()
        {
        }

        public UserViewModel(WorkspaceUser user)
        {
            Id = user.Id;
            VelaroUserId = user.VelaroUserId;
            Email = user.Email;
            Picture = user.Picture;
            DisplayName = user.DisplayName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            LicenseStatus = user.LicenseStatus;
            TeamIds = user.TeamUsers.Select(x => x.TeamId);
            SkillIds = user.SkillUser.Select(x => x.SkillId);
            Roles = user.Roles;
            Status = user.Status;
            MaxChats = user.MaxChats;
        }

        public int Id { get; set; }

        public int VelaroUserId { get; set; }

        public string Email { get; set; }

        public string Picture { get; set; }

        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string LicenseStatus { get; set; }
        public IEnumerable<int> TeamIds { get; set; } = new List<int>();
        public List<string> Roles { get; set; }
        public string Status { get; set; } = UserStatus.Available;
        public IEnumerable<int> SkillIds { get; set; } = new List<int>();

        public int MaxChats { get; set; }

        public static IEnumerable<UserViewModel> FromEntities(List<WorkspaceUser> users) =>
            users.Select(user => new UserViewModel(user));
    }
}