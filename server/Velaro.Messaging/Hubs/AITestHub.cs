

// namespace Velaro.Messaging.Hubs
// {
//     [EnableCors(CorsPolicy.Messenger)]
//     public class AITestHub : Hub
//     {
//         public string License
//         {
//             get
//             {
//                 var httpContext = Context.GetHttpContext();
//                 return httpContext.Request.Query["license"];
//             }
//         }
//         
//
//         public override async Task OnConnectedAsync()
//         {
//             await Groups.AddToAIGroupAsync(Context.ConnectionId);
//             await base.OnConnectedAsync();
//         }
//
//         public override async Task OnDisconnectedAsync(Exception exception)
//         {
//             await base.OnDisconnectedAsync(exception);
//         }
//     }
//
//     public static partial class HubExtensions
//     {
//         public static Task AddToAIGroupAsync(this IGroupManager groupManager, string connectionId)
//         {
//             return groupManager.AddToGroupAsync(connectionId, $"AITest:");
//         }
//
//         public static IClientProxy AIGroup(this IHubClients hubClients)
//         {
//             return hubClients.Group($"AITest:");
//         }
//     }
// }
