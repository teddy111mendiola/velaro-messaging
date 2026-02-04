using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class TagAssociationController(MessagingContext context, ClientHubSender clientHubSender)
        : ClientControllerBase
    {
        [HttpGet("Contact/Selected")]
        public async Task<IActionResult> GetContactSelectedAsync(long contactId)
        {
            return Ok(await GetSelectedContactTagsAsObjects(contactId));
        }

        [HttpGet("Conversation/Selected")]
        public async Task<IActionResult> GetConversationSelectedAsync(long conversationBaseId)
        {
            return Ok(await GetSelectedConversationTagsAsObjects(conversationBaseId));
        }

        [HttpPost("Contact/Associate")]
        public async Task<IActionResult> AssociateAsync(ContactTagsAssociationModel model)
        {
            var contactExists = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .AnyAsync(x => x.Id == model.ContactId);

            if (!contactExists)
            {
                return NotFound();
            }

            foreach (var tag in model.ContactTags)
            {
                context.Attach(tag);
                var assn = new ContactTagAssociation
                {
                    ContactId = model.ContactId,
                    ContactTag = tag
                };

                context.ContactTagAssociations.Add(assn);
            }

            await context.SaveChangesAsync();

            var allTags = await GetAllContactTagsAsObjects();
            var selectedTags = await GetSelectedContactTagsAsObjects(model.ContactId);
            
            await clientHubSender.ContactTagsUpdatedAsync(SiteId, model.ContactId, allTags, selectedTags);

            return NoContent();
        }
        
        [HttpPost("Conversation/Associate")]
        public async Task<IActionResult> AssociateAsync(ConversationTagsAssociationModel model)
        {
            var conversation = await context.ConversationBases.Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == model.ConversationBaseId)
                .SingleOrDefaultAsync();

            if (conversation == null)
            {
                return NotFound();
            }

            foreach (var tag in model.ConversationTags)
            {
                context.Attach(tag);
                var assn = new ConversationTagAssociation
                {
                    ConversationBaseId = model.ConversationBaseId,
                    ConversationTag = tag
                };

                context.ConversationTagAssociations.Add(assn);
            }

            await context.SaveChangesAsync();
            
            var allTags = await GetAllConversationTagsAsObjects();
            var selectedTags = await GetSelectedConversationTagsAsObjects(model.ConversationBaseId);
            
            await clientHubSender.ConversationTagsUpdatedAsync(conversation, allTags, selectedTags);

            return NoContent();
        }
        
        [HttpPost("Contact/Remove")]
        public async Task<IActionResult> RemoveContactTagAsync(ContactTagsRemoveModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var assn = await context.ContactTagAssociations
                .Where(x => x.Contact.SiteId == SiteId)
                .Where(x => x.ContactId == model.ContactId)
                .SingleOrDefaultAsync(x => x.ContactTag.Id == model.TagId);

            if (assn != null)
            {
                context.ContactTagAssociations.Remove(assn);
                await context.SaveChangesAsync();
            }

            var allTags = await GetAllContactTagsAsObjects();
            var selectedTags = await GetSelectedContactTagsAsObjects(model.ContactId);
            
            await clientHubSender.ContactTagsUpdatedAsync(SiteId, model.ContactId, allTags, selectedTags);

            return NoContent();
        }

        [HttpPost("Conversation/Remove")]
        public async Task<IActionResult> RemoveConversationTagAsync(ConversationTagsRemoveModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var conversation = await context.Conversations.Include(x => x.Team)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == model.ConversationBaseId)
                .SingleOrDefaultAsync();

            var assn = await context.ConversationTagAssociations
                .Where(x => x.ConversationBase.SiteId == SiteId)
                .Where(x => x.ConversationBaseId == model.ConversationBaseId)
                .SingleOrDefaultAsync(x => x.ConversationTag.Id == model.TagId);

            if (assn != null)
            {
                context.ConversationTagAssociations.Remove(assn);
                await context.SaveChangesAsync();
            }

            var allTags = await GetAllConversationTagsAsObjects();
            var selectedTags = await GetSelectedConversationTagsAsObjects(model.ConversationBaseId);
            
            await clientHubSender.ConversationTagsUpdatedAsync(conversation, allTags, selectedTags);

            return NoContent();
        }

        private async Task<ContactTag[]> GetAllContactTagsAsObjects()
        {
            return await context.ContactTags
                .Where(x => x.SiteId == SiteId)
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => new ContactTag
                {
                    Id = x.Id,
                    Name = x.Name,
                    Color = x.Color
                }).ToArrayAsync();

        }

        private async Task<ConversationTag[]> GetAllConversationTagsAsObjects()
        {
            return await context.ConversationTags
                .Where(x => x.SiteId == SiteId)
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => new ConversationTag
                {
                    Id = x.Id,
                    Name = x.Name,
                    Color = x.Color
                }).ToArrayAsync();
        }
        
        private async Task<ContactTag[]> GetSelectedContactTagsAsObjects(long contactId)
        {
                return await context.ContactTagAssociations
                    .Where(x => x.Contact.SiteId == SiteId)
                    .Where(x => x.ContactId == contactId)
                    .Select(x => new ContactTag
                    {
                        Id = x.ContactTag.Id,
                        Name = x.ContactTag.Name,
                        Color = x.ContactTag.Color
                    }).ToArrayAsync();
        }
        
        private async Task<ConversationTag[]> GetSelectedConversationTagsAsObjects(long conversationBaseId)
        {
            return await context.ConversationTagAssociations
                .Where(x => x.ConversationBase.SiteId == SiteId)
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .Select(x => new ConversationTag
                {
                    Id = x.ConversationTag.Id,
                    Name = x.ConversationTag.Name,
                    Color = x.ConversationTag.Color
                }).ToArrayAsync();
        }
    }

    public class ContactTagsRemoveModel
    {
        public long ContactId { get; set; }

        [Required]
        public int TagId { get; set; }
    }
    public class ConversationTagsRemoveModel
    {
        public long ConversationBaseId { get; set; }

        [Required]
        public int TagId { get; set; }
    }

    public class ContactTagsAssociationModel
    {
        public long ContactId { get; set; }
        public ContactTag[] ContactTags { get; set; }
    }
    
    public class ConversationTagsAssociationModel
    {
        public long ConversationBaseId { get; set; }
        public ConversationTag[] ConversationTags { get; set; }
    }
}
