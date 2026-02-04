using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class TeamViewModel
    {
        public TeamViewModel()
        {
        }

        public TeamViewModel(Team team)
        {
            Id = team.Id;
            Name = team.Name;
            IsDeleted = team.IsDeleted;
            IsDefault = team.IsDefault;
            UserIds = team.TeamUsers.Select(x => x.UserId);
            RoutingAction = team.RoutingConfig.RoutingAction;
            RoutingType = team.RoutingConfig.RoutingType;
            UnassignAction = team.RoutingConfig.UnassignAction;
            UnassignTime = team.RoutingConfig.UnassignTime;
            UnassignWarningTime = team.RoutingConfig.UnassignWarningTime;
            InactiveAgentAction = team.RoutingConfig.InactiveAgentAction;
            AutoResolve = team.RoutingConfig.AutoResolve;
            AutoResolveTime = team.RoutingConfig.AutoResolveTime;
            EndConversationButtonEnabled = team.EndConversationButtonEnabled;
            TransferToAgentButtonEnabled = team.TransferToAgentButtonEnabled;
            BotAutoReassignment = team.RoutingConfig.BotAutoReassignment;
            BotAutoReassignmentTime = team.RoutingConfig.BotAutoReassignmentTime;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public string RoutingAction { get; set; }
        public string RoutingType { get; set; }
        public string UnassignAction { get; set; }
        public string InactiveAgentAction { get; set; }
        public int UnassignWarningTime { get; set; }
        public int UnassignTime { get; set; }
        public IEnumerable<int> UserIds { get; set; } = new List<int>();
        public bool AutoResolve { get; set; }
        public int AutoResolveTime { get; set; }
        public bool EndConversationButtonEnabled { get; set; }
        public bool TransferToAgentButtonEnabled { get; set; }
        public bool BotAutoReassignment { get; set; }
        public int? BotAutoReassignmentTime { get; set; }
    }
}