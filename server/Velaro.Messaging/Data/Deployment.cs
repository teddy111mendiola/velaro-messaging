using Newtonsoft.Json;

namespace Velaro.Messaging.Data
{
    public class Deployment
    {
        public int Id { get; set; }
        public string DeploymentId { get; set; }
        public string DisplayName { get; set; }
        public int SiteId { get; set; }
        public int TeamId { get; set; }
        public bool IsDeleted { get; set; }

        [JsonIgnore]
        public virtual Team Team { get; set; }
    }
}
