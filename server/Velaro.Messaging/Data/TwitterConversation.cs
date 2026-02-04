using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class TwitterConversation : Conversation
    {
        public TwitterConversation()
        {
            Source = ConversationSource.Twitter;
        }
    }
}