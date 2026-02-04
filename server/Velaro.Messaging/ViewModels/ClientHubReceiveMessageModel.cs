using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.ViewModels
{
    public class ClientHubReceiveMessageModel(Conversation conversation, Message message)
    {
        public long ConversationBaseId { get; set; } = conversation.Id;
        public int? AssignedUserId { get; set; } = conversation.AssignedUserId;
        public int? AssignedBotId { get; set; } = conversation.AutomationJob?.BotId;
        public object Message { get; set; } = new MessageViewModel(message);
        public bool InWorkflow { get; set; } = conversation.WorkflowJob?.Id != null;
    }
}
