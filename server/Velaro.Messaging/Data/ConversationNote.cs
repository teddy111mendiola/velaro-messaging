using System;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class ConversationNote
    {
        public long Id { get; set; }
        public long ConversationBaseId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public string Text { get; set; }

        public virtual WorkspaceUser WorkspaceUser { get; set; }
        public virtual ConversationBase ConversationBase { get; set; }
    }
}
