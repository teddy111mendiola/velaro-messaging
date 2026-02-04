using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class FacebookConversation : Conversation
    {
        public FacebookConversation()
        {
            Source = ConversationSource.Facebook;
        }
    }
}