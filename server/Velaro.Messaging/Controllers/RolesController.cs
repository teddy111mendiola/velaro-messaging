using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class RolesController(MessagingContext context) : ClientControllerBase
{
    [HttpGet("List")]
    public async Task<ActionResult> GetListAsync()
    {
        var roles = await context.Roles
            .Where(x => x.SiteId == SiteId)
            .Select(x => new
            {
                x.Id,
                x.Name
            })
            .ToListAsync();

        return Ok(roles);
    }
    
    [HttpGet("Default")]
    public List<Role> GetDefault()
    {
        return new List<Role>
            {new AdminRole(), new ManagerRole(), new AgentRole(), new ViewerRole(), new BillingRole()};
    }
}