using System;

namespace Velaro.Messaging.Data
{
    public class MSDynamicsConfig
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string TenantId { get; set; }
        public string AccessToken { get; set; }
        public DateTimeOffset? AccessTokenExpiresAt { get; set; }
        public string ResourceUrl { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public int SiteId { get; set; }
        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }
    }
}