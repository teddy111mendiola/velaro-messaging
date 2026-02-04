using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels.Invitations;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class InvitationsController(InvitationService invitationService) : ClientControllerBase
    {
        private static readonly ILoggingService Logger = new LoggingService<InvitationsController>();

        [HttpGet("list")]
        public async Task<IActionResult> GetInvitationsAsync()
        {
            try
            {
                var invitations = await invitationService.GetForSiteAsync(SiteId);
                var viewModels = invitations.Select(x => x.ToViewModel()).ToList();
                return Ok(viewModels);
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return StatusCode(500, "An error occurred while retrieving invitations.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpsertInvitationAsync([FromBody] InvitationViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var invitation = viewModel.ToModel();
                invitation = await invitationService.UpsertAsync(invitation);
                return Ok(invitation.ToViewModel());
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return StatusCode(500, "An error occurred while creating the invitation.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvitationAsync(int id)
        {
            try
            {
                await invitationService.DeleteAsync(SiteId, id);
                return StatusCode(204);
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                return StatusCode(500, "An error occurred while deleting the invitation.");
            }
        }
    }
}