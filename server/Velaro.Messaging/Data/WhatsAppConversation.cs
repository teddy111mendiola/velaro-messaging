using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class WhatsAppConversation : Conversation
    {
        public string Phone { get; set; }

        public WhatsAppConversation()
        {
            Source = ConversationSource.WhatsApp;
        }
    }

 
}
