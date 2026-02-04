using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Services;

public class TeamService(MessagingContext context)
{
    public async Task<List<TeamDto>> GetTeamListAsync(int siteId)
    {
        var teams = await context.Teams
            .Include(x => x.RoutingConfig)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.IsDeleted == false)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var teamDtos = teams.Select(x => new TeamDto
        {
            Id = x.Id,
            Name = x.Name,
            IsDeleted = x.IsDeleted,
            IsDefault = x.IsDefault,
            EndConversationButtonEnabled = x.EndConversationButtonEnabled,
            TransferToAgentButtonEnabled = x.TransferToAgentButtonEnabled,
            RoutingAction = x.RoutingConfig?.RoutingAction,
            UnassignAction = x.RoutingConfig?.UnassignAction,
            RoutingType = x.RoutingConfig?.RoutingType,
            InactiveAgentAction = x.RoutingConfig?.InactiveAgentAction,
            UnassignTime = x.RoutingConfig?.UnassignTime ?? 0,
            UnassignWarningTime = x.RoutingConfig?.UnassignWarningTime ?? 0,
            AutoResolve = x.RoutingConfig?.AutoResolve,
            AutoResolveTime = x.RoutingConfig?.AutoResolveTime ?? 0,
            BotAutoReassignment = x.RoutingConfig?.BotAutoReassignment,
            BotAutoReassignmentTime = x.RoutingConfig?.BotAutoReassignmentTime ?? 0
        }).ToList();

        return teamDtos;
    }
    
    
    public async Task<Result<TeamViewModel>> CreateTeamAsync(TeamForm form, int SiteId)
    {
        var existingTeam = await context.Teams
            .Where(x => x.SiteId == SiteId)
            .Where(x => x.IsDeleted == false)
            .FirstOrDefaultAsync(x => x.Name == form.Name);

        if (existingTeam != null)
        {
            return Result<TeamViewModel>.Failure("A team with that name already exists.");
        }

        // Make sure userIds that don't belong to this tenant can't be added to a group.
        var safeUserIds = await context.WorkspaceUsers
            .Where(x => x.SiteId == SiteId)
            .Where(x => form.UserIds.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync();

        var team = new Team
        {
            SiteId = SiteId,
            Name = form.Name,
            TeamUsers = safeUserIds.Select(userId => new TeamUser { UserId = userId }).ToList(),
            IsDefault = form.IsDefault,
            EndConversationButtonEnabled = form.EndConversationButtonEnabled,
            TransferToAgentButtonEnabled = form.TransferToAgentButtonEnabled,
            RoutingConfig = new RoutingConfig
            {
                Name = form.Name + " - config",
                SiteId = SiteId,
                RoutingAction = form.RoutingAction,
                RoutingType = form.RoutingType,
                UnassignAction = form.UnassignAction,
                UnassignWarningTime = form.UnassignWarningTime,
                UnassignTime = form.UnassignTime,
                InactiveAgentAction = form.InactiveAgentAction,
                AutoResolve = form.AutoResolve,
                AutoResolveTime = form.AutoResolveTime,
                BotAutoReassignment = form.BotAutoReassignment,
                BotAutoReassignmentTime = form.BotAutoReassignmentTime,
            }
        };

        await context.Teams.AddAsync(team);
        await context.SaveChangesAsync();

        return Result<TeamViewModel>.Success(new TeamViewModel(team));
    }
    
    public class TeamDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDefault { get; set; }
        public bool EndConversationButtonEnabled { get; set; }
        public bool TransferToAgentButtonEnabled { get; set; }
        public string RoutingAction { get; set; }
        public string UnassignAction { get; set; }
        public string RoutingType { get; set; }
        public string InactiveAgentAction { get; set; }
        public int UnassignTime { get; set; }
        public int UnassignWarningTime { get; set; }
        public bool? AutoResolve { get; set; }
        public int AutoResolveTime { get; set; }
        public bool? BotAutoReassignment { get; set; }
        public int BotAutoReassignmentTime { get; set; }
    }
    
    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public T Value { get; private set; }
        public string Error { get; private set; }

        private Result(bool isSuccess, T value, string error)
        {
            IsSuccess = isSuccess;
            Value = value;
            Error = error;
        }

        public static Result<T> Success(T value) => new Result<T>(true, value, null);
        public static Result<T> Failure(string error) => new Result<T>(false, default(T), error);
    }
}