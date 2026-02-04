using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class AssignedUserViewModel
    {
        public AssignedUserViewModel(BotProfile botProfile)
        {
            Id = botProfile.Id;
            UserName = botProfile.Name;
            Name = botProfile.Name;
            Picture = botProfile.Picture;
        }
        
        public AssignedUserViewModel(WorkspaceUser assignedUser)
        {
            Id = assignedUser.Id;
            Name = assignedUser.DisplayName;
            Picture = assignedUser.Picture;
        }

        public int Id { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Picture { get; set; }
    }
}