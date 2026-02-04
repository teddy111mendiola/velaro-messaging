using System;

namespace Velaro.Messaging.Data
{
        public class FormstackConfig
        {
                public int Id { get; set; }
                public int SiteId { get; set; }
                public string DisplayName { get; set; }
                public string Token { get; set; }
                public string CreatedBy { get; set; }
                public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
                public string UpdatedBy { get; set; }
                public DateTimeOffset? UpdatedAt { get; set; }

        }
}