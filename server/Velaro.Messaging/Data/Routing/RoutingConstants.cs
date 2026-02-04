namespace Velaro.Messaging.Data.Routing;

public static class RoutingActions
{
    public const string AutoRoute = "AutoRoute";
    public const string Queue = "Queue";
}

public static class RoutingTypes
{
    public const string RoundRobin = "roundRobin";
    public const string RoundRobinLeastBusy = "leastBusy";
}

public static class UnassignActions
{
    public const string Reroute = "Reroute";
    public const string Nothing = "Nothing";
}

public static class InactiveAgentActions
{
    public const string UnassignAgent = "UnassignAgent";
    public const string MakeUnavailable = "MakeUnavailable";
}