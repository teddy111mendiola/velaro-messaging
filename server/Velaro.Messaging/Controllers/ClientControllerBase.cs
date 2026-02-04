using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Extensions;

namespace Velaro.Messaging.Controllers
{
    [Authorize]
    [ApiController]
    [Produces("application/json")]
    public class ClientControllerBase : ControllerBase
    {
        protected int SiteId => HttpContext.Request.GetClientSiteId().GetValueOrThrow();

        protected int UserId
        {
            get
            {
                // this will eventually be stored on the user's session
                var context = (MessagingContext)HttpContext.RequestServices.GetService(typeof(MessagingContext));
                var user = context.WorkspaceUsers.First(x => x.Email == User.Identity.Name);
                return user.Id;
            }
        }
    }
}