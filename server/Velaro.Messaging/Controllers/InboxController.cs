using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Models.Automation;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class InboxController(MessagingContext context) : ClientControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] ConversationInboxModel model)
        {
            var allQuery = GetAllQuery(model.Filters);
            var mineQuery = GetMineQuery(allQuery);
            var incomingQuery = GetIncomingQuery(allQuery);

            var orderedAllQuery = Sort(allQuery, model);
            var orderedMineQuery = Sort(mineQuery, model);
            var orderedIncomingQuery = Sort(incomingQuery, model);

            var pagedAllQuery = Paginate(orderedAllQuery, model);
            var pagedMineQuery = Paginate(orderedMineQuery, model);
            var pagedIncomingQuery = Paginate(orderedIncomingQuery, model);

            return Ok(new
            {
                mine = new
                {
                    count = await mineQuery.CountAsync(),
                    conversations = await MaterializeAsync(pagedMineQuery),
                    page = 1
                },
                incoming = new
                {
                    count = await incomingQuery.CountAsync(),
                    conversations = await MaterializeAsync(pagedIncomingQuery),
                    page = 1
                },
                all = new
                {
                    count = await allQuery.CountAsync(),
                    conversations = await MaterializeAsync(pagedAllQuery),
                    page = 1
                }
            });
        }
        
        [HttpPost("LoadMoreConversations")]
        public async Task<IActionResult> LoadMoreConversationsAsync([FromBody] ConversationInboxModel model)
        {
            var allQuery = GetAllQuery(model.Filters);
            if (model.Tab == "mine")
            {
                var mineQuery = GetMineQuery(allQuery);
                var orderedMineQuery = Sort(mineQuery, model);
                var pagedMineQuery = Paginate(orderedMineQuery, model);
                return Ok(new
                {
                    count = await mineQuery.CountAsync(),
                    conversations = await MaterializeAsync(pagedMineQuery),
                    page = model.Page
                });
            }

            var orderedAllQuery = Sort(allQuery, model);
            var pagedAllQuery = Paginate(orderedAllQuery, model);
            
            return Ok(new
            {
                count = await allQuery.CountAsync(),
                conversations = await MaterializeAsync(pagedAllQuery),
                page = model.Page
            });
        }

        private async Task<List<InboxViewModel>> MaterializeAsync(IQueryable<ConversationBase> query)
        {
            var result = await query.ToListAsync();
            return result.Select(x => x.ToInboxModel()).ToList();
        }

        private IQueryable<ConversationBase> Sort(IQueryable<ConversationBase> query, ConversationInboxModel model)
        {
            if (model.SortDir == null)
            {
                throw new Exception("null sortDir parameter");
            }

            if (model.SortBy == null)
            {
                throw new Exception("null sortBy parameter");
            }

            var sortBy = model.SortBy.ToLowerInvariant();
            var sortDir = model.SortDir.ToLowerInvariant();

            Expression<Func<ConversationBase, object>> expression = model.SortBy switch
            {
                "id" => x => x.Id,
                "lastmessage" => x => (object)(x.LastMessageTimestamp != default ? x.LastMessageTimestamp : x.StartTimestamp),
                "agent" => x => x.AssignedUser.DisplayName,
                _ => throw new Exception($"invalid sortBy parameter {sortBy}")
            };

            return sortDir switch
            {
                "asc" => query.OrderBy(expression),
                "desc" => query.OrderByDescending(expression),
                _ => throw new Exception($"invalid sortDir parameter {sortDir}")
            };
        }

        private IQueryable<ConversationBase> Paginate(IQueryable<ConversationBase> query, ConversationInboxModel model)
        {
            return query
                .Skip(model.PageSize * (model.Page - 1))
                .Take(model.PageSize);
        }

        private IQueryable<ConversationBase> GetAllQuery(InboxFilters filters)
        {
            var subscription = context.Subscriptions.FirstOrDefault(x => x.SiteId == SiteId);
            
            if (subscription == null)
            {
                throw new Exception("Subscription not found");
            }
            
            var workspaceUser = context.WorkspaceUsers.FirstOrDefault(x => x.Id == UserId);
            if (workspaceUser == null)
            {
                throw new Exception("Workspace user not found");
            }
            
            var query = context.ConversationBases
                .AsNoTracking()
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .Include(x => x.AutomationJob)
                .Include(x => x.AssignedUser)
                .Where(x => x.SiteId == SiteId && (x.EndTimestamp == null || x.EndTimestamp >= DateTime.UtcNow.AddDays(-subscription.InboxRetentionDays)));

            // Restrict to team users if not administrator
            if (!workspaceUser.Roles.Contains("Administrator"))
            {
                var teamIds = context.TeamUsers
                    .AsNoTracking()
                    .Where(x => x.UserId == UserId)
                    .Select(x => x.TeamId)
                    .ToList();
                
                query = query.Where(x => teamIds.Contains(x.Team.Id));
            }

            var assignmentFilter = filters.Assignment ?? new List<string>();
            var assigned = assignmentFilter.Contains(AssignmentStatus.Assigned);
            var incoming = assignmentFilter.Contains(AssignmentStatus.Incoming);
            var botChat = assignmentFilter.Contains(AssignmentStatus.BotChat);

            query = GetAssignmentFilters(query, assigned, incoming, botChat);

            var agentsFilter = filters.Agent;
            if (agentsFilter != null && agentsFilter.Any())
            {
                query = query.Where(x =>
                    x.AssignedUserId != null && agentsFilter.Contains(x.AssignedUserId.Value));
            }

            var teamsFilter = filters.Team;
            if (teamsFilter != null && teamsFilter.Any())
            {
                query = query.Where(x => teamsFilter.Contains(x.TeamId));
            }

            var statusFilter = filters.Status;
            if (statusFilter != null && statusFilter.Any())
            {
                query = query.Where(x =>
                    (statusFilter.Contains("AutoClosed") && x.ResolvedReason == "Auto-Closed") ||
                    statusFilter.Contains(x.Status)
                );
            }

            var channelFilter = filters.Channel;
            if (channelFilter != null && channelFilter.Any())
            {
                query = query.Where(x => channelFilter.Contains(x.Source));
            }

            return query;
        }

        private IQueryable<ConversationBase> GetMineQuery(IQueryable<ConversationBase> query)
        {
            return query.Where(x => x.AssignedUserId == UserId);
        }

        private static IQueryable<ConversationBase> GetIncomingQuery(IQueryable<ConversationBase> query)
        {
            return query.Where(x => x.AssignedUserId == null && x.Status == "Open");
        }

        private List<TeamUser> GetTeamUsersAsync()
        {
            return context.TeamUsers.Where(x => x.UserId == UserId).ToList();
        }

        private IQueryable<ConversationBase> GetAssignmentFilters(IQueryable<ConversationBase> query, bool assigned,
            bool incoming, bool botChat)
        {
            // If all filters are selected or none are selected, return unfiltered
            if ((assigned && incoming && botChat) || (!assigned && !incoming && !botChat))
            {
                return query;
            }

            // Build filter expression based on selected options
            return query.Where(x =>
                (assigned && x.AssignedUserId != null) ||
                (incoming && x.AssignedUserId == null && x.Status == "Open" && 
                 (x.AutomationJobId == null || x.AutomationJob.AutomationStatus == AutomationStatus.Done)) ||
                (botChat && x.AutomationJobId != null)
            );
        }
    }

    public class ConversationInboxModel
    {
        public InboxFilters Filters { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public string SortBy { get; set; } = "id";
        public string SortDir { get; set; } = "asc";
        public string Tab { get; set; } = "all";
    }

    public class InboxFilters
    {
        public List<string> Assignment { get; set; } = new();
        public List<string> Status { get; set; } = new();
        public List<string> Channel { get; set; } = new();

        public List<int> Agent { get; set; } = new();
        public List<int> Team { get; set; } = new();
    }
}