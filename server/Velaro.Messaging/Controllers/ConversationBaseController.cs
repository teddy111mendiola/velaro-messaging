using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class ConversationBaseController(MessagingContext context) : ClientControllerBase
{
    private readonly ILoggingService _logger = new LoggingService<ConversationsController>();
    
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetAsync(long id)
    {
        var conversationBase = await context.ConversationBases
            .AsNoTracking()
            .Where(x => x.SiteId == SiteId)
            .Where(x => x.Id == id)
            .Include(x => x.Contact)
            .Include(x => x.AssignedUser)
            .Include(x => x.Team)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .SingleOrDefaultAsync();

        if (conversationBase != null)
        {
            return Ok(conversationBase.ToConversationBaseViewModel());
        }
        
        var customData = new Dictionary<object, object>
        {
            { "ConversationId", id }
        };
            
        _logger.Warn("Conversation not found", customData);
        return NoContent();

    }
}