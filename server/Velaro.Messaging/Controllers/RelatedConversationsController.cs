using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class RelatedConversationsController(ReadOnlyMessagingContext context) : ClientControllerBase
    {
        private const int TakeAmount = 25;

        [HttpGet("{conversationId}")]
        public async Task<IActionResult> GetAsync(long conversationId)
        {
            var conversation =
                await context.Conversations.FirstOrDefaultAsync(x => x.Id == conversationId && x.SiteId == SiteId);
            if (conversation == null)
            {
                return BadRequest("conversation not found");
            }

            var futureConversations = await StartQuery(
                context.Conversations
                    .Where(x => x.ContactId == conversation.ContactId)
                    .Where(x => x.StartTimestamp > conversation.StartTimestamp)
                    .OrderBy(x => x.StartTimestamp)
                    .Take(TakeAmount)
            ).Select(x => x.ToConversationBaseViewModel()).ToListAsync();

            var pastConversations = await StartQuery(
                context.Conversations
                    .Where(x => x.ContactId == conversation.ContactId)
                    .Where(x => x.StartTimestamp < conversation.StartTimestamp)
                    .OrderByDescending(x => x.StartTimestamp)
                    .Take(TakeAmount - futureConversations.Count + TakeAmount)
            ).Select(x => x.ToConversationBaseViewModel()).ToListAsync();
            pastConversations.Reverse();
            return Ok(new RelatedConversationsResponse
                { FutureConversations = futureConversations, PastConversations = pastConversations });
        }

        private IQueryable<Conversation> StartQuery(IQueryable<Conversation> query) =>
            query.Include(x => x.Contact)
                .Include(x => x.AssignedUser)
                .Include(x => x.Team)
                .Include(x => x.AutomationJob)
                .Include(x => x.WorkflowJobs)
                .Where(x => x.SiteId == SiteId);
    }

    public class RelatedConversationsResponse
    {
        public List<ConversationBaseViewModel> FutureConversations { get; set; } = [];
        public List<ConversationBaseViewModel> PastConversations { get; set; } = [];
    }
}