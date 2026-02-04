using System.ComponentModel.DataAnnotations.Schema;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class ConversationWhatsAppIntegration
    {
        public long Id { get; set; }
        [ForeignKey(nameof(Conversation))]
        public long ConversationBaseId { get; set; }
        public int WhatsAppIntegrationId { get; set; }

        public virtual Conversation Conversation { get; set; }
        public virtual WhatsAppIntegration WhatsAppIntegration { get; set; }
    }
}
