using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Calls;
using Velaro.Shared.Services;
using Velaro.Shared.Utilities;

namespace Velaro.Messaging.Controllers.Messenger;

[Route("Messenger/Calls")]
public class MessengerCallsController(CallService callService, DeploymentService deploymentService, MessagingContext context) : MessengerControllerBase
{
    private static readonly ILoggingService Logger = new LoggingService<MessengerCallsController>();
    [HttpPost]
    public async Task<IActionResult> CreateCallAsync([FromBody] CreateCallForm form)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(form);

            var blockPersonalEmails = context.SiteSettings
                .Where(x => x.SiteId == SiteId)
                .Select(x => x.BlockPersonalEmails)
                .FirstOrDefault();

            //if the survey has email as part of extracted data, verify the email isn't part of the blocked emails
            if (blockPersonalEmails && form.SurveySubmissionForm.ExtractedData.TryGetValue("email", out var email))
            {
                if (BlockedEmailDomains.IsBlocked(email))
                {
                    return BadRequest(new
                    {
                        errorCode = "email_blocked",
                        message = "The provided email address is not allowed."
                    });
                }
            }
            var phoneNumber = form.PhoneNumber;

            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return BadRequest("Phone number not provided");
            }

            var team = await deploymentService.GetTeamFromDeploymentIdAsync(SiteId, form.DeploymentId);

            var model = new CreateConversationModel
            {
                SiteId = SiteId,
                TeamId = team.Id,
                ContactId = ContactId,
                PhoneNumber = phoneNumber,
                Survey = form.SurveySubmissionForm
            };

            var (contactId, conversationBaseId) = await callService.StartAsync(model);

            return Ok(new
            {
                ContactId = contactId,
                ConversationBaseId = conversationBaseId,
            });
        }
        catch (Exception e)
        {
            Logger.Exception(e);
            return StatusCode(500, "An error occurred while creating the call.");
        }

    }



    public class CreateCallForm
    {
        public string DeploymentId { get; set; }
        public string PhoneNumber { get; set; }
        public SurveySubmissionForm SurveySubmissionForm { get; set; }
    }
}