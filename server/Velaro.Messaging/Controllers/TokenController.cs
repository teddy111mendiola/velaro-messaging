using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    public class TokenController(
        IHttpClientFactory httpClientFactory,
        MessagingContext context,
        ConfigContext configContext)
        : Controller
    {
        private static readonly ILoggingService Logger = new LoggingService<TokenController>();

        [HttpPost]
        [Route("Token")]
        public async Task<ActionResult> ExchangeTokenAsync([FromBody]ExchangeTokenModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var httpClient = httpClientFactory.CreateClient();

                var json = JsonConvert.SerializeObject(new
                {
                    SecretKey = AppSettings.AuthServerSecret,
                    model.TemporaryToken
                });

                var url = $"{AppSettings.AuthServerUrl}/identity/exchange";
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    Logger.Error(responseContent);
                    return BadRequest("token exchange failed");
                }

                var tokenJson = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<ExchangeTokenResponse>(tokenJson);
                var v10profile = data.Profile;
                var legacyToken = data.LegacyToken;

                var workspaceUser = await GetOrProvisionTenantUserAsync(v10profile);

                if (workspaceUser == null)
                {
                    return Unauthorized("Workspace user not found");
                }

                var v10Subscription = await configContext.Subscriptions.FirstOrDefaultAsync(x => x.SiteId == v10profile.SiteId);
                if (v10Subscription == null)
                {
                    throw new Exception($"No subscription exists for site id: {v10profile.SiteId}");
                }
                
                if (!v10Subscription.IsActive())
                {
                    return Unauthorized("Subscription has expired. Please contact support.");
                }
                
                var expires = DateTime.UtcNow.AddHours(1);
                var token = JwtService.CreateToken(v10profile.UserName, expires);

                var outputModel = new
                {
                    expires,
                    profile = new
                    {
                        workspaceUser.Id,
                        Name = workspaceUser.DisplayName,
                        workspaceUser.Picture,
                        v10profile.SiteId
                    },
                    legacyToken,
                    token = new {token, expires}
                };

                return Ok(outputModel);
            }
            catch (Exception e)
            {
                Logger.Exception(e);
                throw;
            }

        }

        private async Task<WorkspaceUser> GetOrProvisionTenantUserAsync(IdentityUserData profile)
        {
            var site = await configContext.Sites.SingleOrDefaultAsync(x => x.SiteId == profile.SiteId);

            if (site == null)
            {
                throw new Exception($"No site exists for site id: {profile.SiteId}");
            }

            var workspaceUser = await context.WorkspaceUsers
                .Where(x=>x.SiteId == profile.SiteId && !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.Email == profile.UserName);
            
            return workspaceUser;
        }
    }

    public class ExchangeTokenResponse
    {
        public IdentityUserData Profile { get; set; }
        public LegacyTokenModel LegacyToken { get; set; }
    }

    public class LegacyTokenModel
    {
        public string Token { get; set; }
        public DateTime Expires { get; set; }
    }

    public class IdentityUserData
    {
        public int UserId { get; set; }
        public int SiteId { get; set; }
        public string UserName { get; set; }
        public string Picture { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class ExchangeTokenModel
    {
        [Required]
        public string TemporaryToken { get; set; }
    }
}
