using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Services
{
    public class AutoAssignService(
        MessagingContext context,
        IAssignmentService assignmentService,
        MissedChatService missedChatService,
        TeamAvailabilityService teamAvailabilityService)
    {
        public async Task AutoAssignUserAsync(ConversationBase conversationBase, RoutingRequest routingRequest)
        {
            WorkspaceUser user = null;
            if (routingRequest.SkillId != null)
            {
                var users = await context.WorkspaceUsers
                    .Where(x => x.SiteId == conversationBase.SiteId)
                    .Where(x => x.Status == UserStatus.Available && !x.IsDeleted)
                    .Where(x => x.SkillUser.Any(y => y.SkillId == routingRequest.SkillId))
                    .ToListAsync();

                var skill = await context.Skills.Where(x => x.Id == routingRequest.SkillId).FirstOrDefaultAsync();


                if (skill.RoutingType == "roundRobin")
                {
                    user = GetRoundRobin(users);
                }

                if (skill.RoutingType == "leastBusy")
                {
                    user = await GetRoundRobinLeastBusyAsync(users);
                }

                if (user == null)
                {
                    return;
                }

                conversationBase.AssignedUser = user;
                conversationBase.AssignedUserId = user.Id;
                user.LastAutoAssignment = DateTime.UtcNow;
            }
            else
            {
                var availabilityResult =
                    await teamAvailabilityService.GetTeamAvailabilityAsync(conversationBase.SiteId,
                        conversationBase.TeamId);
                var agentResults = availabilityResult.AgentResults;
                if (conversationBase.Source is ConversationSource.Web or ConversationSource.Call)
                {
                    if (availabilityResult.TeamStatus != AvailabilityStatus.Available)
                    {
                        await HandleUnavailableResultAsync(conversationBase, availabilityResult);
                        return;
                    }

                    //only web chats care about availability right now
                    agentResults = agentResults.Where(x => x.AgentStatus == AvailabilityStatus.Available).ToList();
                }

                var availableUsers = agentResults.Select(x => x.User).ToList();

                user = conversationBase.Team.RoutingConfig.RoutingType switch
                {
                    RoutingTypes.RoundRobin => GetRoundRobin(availableUsers),
                    RoutingTypes.RoundRobinLeastBusy => await GetRoundRobinLeastBusyAsync(availableUsers),
                    _ => throw new Exception("Routing type not supported."),
                };

                if (user == null)
                {
                    throw new Exception("Failed to auto assign an available user.");
                }

                conversationBase.AssignedUser = user;
                conversationBase.AssignedUserId = user.Id;
                user.LastAutoAssignment = DateTime.UtcNow;
            }

            await context.SaveChangesAsync();
            await assignmentService.CreateAssignmentAsync(conversationBase.Id, conversationBase.SiteId, user.Id,
                routingRequest.InitiatingUserId);
        }

        private WorkspaceUser GetRoundRobin(List<WorkspaceUser> users)
        {
            return users.OrderBy(x => x.LastAutoAssignment).FirstOrDefault();
        }

        private async Task<WorkspaceUser> GetRoundRobinLeastBusyAsync(List<WorkspaceUser> users)
        {
            var userIds = users.Select(x => x.Id);

            // we will determine "business" based on how many messages an assigned user has received
            // in the last 15 minutes.

            // NOTE: this probably won't perform well when we get to a point where we have millions of messages.
            // An index may be the solution, but we can also consider denormalizing data into a separate table that
            // tracks received messages for assigned users.

            // var receivedMessageDict = await _context.Messages
            //     .Where(x => x.Timestamp > DateTimeOffset.UtcNow.AddMinutes(-15))
            //     .Where(x => x.Conversation.AssignedUserId != null)
            //     .Where(x => userIds.Contains(x.Conversation.AssignedUserId.Value))
            //     .Where(x => x.IsAutoResponse == false)
            //     .Where(x => x.ContactId != null)
            //     .GroupBy(x => x.Conversation.AssignedUserId)
            //     .ToDictionaryAsync(x => x.Key, x => x.Count());

            // Current requirements call for a simpler function that just takes into account total number of assigned
            // conversations. Leaving the 15 minutes code commented above in case this requirement changes later.

            var assignedConversations = await context.Conversations
                .Include(x => x.AssignedUser)
                .Where(x => x.Status == "Open")
                .Where(x => x.AssignedUserId != null)
                .Where(x => userIds.Contains(x.AssignedUserId.Value))
                .ToListAsync();
            var assignedConversationsDict = assignedConversations.GroupBy(x => x.AssignedUser)
                .ToDictionary(x => x.Key.Id, x => x.Count());

            int GetReceivedMessages(int userId)
            {
                //return receivedMessageDict.TryGetValue(userId, out var val) ? val : 0;
                return assignedConversationsDict.TryGetValue(userId, out var val) ? val : 0;
            }

            // return the least busy user, fall back to last auto assignment date.

            return users.OrderBy(x => GetReceivedMessages(x.Id))
                .ThenBy(x => x.LastAutoAssignment)
                .FirstOrDefault();
        }

        private async Task HandleUnavailableResultAsync(ConversationBase conversationBase,
            TeamAvailabilityResult availabilityResult)
        {
            var reason = availabilityResult.TeamStatus switch
            {
                AvailabilityStatus.Unavailable => MissedReason.AgentsNotAvailable,
                AvailabilityStatus.Busy => MissedReason.AgentsBusy,
                AvailabilityStatus.OutOfSchedule => MissedReason.OutOfSchedule,
                _ => throw new NotImplementedException("Unknown availability status."),
            };

            await missedChatService.HandleMissedChatAsync(conversationBase, reason);
        }
    }
}