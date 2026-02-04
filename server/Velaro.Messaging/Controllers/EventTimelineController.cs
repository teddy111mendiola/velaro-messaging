using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class EventTimelineController(MessagingContext context) : ClientControllerBase
{
    [HttpGet("contact/{contactId}")]
    public async Task<IActionResult> GetContactEventsAsync(long contactId)
    {
        var events = await context.EventTimelines
            .Where(x => x.ContactId == contactId)
            .OrderByDescending(x => x.DateCreated)
            .ToListAsync();
        
        return Ok(events);
    }
}