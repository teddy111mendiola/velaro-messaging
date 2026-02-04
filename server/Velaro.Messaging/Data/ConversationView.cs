using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    /// <summary>
    /// This table is used to track the last viewed message on a conversation per user
    /// so we are able to calculate unread messages.
    /// </summary>
    public class ConversationView
    {
        public long ConversationBaseId { get; set; }
        public int WorkspaceUserId { get; set; }
        public long LastViewedMessageId { get; set; }

        public virtual ConversationBase ConversationBase { get; set; }
        public virtual WorkspaceUser WorkspaceUser { get; set; }
    }
}
