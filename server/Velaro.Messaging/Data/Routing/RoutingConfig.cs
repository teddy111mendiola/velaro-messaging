using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data.Routing;

public class RoutingConfig
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public int TeamId { get; set; } // temporary while we're still attached to team 
    public string Name { get; set; }

    [MaxLength(StringMaxLengthConstants.Names)]
    public string RoutingAction { get; set; } = RoutingActions.AutoRoute;

    [MaxLength(StringMaxLengthConstants.Names)]
    public string RoutingType { get; set; } = RoutingTypes.RoundRobin;

    [MaxLength(StringMaxLengthConstants.Names)]
    public string UnassignAction { get; set; } = UnassignActions.Reroute;

    public int UnassignWarningTime { get; set; } = 5;
    public int UnassignTime { get; set; } = 10;
    public bool AutoResolve { get; set; }
    public int AutoResolveTime { get; set; } = 30;

    [MaxLength(StringMaxLengthConstants.Names)]
    public string InactiveAgentAction { get; set; } = InactiveAgentActions.UnassignAgent;

    public bool BotAutoReassignment { get; set; }
    public int BotAutoReassignmentTime { get; set; }

    [JsonIgnore] public virtual Team Team { get; set; }
}