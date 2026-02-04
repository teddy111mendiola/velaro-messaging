using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels;

public class SkillViewModel
{
    public SkillViewModel()
    {
    }

    public SkillViewModel(Skill skill)
    {
        Id = skill.Id;
        Name = skill.Name;
        IsDeleted = skill.IsDeleted;
        AutoRoute = skill.AutoRoute;
        AutoReassign = skill.AutoReassign;
        RoutingType = skill.RoutingType;
        UserIds = skill.SkillUser.Select(x => x.UserId);
        AutoUnassign = skill.AutoUnassign;
        UnassignTime = skill.UnassignTime;
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsDefault { get; set; }
    public bool AutoRoute { get; set; }
    public bool AutoReassign { get; set; }
    public string RoutingType { get; set; }
    public bool AutoUnassign { get; set; }
    public int UnassignWarningTime { get; set; }
    public int UnassignTime { get; set; }
    public IEnumerable<int> UserIds { get; set; } = new List<int>();
}