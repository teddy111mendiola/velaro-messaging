using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Ganss.Xss;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ContactNotesController(MessagingContext context, IHubContext<ClientHub> clientHubContext)
        : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync([FromQuery]long contactId)
        {
            var notes = await context.ContactNotes
                .Where(x => x.Contact.SiteId == SiteId)
                .Where(x => x.ContactId == contactId)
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

        [HttpPost("")]
        public async Task<IActionResult> PostAsync([FromBody] AddContactNoteModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var sanitizer = new HtmlSanitizer();
            var sanitizedText = sanitizer.Sanitize(model.Text);
            model.Text = sanitizedText;

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == model.ContactId)
                .SingleOrDefaultAsync();

            if (contact == null)
            {
                return NotFound();
            }

            var workspaceUser = await context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);

            var entity = new ContactNote
            {
                Text = model.Text,
                WorkspaceUser = workspaceUser
            };

            contact.ContactNotes.Add(entity);
            await context.SaveChangesAsync();

            await clientHubContext.Clients.TenantGroup(SiteId).SendAsync("contact-note-added", new
            {
                contactId = contact.Id,
                note = new
                {
                    id = entity.Id,
                    user = workspaceUser.DisplayName,
                    date = entity.CreatedAt,
                    text = entity.Text
                }
            });

            return NoContent();
        }
    }

    public class AddContactNoteModel
    {
        public long ContactId { get; set; }

        [Required]
        public string Text { get; set; }
    }
}
