using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ConversationNotesController(
        MessagingContext context,
       ClientHubSender clientHub,
        IOpenAIService openAiService)
        : ClientControllerBase
    {
        private readonly ILoggingService _logger = new LoggingService<ConversationNotesController>();

        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync([FromQuery]long conversationBaseId)
        {
            var notes = await context.ConversationNotes
                .Where(x => x.ConversationBase.SiteId == SiteId)
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .Select(x => new
                {
                    id = x.Id,
                    user = x.WorkspaceUser.DisplayName,
                    date = x.CreatedAt,
                    text = x.Text
                })
                .ToListAsync();
            
            return Ok(notes);
        }
        
        [HttpGet("Summary/{id:long}")]
        public async Task<IActionResult> GetSummaryAsync(long id)
        {
            var conversation = await context.Conversations
                .Include(x => x.Messages)
                .Include(x => x.AssignedUser)
                .Include(x => x.Contact)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                _logger.Error("A conversation with the provided conversationBaseId was not found");
                NotFound();
            }

            var summary = await openAiService.CreateChatSummaryAsync(conversation);
            
            return Ok(summary);
        }

        [HttpPost("")]
        public async Task<IActionResult> PostAsync([FromBody] AddConversationNoteModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var sanitizer = new HtmlSanitizer();
            var sanitizedText = sanitizer.Sanitize(model.Text);
            model.Text = sanitizedText;

            var conversationBase = await context.ConversationBases.Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == model.ConversationBaseId)
                .SingleOrDefaultAsync();

            if (conversationBase == null)
            {
                return NotFound();
            }

            var workspaceUser = await context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);

            var entity = new ConversationNote
            {
                Text = model.Text,
                WorkspaceUser = workspaceUser
            };

            conversationBase.Notes.Add(entity);
            await context.SaveChangesAsync();
            await clientHub.ConversationNoteAddedAsync(conversationBase, entity);

            return NoContent();
        }
    }

    public class AddConversationNoteModel
    {
        public long ConversationBaseId { get; set; }

        [Required]
        public string Text { get; set; }
    }
}
