using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers.Channels
{
    public class WhatsAppAuthController(MessagingContext context, IWhatsAppApi whatsAppApi) : ClientControllerBase
    {
        // [HttpGet("NetSuite/Auth/LoginUrl")]
        // public async Task<IActionResult> GetLoginUrlAsync()
        // {
        //     var tokenResult = await _authService.GetRequestTokenAsync();
        //     var queryString = QueryString.Create("oauth_token", tokenResult.Token);
        //     await _tokenService.PersistTokenSecretAsync(UserId, tokenResult.TokenSecret);
        //
        //     return Ok(new
        //     {
        //         url = $"https://system.netsuite.com/app/login/secure/authorizetoken.nl" + queryString
        //     });
        // }
        //
        // [HttpPost("/NetSuite/Auth/Callback")]
        // public async Task<IActionResult> Callback(
        //     [FromQuery(Name = "oauth_token")] string token,
        //     [FromQuery(Name = "oauth_verifier")] string verifier,
        //     [FromQuery(Name = "company")] string company)
        // {
        //     var tokenSecret = await _tokenService.GetTokenSecretAsync(UserId);
        //
        //     if (string.IsNullOrEmpty(tokenSecret))
        //     {
        //         throw new Exception("tokenSecret is null");
        //     }
        //
        //     var tokenResult = await _authService.GetAccessTokenAsync(
        //         company: company,
        //         token: token,
        //         tokenSecret: tokenSecret,
        //         verifier: verifier);
        //
        //     var config = await _context.NetSuiteConfigs
        //         .Where(x => x.TenantId == TenantId)
        //         .SingleOrDefaultAsync(x => x.Company == company);
        //
        //     if (config == null)
        //     {
        //         config = new NetSuiteConfig
        //         {
        //             TenantId = TenantId,
        //             Company = company,
        //             DisplayName = company,
        //             Token = tokenResult.Token,
        //             TokenSecret = tokenResult.TokenSecret,
        //             CreatedAt = DateTimeOffset.UtcNow,
        //             CreatedBy = User.Identity?.Name
        //         };
        //
        //         _context.NetSuiteConfigs.Add(config);
        //     }
        //     else
        //     {
        //         config.Token = tokenResult.Token;
        //         config.TokenSecret = tokenResult.TokenSecret;
        //         config.UpdatedAt = DateTimeOffset.UtcNow;
        //         config.UpdatedBy = User.Identity?.Name;
        //     }
        //
        //     await _context.SaveChangesAsync();
        //
        //     return NoContent();
        // }
        
        [HttpPost("WhatsApp/Auth/SaveCredentials")]
        public async Task<IActionResult> SaveCredentialsAsync(WhatsAppCredentialsViewModel viewModel)
        {
            var config = new WhatsAppIntegration
            {
                SiteId = SiteId, 
                PageId = viewModel.PageId,
                PageName = viewModel.PageName,
                AccessToken = viewModel.AccessToken,
                TeamId = viewModel.TeamId
            };
            await context.WhatsAppIntegrations.AddAsync(config);
            await context.SaveChangesAsync();
            return Ok();
        }
        
        [HttpPost("WhatsApp/Auth/GetBusinessId/")]
        public async Task<IActionResult> GetBusinessIdAsync(WhatsAppCredentialsViewModel model)
        {
            var resp = await whatsAppApi.CreateWhatsAppConnection(model.AccessToken, SiteId, model.TeamId, model.PageName);
            return Ok(resp);
        }
        
        [HttpGet("WhatsApp/Auth/GetAppSettings/")]
        public async Task<IActionResult> GetAppSettingsAsync()
        {
            var resp = new WhatsAppAppSettingsViewModel
            {
                AppId = AppSettings.WhatsAppId,
                ConfigId = AppSettings.WhatsAppConfigId
            };
            return Ok(resp);
        }
    }
    public class WhatsAppCredentialsViewModel
    {
        public int TeamId { get; set; }
        public string PageId { get; set; }
        public string PageName { get; set; }
        public string AccessToken { get; set; }
        public bool Deleted { get; set; }
        public string DeletedBy { get; set; }
    }

    public class WhatsAppAppSettingsViewModel
    {
        public string AppId { get; set; }
        public string ConfigId { get; set; }
    }
}
