using System;
using Microsoft.AspNetCore.Http;
using Velaro.Messaging.Extensions;

namespace Velaro.Messaging.Utilities.Models;

public class HttpRequestData
{
    public HttpRequestData(IHttpContextAccessor httpContextAccessor)
    {
        if (httpContextAccessor?.HttpContext == null)
        {
            return;
        }

        var request = httpContextAccessor.HttpContext.Request;
        SiteId = request.GetSiteId() ??
                 request.GetClientSiteId();
        DeploymentId = request.GetDeploymentId();
        ContactId = request.GetContactId();
        Href = request.GetHref();
        if (!string.IsNullOrEmpty(Href))
        {
            Domain = new Uri(Href).Host;
        }
    }

    public int? SiteId { get; set; }
    public string DeploymentId { get; set; }
    public long? ContactId { get; set; }
    public string Href { get; set; }
    public string Domain { get; set; }
}