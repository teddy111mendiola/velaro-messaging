using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("Messenger/Invitation")]
    public class MessengerInvitationController(
        InvitationService invitationService,
        InvitationInteractionService invitationInteractionService,
        ContactService contactService)
        : MessengerControllerBase
    {
        private readonly LoggingService<MessengerInvitationController> _logger = new();

        [HttpGet]
        public async Task<IActionResult> GetPassedInvitation()
        {
            try
            {
                var contact = await contactService.GetByIdAsync(SiteId, ContactId);
                if (contact == null)
                {
                    return NoContent();
                }

                var passedInvite = await invitationService.GetPassedInvitationAsync(SiteId, contact);

                if (passedInvite == null)
                {
                    return NoContent();
                }

                return Ok(passedInvite);
            }
            catch (Exception ex)
            {
                _logger.Exception(new Exception("Failed to get invitation for contact", ex));
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("interact")]
        public async Task<IActionResult> InvitationInteraction([FromBody] InvitationInteractionForm form)
        {
            if (!ContactId.HasValue)
            {
                throw new Exception("Missing contact id when interacting with invitation");
            }

            await invitationInteractionService.AddInvitationInteractionAsync(SiteId, form.InvitationId, ContactId.Value,
                form.InteractionType);
            return NoContent();
        }


        public class InvitationInteractionForm
        {
            public long InvitationId { get; set; }
            public string InteractionType { get; set; }
        }
    }
}