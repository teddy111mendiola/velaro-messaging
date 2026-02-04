using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class ConversationAttribute
    {
        public long ConversationBaseId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public virtual ConversationBase ConversationBase { get; set; }
    }
}
