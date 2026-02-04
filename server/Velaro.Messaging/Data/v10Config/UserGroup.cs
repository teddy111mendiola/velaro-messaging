using System.ComponentModel.DataAnnotations.Schema;

namespace Velaro.Messaging.Data.v10Config
{
    [Table("UserGroup")]
    public class UserGroup
        {
            public int UserGroupID { get; set; }
            public int UserID { get; set; }
            public int GroupID { get; set; }
            
           public virtual ApplicationUser User { get; set; }
        } 
}