using System.Collections.Generic;

namespace Velaro.Messaging.Data.v10Config
{
    public class Site
    {
        public int SiteId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyURL { get; set; }
        public string CompanyId { get; set; }
        public string City { get; set; }
        public string DataDisclosureText { get; set; }
        public virtual ICollection<UserSite> UserSites { get; set; } = new List<UserSite>();
    }
}