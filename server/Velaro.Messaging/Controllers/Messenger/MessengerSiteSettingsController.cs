using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("Messenger/SiteSettings")]
    public class MessengerSiteSettingsController(DataDisclosureOptOutService service, ISiteSettingsService settings)
        : MessengerControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetSiteSettings()
        {
            var siteSettings = await settings.GetAsync(SiteId);
            var dataDisclosure = await service.GetAsync(SiteId);
            var disclosure = dataDisclosure != null && dataDisclosure.DataDisclosureOptOutEnabled; 
            return Ok(new SiteSettingsViewModel(siteSettings, disclosure));
        }
        
        [HttpGet("DataDisclosureOptOut")]
        public async Task<IActionResult> GetDataDisclosureOptOutAsync()
        {
            var dataDisclosureOptOut = await service.GetAsync(SiteId);
            var disclosure = dataDisclosureOptOut != null && dataDisclosureOptOut.DataDisclosureOptOutEnabled; 
            return Ok(disclosure);
        }
        
        [HttpGet("Sentiment")]
        public async Task<IActionResult> GetSentimentAgentsAsync()
        {
            var siteSettings = await settings.GetAsync(SiteId);
            var sentimentResults = new SentimentViewModel
            {
                AgentSentimentEnabled = siteSettings.EnableContactSentimentAgents,
                BotSentimentEnabled = siteSettings.EnableContactSentimentBots
            };
            return Ok(sentimentResults);
        }

        public class SentimentViewModel
        {
            public bool AgentSentimentEnabled { get; set; }
            public bool BotSentimentEnabled { get; set; }
        }
        
        
    }
}