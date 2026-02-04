using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services;

public class TeamAvailabilityService(MessagingContext context)
{
    public async Task<TeamAvailabilityResult> GetTeamAvailabilityAsync(int siteId, int teamId)
    {
        var teamUsers = await context.WorkspaceUsers
            .Where(x => x.SiteId == siteId)
            .Where(x => !x.IsDeleted)
            .Where(x => x.LicenseStatus == UserLicenseStatus.Active)
            .Where(x => x.TeamUsers.Any(t => t.TeamId == teamId))
            .ToListAsync();

        var userIds = new HashSet<int>(teamUsers.Select(x => x.Id));

        var conversations = await context.WebConversation
            .Where(x => x.SiteId == siteId)
            .Where(x => x.AssignedUserId.HasValue && userIds.Contains(x.AssignedUserId.Value))
            .Where(x => x.Status == ConversationStatus.Open)
            .ToListAsync();
        var agentAvailabilityResults = teamUsers.Select(x => GetAgentAvailability(x, conversations)).ToList();

        var result = new TeamAvailabilityResult
        {
            AgentResults = agentAvailabilityResults
        };

        var isUnavailable = teamUsers.Count == 0 ||
                            agentAvailabilityResults.All(x => x.AgentStatus != AvailabilityStatus.Available);

        if (isUnavailable)
        {
            result.TeamStatus = AvailabilityStatus.Unavailable;

            if (agentAvailabilityResults.Any(x => x.AgentStatus == AvailabilityStatus.Busy))
            {
                result.TeamStatus = AvailabilityStatus.Busy;
            }

            return result;
        }

        result.TeamStatus = AvailabilityStatus.Available;
        return result;
    }

    private AgentAvailabilityResult GetAgentAvailability(WorkspaceUser user, List<WebConversation> conversations)
    {
        var result = new AgentAvailabilityResult
        {
            User = user,
            AgentStatus = AvailabilityStatus.Unavailable,
        };

        if (user.Status != UserStatus.Available)
        {
            return result;
        }

        result.AgentStatus = AvailabilityStatus.Available;

        var maxChats = user.MaxChats;
        var currentChatCount = conversations.Count(x => x.AssignedUserId == user.Id);
        if (currentChatCount >= maxChats)
        {
            result.AgentStatus = AvailabilityStatus.Busy;
        }

        return result;
    }
}

public class TeamAvailabilityResult
{
    public string TeamStatus { get; set; } //AvailabilityStatus
    public List<AgentAvailabilityResult> AgentResults { get; set; }
}

public class AgentAvailabilityResult
{
    public WorkspaceUser User { get; set; }
    public string AgentStatus { get; set; } //AvailabilityStatus
}

