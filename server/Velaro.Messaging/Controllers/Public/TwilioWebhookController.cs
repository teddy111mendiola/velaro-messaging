using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services.Calls;

namespace Velaro.Messaging.Controllers.Public;

[Route("{SiteID:int}/TwilioWebhook")]
public class TwilioWebhookController(CallService callService) : ControllerBase
{
    
    [Route("Agent")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> TwilioCallAgentWebhook(int siteId, long callId, [FromForm] TwilioEventCallback data)
    {
        await callService.OnAgentCallUpdateAsync(siteId, callId, data);
        return NoContent();
    }

    [Route("Contact")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> TwilioCallContactWebhook(int siteId, long callId, [FromForm] TwilioEventCallback data)
    {
        await callService.OnVisitorCallUpdateAsync(siteId, callId, data);
        return NoContent();
    }
    
    [Route("ContactGather")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> TwilioContactGatherWebhook(int siteId, long callId, [FromForm] TwilioGatherCallback data)
    {
        if(data.Digits == "1")
        {
            await callService.OnContactGatherAsync(siteId, callId, data);
        }
        return NoContent();
    }
    
    [Route("AgentGather")]
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> TwilioAgentGatherWebhook(int siteId, long callId, [FromForm] TwilioGatherCallback data)
    {
        if(data.Digits == "1")
        {
            await callService.OnAgentGatherAsync(siteId, callId, data);
        }
        return NoContent();
    }
}

public class TwilioEventCallback
{
    public string StatusCallbackEvent { get; set; }
    public string CallStatus { get; set; }
}

public class TwilioGatherCallback
{
    public string Digits { get; set; }
}