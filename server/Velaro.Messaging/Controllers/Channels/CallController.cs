using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.Calls;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Channels;

[Route("[controller]")]
public class CallController(CallService callService, MessagingContext context) : ClientControllerBase
{
    private static readonly ILoggingService Logger = new LoggingService<CallController>();
    [HttpPost("AcceptCall/{callId:long}")]
    public async Task<IActionResult> AcceptCall(long callId)
    {
        try
        {
            await callService.AcceptCall(callId, SiteId);
            return Ok();
        }
        catch (Exception e)
        {
            Logger.Exception(e);
            return StatusCode(500, e.Message);
        }
    }
    
    [HttpPost("{id:long}/Resolve")]
    public async Task<IActionResult> ResolveAsync(long id, [FromBody] TopicModel model)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var workspaceUser = await context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);

        await callService.ResolveAsync(SiteId, id, workspaceUser, ResolvedReason.AgentClosed, model.Topic);

        return Ok(new { });
    }
    
    [HttpGet("{callId:long}")]
    public async Task<IActionResult> GetCallAsync(long callId)
    {
        var call = await callService.GetCallAsync(SiteId, callId);
        return Ok(new CallViewModel(call));
    }
}