using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class UserStatusController(MessagingContext context, ClientHubSender clientHub) : ClientControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var status = await context.WorkspaceUsers
                .Where(x => x.Id == UserId)
                .Select(x => x.Status)
                .SingleOrDefaultAsync();

            if (string.IsNullOrEmpty(status))
            {
                status = UserStatus.Offline;
            }

            return Ok(new { status });
        }

        /// <summary>
        /// For users to set their own status.
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> PostAsync(SetStatusForm form)
        {
            var user = await context.WorkspaceUsers
                .FirstOrDefaultAsync(x => x.Id == UserId);

            if (user == null)
            {
                return NotFound();
            }

            user.Status = form.Status;
            context.AgentActivities.Add(new AgentActivity
            {
                AgentId = UserId,
                Name = "status_changed",
                Value = form.Status
            });
            await context.SaveChangesAsync();
            await clientHub.UserStatusUpdatedAsync(user);
            return NoContent();
        }

        /// <summary>
        /// For admins to set a user's status.
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        [HttpPost("admin")]
        public async Task<IActionResult> PostAdminAsync(AdminSetStatusForm form)
        {
            var user = await context.WorkspaceUsers
                .FirstOrDefaultAsync(x => x.Id == form.UserId);

            if (user == null)
            {
                return NotFound();
            }

            user.Status = form.Status;

            context.AgentActivities.Add(new AgentActivity
            {
                AgentId = UserId,
                Name = "status_changed",
                Value = form.Status
            });
            await context.SaveChangesAsync();
            await clientHub.UserStatusUpdatedAsync(user);
            return NoContent();
        }
    }

    public class SetStatusForm
    {
        public string Status { get; set; }
    }

    public class AdminSetStatusForm : SetStatusForm
    {
        public int UserId { get; set; }
    }
}