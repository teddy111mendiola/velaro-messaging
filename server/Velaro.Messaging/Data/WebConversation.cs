using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class WebConversation : Conversation
    {
        public WebConversation()
        {
            Source = ConversationSource.Web;
        }
    }
}