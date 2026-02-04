using System;

namespace Velaro.Messaging.Data
{
    public class IntegrationLog
    {
        public int Id { get; set; }
        public int TenantId { get; set; }
        public string Integration { get; set; }
        public string Message { get; set; }
        public string AdditionalInfo { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}