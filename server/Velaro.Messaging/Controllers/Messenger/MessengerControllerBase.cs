using System;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Configuration;
using Velaro.Messaging.Extensions;

namespace Velaro.Messaging.Controllers.Messenger
{
    [EnableCors(CorsPolicy.Messenger)]
    [ApiController]
    public class MessengerControllerBase : Controller
    {
        protected int SiteId => Request.GetSiteId().GetValueOrDefault();
        protected string DeploymentId => Request.GetDeploymentId();
        protected long? ContactId => Request.GetContactId();
        protected string Href => Request.GetHref();
        protected string Domain => new Uri(Href).Host;
    }
}