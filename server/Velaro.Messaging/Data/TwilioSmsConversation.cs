using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class TwilioSmsConversation : Conversation
    {
        public TwilioSmsConversation()
        {
            Source = ConversationSource.TwilioSms;
        }
    }
}