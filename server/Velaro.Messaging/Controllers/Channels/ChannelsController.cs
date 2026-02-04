using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers.Channels
{
    [Route("Channels")]
    public class ChannelsController(ReadOnlyMessagingContext readOnlyContext) : ClientControllerBase
    {
        [HttpGet("/{teamId:int}")]
        public async Task<IActionResult> GetChannelsForTeam(int teamId)
        {
            var channels = new List<string>();

            if (readOnlyContext.WhatsAppIntegrations
                .Any(x => x.TeamId == teamId))
            {
                channels.Add("WhatsApp");
            }

            if (readOnlyContext.TwilioIntegrations
                .Any(x => x.TeamId == teamId))
            {
                channels.Add("SMS");
            }

            if (readOnlyContext.FacebookIntegrations
                .Any(x => x.Team.Id == teamId))
            {
                channels.Add("Facebook");
            } 
            return Ok(channels);
        }
        
        [HttpGet("")]
        public async Task<IActionResult> GetChannelsForSite()
        {
            var channels = new List<string>();

            if (readOnlyContext.WhatsAppIntegrations
                .Any(x => x.SiteId == SiteId))
            {
                channels.Add("WhatsApp");
            }

            if (readOnlyContext.TwilioIntegrations
                .Any(x => x.SiteId == SiteId))
            {
                channels.Add("SMS");
            }

            if (readOnlyContext.FacebookIntegrations
                .Any(x => x.SiteId == SiteId))
            {
                channels.Add("Facebook");
            } 
            return Ok(channels);
        }
    }
}