using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class EmailConversation : Conversation
    {
        public string Subject { get; set; }
        public string LatestMessageId { get; set; }
        public string LatestReferences { get; set; }

        public EmailConversation()
        {
            Source = ConversationSource.Email;
        }
    }

 
}
