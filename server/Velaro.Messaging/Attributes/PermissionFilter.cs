using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Attributes;

public class PermissionFilter(string[] permissions, MessagingContext context) : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context1)
    {
        var userId = GetUserId(context1);
        
        if(userId == null)
        {
            context1.Result = new UnauthorizedResult();
            return;
        }
        
        var user = context.WorkspaceUsers.First(x => x.Id == userId);
        var roles = user.Roles;
        
        if(roles.Contains("Administrator"))
        {
            return;
        }
        
        var allDefaultRoles = new List<string>{"Administrator", "Manager", "Agent", "Viewer", "Billing"};
        
        var userDefaultRoles = allDefaultRoles.Where(x => roles.Contains(x)).ToList();

        if (userDefaultRoles.Any())
        {
            var permissions1 = new List<string>();

            if (userDefaultRoles.Contains("Manager"))
            {
                permissions1.AddRange(ManagerRole.Permissions);
            }

            if (userDefaultRoles.Contains("Agent"))
            {
                permissions1.AddRange(AgentRole.Permissions);
            }

            if (userDefaultRoles.Contains("Viewer"))
            {
                permissions1.AddRange(ViewerRole.Permissions);
            }

            if (userDefaultRoles.Contains("Billing"))
            {
                permissions1.AddRange(BillingRole.Permissions);
            }

            if (permissions1.Any(x => permissions.Contains(x)))
            {
                return;
            }
        }
        
        var customRoles = context.Roles.Where(x => x.SiteId == user.SiteId && roles.Contains(x.Name)).ToList();
        
        if(customRoles.Any())
        {
            var permissions1 = customRoles.SelectMany(x => x.Permissions).ToList();
            
            if(permissions1.Any(x => permissions.Contains(x)))
            {
                return;
            }
        }
        
        context1.Result = new UnauthorizedResult();

    }
    
    private int? GetUserId(AuthorizationFilterContext context1)
    {
        var email = context1.HttpContext.User.Identity.Name;
        var user = context.WorkspaceUsers.First(x => x.Email == email);
        return user.Id;
    }
        
}