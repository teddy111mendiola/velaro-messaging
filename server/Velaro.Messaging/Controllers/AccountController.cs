using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class AccountController(MessagingContext context) : ClientControllerBase
    {

        [AllowAnonymous]
        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userExists = await context.WorkspaceUsers.AnyAsync(x => x.Email == model.Email);

            if (userExists)
            {
                ModelState.AddModelError("Email", "Email is already in use.");
                return BadRequest(ModelState);
            }
            
            var user = new WorkspaceUser
            {
                Email = model.Email
            };

            await context.WorkspaceUsers.AddAsync(user);
            await context.SaveChangesAsync();

            // If we got this far, something failed.
            return Ok();
        }
    }
}
