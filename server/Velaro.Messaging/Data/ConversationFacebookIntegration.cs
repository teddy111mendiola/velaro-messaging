using System.ComponentModel.DataAnnotations.Schema;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class ConversationFacebookIntegration
    {
        public long Id { get; set; }
        [ForeignKey(nameof(Conversation))]
        public long ConversationBaseId { get; set; }
        public int FacebookIntegrationId { get; set; }

        public virtual Conversation Conversation { get; set; }
        public virtual FacebookIntegration FacebookIntegration { get; set; }
    }
}
