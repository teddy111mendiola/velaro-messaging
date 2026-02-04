using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerWidgetsController(MessagingContext context, ConfigContext configContext)
        : MessengerControllerBase
    {
        [HttpGet("Messenger/Widgets/{deploymentId}")]
        public async Task<IActionResult> GetWidgetsAsync(string deploymentId)
        {
            var deployment = await context.Deployments
                .Where(x => x.DeploymentId == deploymentId)
                .FirstOrDefaultAsync();

            if (deployment == null)
            {
                throw new Exception($"There are no deployments associated with the deploymentId {deploymentId}");
            }

            var teamId = deployment.TeamId;

            var recentConversations = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.ContactId == ContactId)
                .Where(x => x.Source == ConversationSource.Web)
                .Where(x => x.Status == ConversationStatus.Open)
                .OrderByDescending(x => x.Id)
                .Take(10)
                .Select(x => new { x.Id, x.LastMessageText, x.LastMessageTimestamp, x.Source, x.ContactStatus })
                .ToListAsync();
            var channels = new List<string>();

            if (context.WhatsAppIntegrations
                .Any(x => x.TeamId == teamId))
            {
                channels.Add("WhatsApp");
            }

            if (context.TwilioIntegrations
                .Any(x => x.TeamId == teamId))
            {
                channels.Add("SMS");
            }

            if (context.FacebookIntegrations
                .Any(x => x.Team.Id == teamId))
            {
                channels.Add("Facebook");
            }

            return Ok(new
            {
                recentConversations,
                channels
            });
        }
    }
}