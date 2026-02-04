using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.v10Config;
using ConfigContext = Velaro.Messaging.Data.Context.ConfigContext;

namespace Velaro.Messaging.Services
{
    public class SyncService(ConfigContext configContext, MessagingContext messagingContext)
    {
        private Dictionary<int, WorkspaceUser> _workspaceUsers;

        public async Task Sync(int siteId, string companyId)
        {
            await SyncGroupsAsync(siteId, companyId, await SyncUsersAsync(siteId));
            await CreateSubscription(siteId);
        }

        private async Task<List<UserSite>> SyncUsersAsync(int siteId)
        {
            var userSites = await GetConfigUsers(siteId);
            var grouplessUsers = userSites.Where(x => !x.User.UserGroups.Any()).ToList();
            var existingWorkspaceUsers = await GetWorkspaceUsers(siteId);
            _workspaceUsers = existingWorkspaceUsers.ToDictionary(x => x.VelaroUserId, x => x);

            foreach (var userSite in userSites)
            {
                var configUser = userSite.User;
                var roles = GetRoles(userSite);
                if (_workspaceUsers.TryGetValue(configUser.UserId, out var workspaceUser))
                {
                    workspaceUser.Email = configUser.UserName;
                    workspaceUser.DisplayName = configUser.DisplayName;
                    workspaceUser.Picture = configUser.HeadshotUrl;
                    workspaceUser.FirstName = configUser.FirstName;
                    workspaceUser.LastName = configUser.LastName;
                    workspaceUser.Timezone = configUser.TimeZone;
                    workspaceUser.Language = configUser.Language;
                    workspaceUser.MaxChats = 4;
                }
                else
                {
                    var user = new WorkspaceUser
                    {
                        SiteId = siteId,
                        VelaroUserId = configUser.UserId,
                        DisplayName = configUser.UserName,
                        FirstName = configUser.FirstName ?? string.Empty,
                        LastName = configUser.LastName ?? string.Empty,
                        Email = configUser.UserName,
                        Picture = configUser.HeadshotUrl,
                        Timezone = configUser.TimeZone,
                        Language = configUser.Language,
                        Roles = roles,
                        LicenseStatus = "Active"
                    };

                    messagingContext.WorkspaceUsers.Add(user);
                    _workspaceUsers.Add(user.VelaroUserId, user);
                }
            }

            // foreach (var workspaceUser in existingWorkspaceUsers)
            // {
            //     // if we have a tenant user that no longer maps to a config user, delete it.
            //
            //     // if (!configUserMap.ContainsKey(tenantUser.VelaroUserId))
            //     // {
            //     //     tenantUser.IsDeleted = true;
            //     // }
            // }

            await messagingContext.SaveChangesAsync();
            return grouplessUsers;
        }

        private static WorkspaceUser GetWorkspaceUser(int userId, Dictionary<int, WorkspaceUser> workspaceUsers)
        {
            workspaceUsers.TryGetValue(userId, out var workspaceUser);
            if (workspaceUser == null)
            {
                throw new Exception("Null TenantUser");
            }

            return workspaceUser;
        }


        private async Task SyncGroupsAsync(int siteId, string companyId, List<UserSite> grouplessUsers)
        {
            var existing = await messagingContext.Teams.FirstOrDefaultAsync(x => x.SiteId == siteId);

            //if groups already exist in messaging, skip the group sync
            if (existing != null)
            {
                return;
            }

            //var groups = new List<Team>();
            var groups = await configContext.Group
                .Where(x => x.SiteId == siteId)
                .Where(x => x.IsDeleted == false)
                .Include(x => x.UserGroups)
                //.Select(x => new {SiteId = x.SiteId, Name = x.Name, UserGroups = x.UserGroups})
                .ToListAsync();

            var teams = groups
                .Select(
                    x => new Team
                    {
                        SiteId = x.SiteId,
                        Name = x.Name,
                        VelaroGroupId = x.GroupID
                    }).ToList();

            if (!teams.Any() || grouplessUsers.Any())
            {
                var company = await configContext.Company.FirstOrDefaultAsync(x => x.Id == companyId);
                if (company == null)
                    throw new Exception("Company not found");
                var defaultTeam = new Team
                {
                    SiteId = siteId,
                    Name = company.CompanyName + " Team",
                    IsDefault = true
                };

                teams.Add(defaultTeam);

                foreach (var grouplessUser in grouplessUsers)
                {
                    defaultTeam.TeamUsers.Add(new TeamUser
                    {
                        UserId = GetWorkspaceUser(grouplessUser.UserId, _workspaceUsers).Id,
                    });
                }
            }
            else
            {
                teams.First().IsDefault = true;
            }

            await messagingContext.AddRangeAsync(teams);

            await messagingContext.SaveChangesAsync();

            foreach (var team in teams)
            {
                var v10Group = groups.FirstOrDefault(x => x.GroupID == team.VelaroGroupId);
                if (v10Group != null)
                    team.TeamUsers = v10Group.UserGroups.Select(y => new TeamUser
                    {
                        TeamId = team.Id,
                        UserId = GetWorkspaceUser(y.UserID, _workspaceUsers).Id
                    }).ToList();
            }

            var deployment = messagingContext.Deployments.FirstOrDefault(x => x.SiteId == siteId);

            if (deployment == null)
            {
                var defaultTeamId = teams.First(x => x.IsDefault).Id;

                var defaultDeployment = new Deployment
                {
                    SiteId = siteId,
                    DeploymentId = "default",
                    DisplayName = "Default Deployment",
                    TeamId = defaultTeamId,
                };

                messagingContext.Deployments.Add(defaultDeployment);
            }

            await messagingContext.SaveChangesAsync();
        }

        private async Task CreateSubscription(int siteId)
        {
            var subscription = messagingContext.Subscriptions.FirstOrDefault(x => x.SiteId == siteId);

            if (subscription != null)
            {
                return;
            }

            var defaultSubscription = new Subscription
            {
                SiteId = siteId,
                EnableWeb = true,
                EnableSms = true,
                EnableEmail = true,
                EnableWhatsapp = true,
                EnableFacebook = true,
                EnableNetsuite = true,
                EnableAutomation = true,
                EnableAI = true,
                EnableWorkflowRules = true,
                InboxRetentionDays = 30
            };

            await messagingContext.Subscriptions.AddAsync(defaultSubscription);

            await messagingContext.SaveChangesAsync();
        }

        private async Task<List<WorkspaceUser>> GetWorkspaceUsers(int siteId)
        {
            return await messagingContext.WorkspaceUsers.Where(x => x.SiteId == siteId).ToListAsync();
        }

        private async Task<List<UserSite>> GetConfigUsers(int siteId)
        {
            return await configContext.UserSites
                .Include(x => x.User.UserGroups)
                .Where(x => x.SiteId == siteId)
                .ToListAsync();
        }

        private List<string> GetRoles(UserSite userSite)
        {
            var roles = new List<string>();

            if (userSite.IsAdministrator)
            {
                roles.Add("Administrator");
            }

            if (userSite.IsManager)
            {
                roles.Add("Manager");
            }

            if (userSite.IsAgent)
            {
                roles.Add("Agent");
            }

            if (userSite.IsViewer)
            {
                roles.Add("Viewer");
            }

            return roles;
        }
    }
}