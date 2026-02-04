using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Cache;

public class SubscriptionCache(IServiceScopeFactory serviceScopeFactory)
{
    private readonly Dictionary<int, Subscription> _cache = new();


    public void Add(Subscription subscription)
    {
        _cache[subscription.SiteId] = subscription;
    }
    
    public Subscription Get(int siteId)
    {
        if (_cache.TryGetValue(siteId, out var subscription)) return subscription;

        using var scope = serviceScopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

        subscription = context.Subscriptions.FirstOrDefault(x => x.SiteId == siteId);
        _cache[siteId] = subscription;

        return subscription;
    }

    public void InvalidateCache(int siteId)
    {
        _cache.Remove(siteId);
    }
    
}