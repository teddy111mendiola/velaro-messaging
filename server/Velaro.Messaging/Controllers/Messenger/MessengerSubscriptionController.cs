using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger;

[Route("Messenger/Subscription")]
public class MessengerSubscriptionController(SubscriptionService subscriptionService) : MessengerControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        try
        {
            var subscription = await subscriptionService.GetSubscriptionAsync(SiteId);
            return Ok(subscription);
        }
        catch (Exception e)
        {
            return BadRequest("Failed to get subscription");
        }
    }
}