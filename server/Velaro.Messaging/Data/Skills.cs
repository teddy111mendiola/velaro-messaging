using System.Collections.Generic;

namespace Velaro.Messaging.Data;

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsDeleted { get; set; }
    public int SiteId { get; set; }
    public bool AutoRoute { get; set; }
    public string RoutingType { get; set; }
    public bool AutoUnassign { get; set; }
    public int UnassignTime { get; set; }
    public bool AutoReassign { get; set; }

    public virtual ICollection<SkillUser> SkillUser { get; set; } = new List<SkillUser>();
}