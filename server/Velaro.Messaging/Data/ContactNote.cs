using System;

namespace Velaro.Messaging.Data
{
    public class ContactNote
    {
        public long Id { get; set; }
        public long ContactId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public string Text { get; set; }

        public virtual WorkspaceUser WorkspaceUser { get; set; }
        public virtual Contact Contact { get; set; }
    }
}
