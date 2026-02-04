using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Shared.Models.Automation;

namespace Velaro.Messaging.Controllers
{
    public class UnreadMessagesController(MessagingContext context, IHubContext<MessengerHub> messengerHub)
        : ClientControllerBase
    {
        [HttpGet("UnreadMessages")]
        public async Task<IActionResult> GetUnreadMessages()
        {
            var teamUsers = GetTeamUsersAsync();
            var teamIds = teamUsers.Select(x => x.TeamId);

            var query =
                from conversation in context.Conversations
                    .Where(x => x.SiteId == SiteId)
                    .Where(x => x.Status == ConversationStatus.Open)
                    .Where(x => x.AutomationJob == null || x.AutomationJob.AutomationStatus == AutomationStatus.Done)
                    .Where(x => x.AssignedUserId == UserId || x.AssignedUserId == null)
                    .Where(x => teamIds.Contains(x.Team.Id))
                let lastViewedMessageId = conversation.Views
                    .Where(x => x.WorkspaceUserId == UserId)
                    .Select(x => x.LastViewedMessageId)
                    .DefaultIfEmpty()
                    .Single()
                select new
                {
                    conversation.Id,
                    UnreadMessages = conversation.Messages.Count(x => x.Id > lastViewedMessageId)
                };

            var dict = await query.ToDictionaryAsync(x => x.Id, x => x.UnreadMessages);

            return Ok(dict);
        }

        [HttpPost("UnreadMessages/Clear")]
        public async Task<IActionResult> ClearUnreadMessages(ClearUnreadMessagesModel model)
        {
            var lastMessageId = await context.Messages
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.ConversationBaseId == model.ConversationBaseId)
                .OrderByDescending(x => x.Id)
                .Select(x => x.Id)
                .DefaultIfEmpty()
                .FirstOrDefaultAsync();

            var conversationView = await context.ConversationViews
                .Where(x => x.WorkspaceUserId == UserId)
                .Where(x => x.ConversationBaseId == model.ConversationBaseId)
                .SingleOrDefaultAsync();

            var conversationBase = await context.ConversationBases
                .Where(x => x.Id == model.ConversationBaseId)
                .FirstOrDefaultAsync();

            if (conversationView == null)
            {
                conversationView = new ConversationView
                {
                    ConversationBaseId = model.ConversationBaseId,
                    WorkspaceUserId = UserId,
                    LastViewedMessageId = lastMessageId
                };

                context.ConversationViews.Add(conversationView);
            }
            else
            {
                conversationView.LastViewedMessageId = lastMessageId;
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                context.Entry(conversationView).State = EntityState.Detached;

                conversationView = await context.ConversationViews
                    .Where(x => x.WorkspaceUserId == UserId)
                    .Where(x => x.ConversationBaseId == model.ConversationBaseId)
                    .SingleOrDefaultAsync();

                if (conversationView != null)
                {
                    conversationView.LastViewedMessageId = lastMessageId;
                    await context.SaveChangesAsync();
                }
            }

            await messengerHub.Clients.ContactGroup(conversationBase.ContactId)
                .SendAsync("message-read", model.ConversationBaseId);

            return NoContent();
        }

        private List<TeamUser> GetTeamUsersAsync()
        {
            return context.TeamUsers.Where(x => x.UserId == UserId).ToList();
        }
    }

    public class ClearUnreadMessagesModel
    {
        public long ConversationBaseId { get; set; }
    }
}