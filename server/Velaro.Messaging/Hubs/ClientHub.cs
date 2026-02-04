using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Hubs
{
    [Authorize]
    public class ClientHub(MessagingContext context) : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var workspaceUser = await GetWorkspaceUserAsync();
            await Groups.AddToTenantGroupAsync(Context.ConnectionId, workspaceUser.SiteId);
            await Groups.AddToUserGroupAsync(Context.ConnectionId, workspaceUser.Id);

            //admins get added to the admin group, everyone else gets added to their team groups
            if (workspaceUser.Roles.Contains("Administrator"))
            {
                await Groups.AddToAdminGroupAsync(Context.ConnectionId, workspaceUser.SiteId);
            }
            else
            {
                foreach (var teamUser in workspaceUser.TeamUsers)
                {
                    await Groups.AddToTeamGroupAsync(Context.ConnectionId, teamUser.TeamId);
                }
            }

            await base.OnConnectedAsync();
        }

        private async Task<WorkspaceUser> GetWorkspaceUserAsync()
        {
            return await context.WorkspaceUsers.Include(x => x.TeamUsers)
                .Where(x => x.Email == Context.User.Identity.Name)
                .FirstAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }

    public static partial class HubExtensions
    {
        public static Task AddToTenantGroupAsync(this IGroupManager groupManager, string connectionId, int siteId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Tenant:{siteId}");
        }

        public static Task AddToUserGroupAsync(this IGroupManager groupManager, string connectionId, int userId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"User:{userId}");
        }

        public static Task AddToTeamGroupAsync(this IGroupManager groupManager, string connectionId, int teamId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Team:{teamId}");
        }

        public static Task AddToAdminGroupAsync(this IGroupManager groupManager, string connectionId, int siteId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Admin:{siteId}");
        }

        public static IClientProxy TenantGroup(this IHubClients hubClients, int siteId)
        {
            return hubClients.Group($"Tenant:{siteId}");
        }

        public static IClientProxy UserGroup(this IHubClients hubClients, int userId)
        {
            return hubClients.Group($"User:{userId}");
        }

        public static IClientProxy TeamGroup(this IHubClients hubClients, int teamId)
        {
            return hubClients.Group($"Team:{teamId}");
        }

        public static IClientProxy AdminGroup(this IHubClients hubClients, int siteId)
        {
            return hubClients.Group($"Admin:{siteId}");
        }
    }
}