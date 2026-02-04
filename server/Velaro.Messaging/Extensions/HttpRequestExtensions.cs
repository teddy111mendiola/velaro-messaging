using Microsoft.AspNetCore.Http;

namespace Velaro.Messaging.Extensions;

public static class HttpRequestExtensions
{
    //agent side
    public static int? GetClientSiteId(this HttpRequest request)
    {
        request.Headers.TryGetValue("siteid", out var siteId);
        if (string.IsNullOrEmpty(siteId))
        {
            return null;
        }
        return int.Parse(siteId);
    }
    
    //contact side
    public static int? GetSiteId(this HttpRequest request)
    {
        request.Headers.TryGetValue("vmsg-siteId", out var siteId);
        if (string.IsNullOrEmpty(siteId))
        {
            return null;
        }
        return int.Parse(siteId);
    }
    
    public static string GetDeploymentId(this HttpRequest request)
    {
        request.Headers.TryGetValue("vmsg-deploymentId", out var deploymentId);
        return deploymentId;
    }
    
    public static long? GetContactId(this HttpRequest request)
    {
        request.Headers.TryGetValue("vmsg-contact", out var contactId);
        if (string.IsNullOrEmpty(contactId))
        {
            return null;
        }
        return long.Parse(contactId);
    }
    
    public static string GetHref(this HttpRequest request)
    {
        request.Headers.TryGetValue("vmsg-href", out var href);
        return href;
    }
}