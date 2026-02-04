using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Velaro.Messaging.Data.v10Config
{
    [PrimaryKey("Id")]
    public class ApplicationUser
    {
        public string Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string HeadshotUrl { get; set; }
        public string DisplayName { get; set; }
        public string Language { get; set; }
        public string TimeZone { get; set; }
        public virtual ICollection<UserSite> UserSites { get; set; }
        public virtual ICollection<UserGroup> UserGroups { get; set; }
    }
}