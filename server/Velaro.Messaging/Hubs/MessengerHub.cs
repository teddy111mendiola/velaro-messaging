using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.SignalR;
using Velaro.Messaging.Configuration;

namespace Velaro.Messaging.Hubs
{
    [EnableCors(CorsPolicy.Messenger)]
    public class MessengerHub : Hub
    {
        public string License
        {
            get
            {
                var httpContext = Context.GetHttpContext();
                return httpContext.Request.Query["license"];
            }
        }

        private long ContactId
        {
            get
            {
                var httpContext = Context.GetHttpContext();

                if (httpContext.Request.Query.TryGetValue("contactId", out var contactId))
                {
                    return long.Parse(contactId);
                }

                throw new Exception("no contactId");
            }
        }

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToContactGroupAsync(Context.ConnectionId, ContactId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }

    public static partial class HubExtensions
    {
        public static Task AddToContactGroupAsync(this IGroupManager groupManager, string connectionId, long contactId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Contact:{contactId}");
        }

        public static IClientProxy ContactGroup(this IHubClients hubClients, long contactId)
        {
            return hubClients.Group($"Contact:{contactId}");
        }
    }
}
