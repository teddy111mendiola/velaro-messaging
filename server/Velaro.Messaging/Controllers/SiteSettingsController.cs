using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class SiteSettingsController(
        ISiteSettingsService siteSettingsService,
        DataDisclosureOptOutService disclosureOptOutService) : ClientControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var siteSettings = await siteSettingsService.GetAsync(SiteId);
            var optOut = await disclosureOptOutService.GetAsync(SiteId);
            var disclosure = optOut != null && optOut.DataDisclosureOptOutEnabled; 
            return Ok(new SiteSettingsViewModel(siteSettings, disclosure));
        }
        
        [HttpPost]
        public async Task<IActionResult> UpdateAsync(SiteSettingsViewModel viewModel)
        {
            await siteSettingsService.UpdateAsync(viewModel);
            var optOut = await disclosureOptOutService.GetAsync(SiteId);
            
            // Check for no previous disclosure entries or disclosure value change
            if (optOut == null || optOut.DataDisclosureOptOutEnabled != viewModel.DataDisclosureOptOut)
            {
                // Name Null Check
                var name = User.Identity?.Name;
                if (name == null)
                {
                    throw new Exception("User.Identity.Name is null");
                }
                
                // Updating DisclosureOptOut
                var newOptOut = new DataDisclosureOptOut()
                {
                    SiteId = SiteId,
                    UserName = name,
                    DataDisclosureOptOutEnabled = viewModel.DataDisclosureOptOut,
                    Date = DateTimeOffset.Now
                };
                await disclosureOptOutService.AddAsync(newOptOut);
            }
            

            return Ok("Site settings updated successfully.");
        }
    }
}