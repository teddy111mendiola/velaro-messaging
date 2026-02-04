using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class WhatsAppIntegration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int TeamId { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string AccessToken { get; set; }
        public string AuthToken { get; set; }
        public string BusinessId { get; set; }
        public string PhoneId { get; set; }
        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
        public virtual Team Team { get; set; }

        public virtual ICollection<ConversationWhatsAppIntegration> ConversationWhatsAppIntegrations { get; set; } =
            new List<ConversationWhatsAppIntegration>();
    }
}
