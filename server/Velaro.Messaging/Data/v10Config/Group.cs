using System.Collections.Generic;

namespace Velaro.Messaging.Data.v10Config
{
    public class Group
    {
        public int GroupID { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        
        public virtual ICollection<UserGroup> UserGroups { get; set; } = new HashSet<UserGroup>();
    }
}