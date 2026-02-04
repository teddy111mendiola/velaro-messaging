using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class ConversationTagAssociation
    {
        public int ConversationTagId { get; set; }
        public long ConversationBaseId { get; set; }

        public virtual ConversationTag ConversationTag { get; set; }
        public virtual ConversationBase ConversationBase { get; set; }
    }
}
