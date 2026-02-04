namespace Velaro.Messaging.Hubs;

// public class AITestHubSender
// {
//     private readonly IHubContext<AITestHub> _atTestHub;
//
//     public AITestHubSender(IHubContext<AITestHub> atTestHub)
//     {
//         _atTestHub = atTestHub;
//     }
//
//     public async Task ReceiveMessageAsync(Message message)
//     {
//         var contactId = message.Conversation.ContactId;
//
//         await _atTestHub.Clients.AIGroup()
//             .SendAsync("receive-message", new
//             {
//                 Message = new MessageViewModel(message)
//             });
//     }
//     
// }