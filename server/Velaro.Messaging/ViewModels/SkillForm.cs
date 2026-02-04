namespace Velaro.Messaging.ViewModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class SkillForm
{
    [Required] [MaxLength(255)] public string Name { get; set; }
    public IEnumerable<int> UserIds { get; set; } = new List<int>();
    public bool AutoRoute { get; set; }
    public bool AutoReassign { get; set; }
    public string RoutingType { get; set; }
    public bool AutoUnassign { get; set; }
    public int UnassignTime { get; set; }
}