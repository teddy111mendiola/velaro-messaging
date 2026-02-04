using Newtonsoft.Json;

namespace Velaro.Messaging.Data;

public class SkillUser
{
    public int SkillId { get; set; }
    public int UserId { get; set; }
    [JsonIgnore]
    public virtual Skill Skill { get; set; }
    [JsonIgnore]
    public virtual WorkspaceUser User { get; set; }
}