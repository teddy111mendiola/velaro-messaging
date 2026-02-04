using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Accela;

namespace Velaro.Messaging.Controllers.AccelaCivic
{
    [ApiController]
    public class AccelaCivicAuthController(MessagingContext context) : ClientControllerBase
    {

        [HttpPost("Accela/Auth/SaveCredentials")]
        public async Task<IActionResult> SaveAccelaCredentialsAsync(AccelaCredentialsViewModel viewModel)
        {
            var team = await context.Teams.FirstOrDefaultAsync(x => x.Id == viewModel.TeamId);

            var existingConfig = await context.AccelaCivicConfigs
                .FirstOrDefaultAsync(x => x.SiteId == SiteId && x.ClientId == viewModel.ClientId);

            if (existingConfig != null)
            {
                existingConfig.ClientId = viewModel.ClientId;
                existingConfig.ClientSecret = viewModel.ClientSecret;
                existingConfig.AgencyName = viewModel.AgencyName;
                existingConfig.AccelaBaseUrl = viewModel.AccelaBaseUrl;
                existingConfig.CreatedAt = DateTime.UtcNow;
                existingConfig.TeamId = viewModel.TeamId;
                existingConfig.EmailAddress = viewModel.EmailAddress;
                existingConfig.Scope = viewModel.Scope;
            }
            else
            {
                var newConfig = new AccelaCivicConfig
                {
                    SiteId = SiteId,
                    ClientId = viewModel.ClientId,
                    ClientSecret = viewModel.ClientSecret,
                    AgencyName = viewModel.AgencyName,
                    AccelaBaseUrl = viewModel.AccelaBaseUrl,
                    CreatedAt = DateTime.UtcNow,
                    TeamId = viewModel.TeamId,
                    EmailAddress = viewModel.EmailAddress,
                    Scope = viewModel.Scope
                };
                await context.AccelaCivicConfigs.AddAsync(newConfig);
            }

            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("Accela/Auth/ExchangeCode")]
        public async Task<IActionResult> ExchangeCode([FromBody] AccelaExchangeRequest request)
        {
            var config = await context.AccelaCivicConfigs
                .FirstOrDefaultAsync(x => x.SiteId == SiteId && x.ClientId == request.ClientId);

            if (config == null)
                return NotFound("Config not found.");

            var tokenUrl = "https://auth.accela.com/oauth2/token";

            var form = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("code", request.Code),
                new KeyValuePair<string, string>("client_id", config.ClientId),
                new KeyValuePair<string, string>("client_secret", config.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", "https://localhost:9000/integrations/accela-civic/AccelaCallbackBridge") //change to https://vadmin.velaro.com/integrations when in prod
            });

            using var http = new HttpClient();
            var response = await http.PostAsync(tokenUrl, form);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return StatusCode((int)response.StatusCode, $"Token error: {json}");
            }

            var token = JsonConvert.DeserializeObject<AccelaCivicTokenResponse>(json);

            if (token == null || string.IsNullOrEmpty(token.AccessToken))
                return StatusCode(500, "Invalid token response.");

            var now = DateTime.UtcNow;

            config.AccessToken = token.AccessToken;
            config.RefreshToken = token.RefreshToken;
            config.UpdatedAt = now;
            config.TokenExpireAt = now.AddSeconds(token.ExpiresIn > 0 ? token.ExpiresIn : 900);
            config.RefreshTokenExpireAt = now.AddHours(8);

            await context.SaveChangesAsync();


            return Ok(new { id = config.Id });
        }

        [HttpPost("Accela/Auth/UpdateEmail/{id}")]
        public async Task<IActionResult> UpdateEmailAsync(int id, [FromBody] AccelaUpdateEmailViewModel model)
        {
            var config = await context.AccelaCivicConfigs.FirstOrDefaultAsync(x => x.Id == id);
            if (config == null)
            {
                return NotFound("Accela configuration not found.");
            }

            config.EmailAddress = model.EmailAddress;
            config.UpdatedAt = DateTimeOffset.UtcNow;
            //config.UpdatedBy = User.Identity?.Name;

            await context.SaveChangesAsync();

            return Ok(new { message = "Email address updated successfully." });
        }

    }


    public class AccelaExchangeRequest
    {
        public string Code { get; set; }
        public string State { get; set; }
        public string ClientId { get; set; }
    }

    public class AccelaUpdateEmailViewModel
    {
        public string EmailAddress { get; set; }
    }

    public class AccelaCredentialsViewModel
    {
        public int TeamId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string AgencyName { get; set; }
        public string AccelaBaseUrl { get; set; }
        public string EmailAddress { get; set; }
        public string AccessToken { get; set; }
        public string RefreshAccessToken { get; set; }
        public string Scope { get; set; }

    }

}