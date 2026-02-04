using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class FacebookIntegration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? GroupId { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string AccessToken { get; set; }
        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }

        public virtual ICollection<ConversationFacebookIntegration> ConversationFacebookIntegrations { get; set; } =
            new List<ConversationFacebookIntegration>();
    }
}
