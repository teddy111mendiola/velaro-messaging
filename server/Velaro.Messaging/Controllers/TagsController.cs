using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class TagsController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("Contacts")]
        public async Task<IEnumerable<object>> GetAllContactsAsync()
        {
            return await context.ContactTags
                .Where(x => x.SiteId == SiteId)
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Color
                })
                .ToListAsync();
        }

        [HttpGet("Conversations")]
        public async Task<IEnumerable<object>> GetAllConversationsAsync()
        {
            return await context.ConversationTags
                .Where(x => x.SiteId == SiteId)
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Color
                })
                .ToListAsync();
        }

        [HttpPost("Contact/Create")]
        public async Task<IActionResult> CreateContactTagAsync([FromBody] TagCreateModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tag = new ContactTag
            {
                SiteId = SiteId,
                Name = model.Name,
                Color = "gray"
            };

            context.ContactTags.Add(tag);

            await context.SaveChangesAsync();

            return Ok(tag);
        }

        [HttpPost("Conversation/Create")]
        public async Task<IActionResult> CreateConversationTagAsync([FromBody] TagCreateModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tag = new ConversationTag
            {
                SiteId = SiteId,
                Name = model.Name,
                Color = "gray"
            };

            context.ConversationTags.Add(tag);

            await context.SaveChangesAsync();

            return Ok(tag);
        }
        
        [HttpPut("Contact/Update")]
        public async Task<IActionResult> UpdateContactTagAsync([FromBody] TagUpdateModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tag = await context.ContactTags
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == model.Id);
            
            if (tag == null)
            {
                return NotFound("Tag not found");
            }

            tag.Name = model.Name;
            tag.Color = model.Color;

            await context.SaveChangesAsync();

            return Ok(tag);
        }
        
        [HttpPut("Conversation/Update")]
        public async Task<IActionResult> UpdateConversationTagAsync([FromBody] TagUpdateModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var tag = await context.ConversationTags
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == model.Id);
            
            if (tag == null)
            {
                return NotFound("Tag not found");
            }

            tag.Name = model.Name;
            tag.Color = model.Color;

            await context.SaveChangesAsync();

            return Ok(tag);
        }

        [HttpDelete("Contact/Delete/{id}")]
        public async Task<IActionResult> DeleteContactTagAsync(long id)
        {
            var tag = await context.ContactTags
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);
            
            if (tag == null)
            {
                return NotFound("Tag not found");
            }
            
            var tagAssociations = await context.ContactTagAssociations
                .Where(x => x.ContactTagId == id)
                .ToListAsync();

            context.ContactTagAssociations.RemoveRange(tagAssociations);
            
            tag.IsDeleted = true;

            context.ContactTags.Remove(tag);

            await context.SaveChangesAsync();

            return NoContent();
        }
        
        [HttpDelete("Conversation/Delete/{id}")]
        public async Task<IActionResult> DeleteConversationTagAsync(long id)
        {
            var tag = await context.ConversationTags
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);
            
            if (tag == null)
            {
                return NotFound("Tag not found");
            }
            
            var tagAssociations = await context.ConversationTagAssociations
                .Where(x => x.ConversationBaseId == id)
                .ToListAsync();

            context.ConversationTagAssociations.RemoveRange(tagAssociations);
            
            tag.IsDeleted = true;

            context.ConversationTags.Remove(tag);

            await context.SaveChangesAsync();

            return NoContent();
        }

    }
    
    public class TagCreateModel
    {
        public string Name { get; set; }
    }
    
    public class TagUpdateModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Color { get; set; }
    }
}
