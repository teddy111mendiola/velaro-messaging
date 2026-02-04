using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.ViewModels
{
    public class TeamForm
    {
        [Required] [MaxLength(255)] public string Name { get; set; }
        public IEnumerable<int> UserIds { get; set; } = new List<int>();
        public string RoutingAction { get; set; }
        public string UnassignAction { get; set; }
        public string RoutingType { get; set; }
        public bool IsDefault { get; set; }
        public string InactiveAgentAction { get; set; }
        public int UnassignWarningTime { get; set; }
        public int UnassignTime { get; set; }
        public bool AutoResolve { get; set; }
        public int AutoResolveTime { get; set; }
        public bool EndConversationButtonEnabled { get; set; }
        public bool TransferToAgentButtonEnabled { get; set; }
        public int BotAutoReassignmentTime { get; set; }
        public bool BotAutoReassignment { get; set; }
    }
}
