using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Models.Automation;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]

public class ContactKpiController(MessagingContext context) : ClientControllerBase
{
    [HttpGet("OpenCount")]
    public async Task<IActionResult> GetOpenConversationCount()
    {
        var conversations = await context.Conversations
            .Where(x => x.SiteId == SiteId)
            .Where(x => x.Status == ConversationStatus.Open)
            .Where(x => x.AssignedUserId != null)
            .ToListAsync();
            
        return Ok(conversations.Count);
    }
        
    [HttpGet("PendingCount")]
    public async Task<IActionResult> GetPendingConversationCount()
    {
        var conversations = await context.Conversations
            .Where(x => x.SiteId == SiteId)
            .Where(x => x.Status == ConversationStatus.Open)
            .Where(x => x.AssignedUserId == null)
            .Where(x => x.AutomationJob.AutomationStatus != AutomationStatus.InProgress)
            .ToListAsync();
            
        return Ok(conversations.Count);
    }
        
    [HttpGet("ResolvedCount")]
    public async Task<IActionResult> GetResolvedConversationCount()
    {
        var conversations = await context.Conversations
            .Where(x => x.SiteId == SiteId)
            .Where(x => x.Status == ConversationStatus.Resolved)
            .ToListAsync();
            
        return Ok(conversations.Count);
    }
}