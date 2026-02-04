using System;

namespace Velaro.Messaging.Data
{
    public class AccelaCivicConfig
    {
        public int Id { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
        public string AccelaBaseUrl { get; set; }
        public int SiteId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string AgencyName { get; set; }
        public string EmailAddress { get; set; }
        public DateTimeOffset? TokenExpireAt { get; set; }
        public DateTimeOffset? RefreshTokenExpireAt { get; set; }
        public string Scope { get; set; }

        public int? TeamId { get; set; }
        public virtual Team Team { get; set; }
    }

    public class AccelaCreateField
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
}