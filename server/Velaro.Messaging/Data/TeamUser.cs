using Newtonsoft.Json;

namespace Velaro.Messaging.Data
{
    public class TeamUser
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        [JsonIgnore]
        public virtual Team Team { get; set; }
        [JsonIgnore]
        public virtual WorkspaceUser User { get; set; }
    }
}
