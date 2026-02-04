using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("Messenger/Contact")]
    public class MessengerContactController(
        MessagingContext context,
        ContactService contactService,
        ClientHubSender clientHubSender)
        : MessengerControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateContactAsync()
        {
            if (ContactId != null)
            {
                var contact = await context.Contacts
                    .Where(x => x.SiteId == SiteId)
                    .FirstOrDefaultAsync(x => x.Id == ContactId);

                if (contact == null)
                {
                    return NotFound();
                }

                return Ok(contact.Id);
            }

            var newContact = new Contact
            {
                SiteId = SiteId,
            };

            await contactService.CreateContactAsync(newContact);

            return Ok(newContact.Id);
        }

        [HttpPost("Language")]
        public async Task<IActionResult> UpdateLanguageAsync([FromBody] UpdateContactLanguageForm form)
        {
            if (ContactId == null)
            {
                return BadRequest("Contact ID is required");
            }

            if (string.IsNullOrWhiteSpace(form.Language))
            {
                return BadRequest("Language is required");
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == ContactId);

            if (contact == null)
            {
                return NotFound("Contact not found");
            }

            contact.Language = form.Language;
            await context.SaveChangesAsync();

            // Send real-time update to agents
            await clientHubSender.ContactUpdatedAsync(contact);

            return Ok();
        }
    }
}

// View model for language detection
namespace Velaro.Messaging.ViewModels
{
    public class DetectLanguageForm
    {
        public string Text { get; set; }
    }

    public class UpdateContactLanguageForm
    {
        public string Language { get; set; }
    }
}