using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services.CRM.NetSuite;

namespace Velaro.Messaging.Controllers.CRMs
{
    public class NetSuiteAuthController(
        INetSuiteAuthService authService,
        INetSuiteRequestTokenService tokenService,
        MessagingContext context)
        : ClientControllerBase
    {
        [HttpGet("NetSuite/Auth/LoginUrl")]
        public async Task<IActionResult> GetLoginUrlAsync()
        {
            var tokenResult = await authService.GetRequestTokenAsync();
            var queryString = QueryString.Create("oauth_token", tokenResult.Token);
            await tokenService.PersistTokenSecretAsync(UserId, tokenResult.TokenSecret);

            return Ok(new
            {
                url = $"https://system.netsuite.com/app/login/secure/authorizetoken.nl" + queryString
            });
        }

        [HttpPost("/NetSuite/Auth/Callback")]
        public async Task<IActionResult> Callback(
            [FromQuery(Name = "oauth_token")] string token,
            [FromQuery(Name = "oauth_verifier")] string verifier,
            [FromQuery(Name = "company")] string company)
        {
            var tokenSecret = await tokenService.GetTokenSecretAsync(UserId);

            if (string.IsNullOrEmpty(tokenSecret))
            {
                throw new Exception("tokenSecret is null");
            }

            var tokenResult = await authService.GetAccessTokenAsync(
                company: company,
                token: token,
                tokenSecret: tokenSecret,
                verifier: verifier);

            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Company == company);

            if (config == null)
            {
                config = new NetSuiteConfig
                {
                    SiteId = SiteId,
                    Company = company,
                    DisplayName = company,
                    Token = tokenResult.Token,
                    TokenSecret = tokenResult.TokenSecret,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = User.Identity?.Name
                };

                context.NetSuiteConfigs.Add(config);
            }
            else
            {
                config.Token = tokenResult.Token;
                config.TokenSecret = tokenResult.TokenSecret;
                config.UpdatedAt = DateTimeOffset.UtcNow;
                config.UpdatedBy = User.Identity?.Name;
            }

            await context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("Netsuite/Auth/SaveCredentials")]
        public async Task<IActionResult> SaveCredentialsAsync(NetsuiteCredentialsViewModel viewModel)
        {
            var team = await context.Teams.FirstOrDefaultAsync(x => x.Id == viewModel.TeamId);

            NetSuiteConfig config;
            var existingConfig = await context.NetSuiteConfigs
                .FirstOrDefaultAsync(x => x.SiteId == SiteId && x.DisplayName == viewModel.DisplayName);

            if (existingConfig != null)
            {
                existingConfig.Company = viewModel.Company;
                existingConfig.Token = viewModel.Token;
                existingConfig.TokenSecret = viewModel.TokenSecret;
                existingConfig.RestletUrl = viewModel.RestletUrl;
                existingConfig.CreatedAt = DateTimeOffset.UtcNow;
                existingConfig.CreatedBy = User.Identity?.Name;
                existingConfig.Team = team;

                config = existingConfig;
            }
            else
            {
                config = new NetSuiteConfig
                {
                    SiteId = SiteId,
                    Company = viewModel.Company,
                    DisplayName = viewModel.DisplayName,
                    Token = viewModel.Token,
                    TokenSecret = viewModel.TokenSecret,
                    RestletUrl = viewModel.RestletUrl,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = User.Identity?.Name,
                    Team = team
                };
                await context.NetSuiteConfigs.AddAsync(config);
            }

            await context.SaveChangesAsync();
            return Ok(new { id = config.Id });


            // var record = _context.NetsuiteRecords.FirstOrDefault(x => x.Id == viewModel.Id);
            // record = NetsuiteRecordMapper.MapToRecord(viewModel, record);
            // if (record.Id == 0)
            // {
            //     _context.NetsuiteRecords.Add(record);
            // }
            // else
            // {
            //     _context.NetsuiteRecords.Update(record);
            // }
            //
            // await _context.SaveChangesAsync();
            // return Ok(NetsuiteRecordMapper.MapToViewModel(record));
        }

        [HttpPost("NetSuite/Auth/UpdateCredentials/{id}")]
        public async Task<IActionResult> UpdateCredentialsAsync(int id, [FromBody] NetsuiteUpdateCredentialsViewModel model)
        {
            var config = await context.NetSuiteConfigs.FirstOrDefaultAsync(x => x.Id == id);
            if (config == null)
            {
                return NotFound("NetSuite configuration not found.");
            }

            config.DisplayName = model.DisplayName;
            config.Company = model.Company;
            config.Token = model.Token;
            config.TokenSecret = model.TokenSecret;
            config.RestletUrl = model.RestletUrl;

            config.UpdatedAt = DateTimeOffset.UtcNow;
            config.UpdatedBy = User.Identity?.Name;

            await context.SaveChangesAsync();

            return Ok(new { message = "Credentials updated successfully." });
        }
    }
    public class NetsuiteCredentialsViewModel
    {
        public string SiteId { get; set; }
        public string DisplayName { get; set; }
        public string Company { get; set; }
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string RestletUrl { get; set; }
        public int TeamId { get; set; }
    }

    public class NetsuiteUpdateCredentialsViewModel
    {
        public string DisplayName { get; set; }
        public string Company { get; set; }
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string RestletUrl { get; set; }
        public int TeamId { get; set; }
    }
}
