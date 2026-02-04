namespace Velaro.Messaging.Data.v10Config
{
    public class UserSite
    {
        public int UserSiteId { get; set; }
        public int UserId { get; set; }
        public int SiteId { get; set; }
        public bool IsActive { get; set; }
        public bool IsAdministrator { get; set; }
        public bool IsBuyer { get; set; }
        public bool HasLicense { get; set; }
        public bool IsManager { get; set; }
        public bool IsAgent { get; set; }
        public bool IsViewer { get; set; }
        public virtual ApplicationUser User { get; set; }
        public virtual Site Site { get; set; }
    }
}
