using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared.Models.Automation;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    /// <summary>
    /// Receives webhook requests from Automation for currently running jobs
    /// </summary>
    ///
    [Route("[controller]")]
    public class AutomationWebhookController(
        MessagingContext context,
        Lazy<WebAutomationService> webAutomationService,
        Lazy<WhatsAppAutomationService> whatsAppAutomationService,
        Lazy<IvrAutomationService> ivrAutomationService)
        : Controller
    {
        private readonly ILoggingService _logger = new LoggingService<ConversationsController>();

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] JobUpdate update)
        {
            _logger.Info("automation webhook", new Dictionary<object, object>
            {
                { "jobId", update.JobId },
                { "status", update.Status },
                { "message", update.Messages?.FirstOrDefault() },
                { "error", update.Error },
            });

            var conversation = context.Conversations
                .Include(x => x.AutomationJob.Bot)
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .Include(x => x.Attributes)
                .FirstOrDefault(x => x.AutomationJob.Id == update.JobId);

            if (conversation == null)
            {
                return BadRequest();
            }

            try
            {
                switch (conversation.Source)
                {
                    case ConversationSource.Web:
                        await webAutomationService.Value.ProcessJobUpdateAsync(conversation, update);
                        break;
                    case ConversationSource.WhatsApp:
                        await whatsAppAutomationService.Value.ProcessJobUpdateAsync(conversation, update);
                        break;
                    case ConversationSource.TwilioIvr:
                        await ivrAutomationService.Value.ProcessJobUpdateAsync(conversation, update);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception e)
            {
                throw new Exception("Failed to process job update in AutomationWebhookController", e);
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Failed to save job update in AutomationWebhookController", e);
            }

            return Content("Done");
        }
    }
}