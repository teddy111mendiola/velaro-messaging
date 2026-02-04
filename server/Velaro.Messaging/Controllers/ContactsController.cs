using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ContactsController(MessagingContext context, ClientHubSender clientHub, ContactService contactService, MessengerHubSender messengerHub)
        : ClientControllerBase
    {
        [HttpGet("list")]
        public async Task<IActionResult> GetListAsync()
        {
            var contacts = await context.Contacts
                .Include(x => x.ConversationBases)
                .Where(x => x.SiteId == SiteId)
                .OrderByDescending(x => x.DateCreated)
                .Select(x => new ContactViewModel(x))
                .ToListAsync();

            return Ok(new { contacts });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(long id)
        {
            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Select(x => new
                {
                    x.Id,
                    x.UniqueId,
                    x.FirstName,
                    x.LastName,
                    x.FallbackName,
                    x.Picture,
                    x.Name,
                    x.Email,
                    x.Phone,
                    x.Mobile,
                    x.Address,
                    x.City,
                    x.State,
                    x.Country,
                    x.ZipCode,
                    x.Company,
                    x.CompanyWebsite,
                    x.JobTitle,
                    x.FacebookProfileUrl,
                    x.WhatsAppProfileUrl,
                    x.LinkedInProfileUrl
                        
                })
                .SingleOrDefaultAsync(x => x.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(long id, ContactPostModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            contact.UniqueId = model.UniqueId;
            contact.FirstName = model.FirstName;
            contact.LastName = model.LastName;
            contact.Email = model.Email;
            contact.Phone = model.Phone;
            contact.Mobile = model.Mobile;
            contact.Address = model.Address;
            contact.ZipCode = model.ZipCode;
            contact.Country = model.Country;
            contact.Company = model.Company;
            contact.CompanyWebsite = model.CompanyWebsite;
            contact.JobTitle = model.JobTitle;
            contact.FacebookProfileUrl = model.FacebookProfileUrl;
            contact.WhatsAppProfileUrl = model.WhatsAppProfileUrl;
            contact.LinkedInProfileUrl = model.LinkedInProfileUrl;

            await context.SaveChangesAsync();

            await clientHub.ContactUpdatedAsync(contact);

            return NoContent();
        }

        [HttpPut("{id}/language")]
        public async Task<IActionResult> UpdateLanguageAsync(long id, [FromBody] UpdateLanguageModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Language))
            {
                return BadRequest("Language is required");
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            contact.Language = model.Language;
            await context.SaveChangesAsync();

            // Notify agents of contact update
            await clientHub.ContactUpdatedAsync(contact);

            // Find the active conversation for this contact to send a system message
            var conversation = await context.Conversations
                .Include(c => c.Contact)
                .Where(c => c.ContactId == id)
                .Where(c => c.Status == "Open")
                .OrderByDescending(c => c.StartTimestamp)
                .FirstOrDefaultAsync();

            if (conversation != null)
            {
                // Get language display name
                var languageDisplayName = LanguageService.GetLanguageDisplayName(model.Language) ?? model.Language;

                // Create a system message to notify about the language change
                var systemMessage = new Message
                {
                    Text = $"Translation language changed to {languageDisplayName}",
                    Contact = contact,
                    SiteId = SiteId,
                    Conversation = conversation,
                    Type = MessageType.System
                };

                conversation.Messages.Add(systemMessage);
                await context.SaveChangesAsync();

                // Send the system message to both messenger and client using the proven pattern
                await messengerHub.ReceiveMessageAsync(systemMessage);
                await clientHub.ReceiveMessageAsync(conversation, systemMessage);
            }

            // Also send the language-changed event to trigger message reload with translations
            await messengerHub.LanguageChangedAsync(contact.Id, model.Language);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(ContactPostModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contact = new Contact
            {
                SiteId = SiteId,
                UniqueId = model.UniqueId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                Mobile = model.Mobile,
                Address = model.Address,
                ZipCode = model.ZipCode,
                Country = model.Country,
                Company = model.Company,
                CompanyWebsite = model.CompanyWebsite,
                JobTitle = model.JobTitle,
                FacebookProfileUrl = model.FacebookProfileUrl,
                WhatsAppProfileUrl = model.WhatsAppProfileUrl,
                LinkedInProfileUrl = model.LinkedInProfileUrl,
            };

            await contactService.CreateContactAsync(contact);
            
            // var workspaceUser = await _context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);
            //
            // var note = new ContactNote
            // {
            //     ContactId = contact.Id,
            //     Text = model.Notes,
            //     WorkspaceUser = workspaceUser
            // };                
            //     
            // await _context.ContactNotes.AddAsync(note);
            //
            // await _context.SaveChangesAsync();
            
            return Ok(contact.Id);
        }
    }
    
    public class ContactPostModel
    {
        public string UniqueId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [EmailAddress(ErrorMessage = "A valid email is required.")]
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        [RegularExpression(@"^\d{5}$", ErrorMessage = "A valid 5 digit zip code is required.")]
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public string Company { get; set; }
        public string CompanyWebsite { get; set; }
        public string JobTitle { get; set; }
        public string FacebookProfileUrl { get; set; }
        public string WhatsAppProfileUrl { get; set; }
        public string LinkedInProfileUrl { get; set; }
        public string Notes { get; set; }
    }

    public class UpdateLanguageModel
    {
        public string Language { get; set; }
    }
}