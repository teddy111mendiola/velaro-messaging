using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public class SubscriptionService(MessagingContext context)
{
    private static readonly ILoggingService LoggingService = new LoggingService<SubscriptionService>();
    
    public async Task<Subscription> GetSubscriptionAsync(int siteId)
    {
        var subscription = await context.Subscriptions
            .Where(x => x.SiteId == siteId)
            .FirstOrDefaultAsync();

        if (subscription == null)
        {
            LoggingService.Error($"Subscription not found for site {siteId}");
            throw new Exception("Subscription not found");
        }

        return subscription; 
    }
}