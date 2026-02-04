using System.ComponentModel.DataAnnotations.Schema;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class MessageTranslation
    {
        public long Id { get; set; }
        public int SiteId { get; set; }
        public int? TeamId { get; set; }
        [ForeignKey(nameof(Conversation))]
        public long ConversationBaseId { get; set; }
        public long MessageId { get; set; }
        public string Language { get; set; }
        public string Text { get; set; }

        public virtual Team Team { get; set; }
        public virtual Conversation Conversation { get; set; }
        public virtual Message Message { get; set; }
    }
}
