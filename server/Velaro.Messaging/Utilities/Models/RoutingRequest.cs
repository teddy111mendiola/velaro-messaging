namespace Velaro.Messaging.Utilities.Models;

public class RoutingRequest
{
    public int SiteId { get; set; }
    public long ConversationBaseId { get; set; }
    public int? TeamId { get; set; }
    public int? SkillId { get; set; }
    public int? InitiatingUserId { get; set; }
    public bool OnlyToAgents { get; set; }
}