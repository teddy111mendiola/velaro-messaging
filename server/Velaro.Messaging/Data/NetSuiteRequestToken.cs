using System;

namespace Velaro.Messaging.Data
{
    public class NetSuiteRequestToken
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string TokenSecret { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
