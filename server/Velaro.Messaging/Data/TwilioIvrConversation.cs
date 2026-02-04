using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class TwilioIvrConversation : Conversation
    {
        public TwilioIvrConversation()
        {
            Source = ConversationSource.TwilioIvr;
        }
    }
}