using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers;


[Route("[controller]")]
public class SubscriptionController(MessagingContext context) : ClientControllerBase
{
    private static readonly ILoggingService LoggingService = new LoggingService<SubscriptionController>();

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        var subscription = await context.Subscriptions
            .Where(x => x.SiteId == SiteId)
            .FirstOrDefaultAsync();

        if (subscription == null)
        {
            LoggingService.Error($"Subscription not found for site {SiteId}");
            return NotFound();
        }

        return Ok(subscription); 
    }
}
