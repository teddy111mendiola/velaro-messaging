using System;

namespace Velaro.Messaging.Data
{
    public class ShopifyConfig
    {
        public int Id { get; set; }

        public string StoreName { get; set; }

        public string AppClientID { get; set; }

        public string AppSecret { get; set; }

        public string Domain { get; set; }
        public string AdminAccessToken { get; set; }
        public string Scope { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset? UpdatedAt { get; set; }

        public int? TeamId { get; set; }

        public int SiteID { get; set; }

        public virtual Team Team { get; set; }
    }

}