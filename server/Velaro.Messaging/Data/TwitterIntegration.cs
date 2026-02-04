using System;
using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class TwitterIntegration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public int? GroupId { get; set; }
        public string UserId { get; set; }
        public string ScreenName { get; set; }
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string WebhookId { get; set; }
        public string WebhookUrl { get; set; }
        public DateTimeOffset WebhookCreatedTimestamp { get; set; }
        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
        public virtual Team Team { get; set; }

        public virtual ICollection<ConversationTwitterIntegration> ConversationTwitterIntegrations { get; set; } =
            new List<ConversationTwitterIntegration>();
    }
}
