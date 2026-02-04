using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers.Shopify
{
    [ApiController]
    [Route("Shopify/Auth")] 
    public class ShopifyAuthController(MessagingContext context) : ClientControllerBase
    {

        [HttpPost("SaveCredentials")]
        public async Task<IActionResult> SaveShopifyCredentialsAsync([FromBody] ShopifyCredentialsViewModel viewModel)
        {
            var existingConfig = await context.ShopifyConfigs
                .FirstOrDefaultAsync(x => x.Domain == viewModel.Domain);

            var normalizedDomain = NormalizeDomain(viewModel.Domain);

            ShopifyConfig config;
            if (existingConfig != null)
            {
                existingConfig.StoreName = viewModel.StoreName;
                existingConfig.AppClientID = viewModel.AppClientID;
                existingConfig.AppSecret = viewModel.AppSecret;
                existingConfig.Domain = normalizedDomain;
                existingConfig.UpdatedAt = DateTimeOffset.UtcNow;
                existingConfig.TeamId = viewModel.TeamId;
                config = existingConfig;
            }
            else
            {
                config = new ShopifyConfig
                {
                    StoreName = viewModel.StoreName,
                    AppClientID = viewModel.AppClientID,
                    AppSecret = viewModel.AppSecret,
                    Domain = normalizedDomain,
                    CreatedAt = DateTimeOffset.UtcNow,
                    TeamId = viewModel.TeamId,
                    SiteID = SiteId
                };
                await context.ShopifyConfigs.AddAsync(config);
            }

            await context.SaveChangesAsync();

            return Ok(new { id = config.Id, domain = config.Domain });
        }

        //[HttpGet("Begin/{configId}")]
        //public async Task<IActionResult> BeginAuthAsync(int configId)
        //{
        //    var config = await context.ShopifyConfigs.FindAsync(configId);
        //    if (config == null)
        //        return NotFound(new { error = "Shopify config not found" });

        //    //var redirectUri = $"{Request.Scheme}://{Request.Host}/api/Shopify/Auth/Callback";
        //    var redirectUri = $"https://8db32d56f374.ngrok-free.app/api/Shopify/Auth/Callback";
        //    var state = Guid.NewGuid().ToString("N");

        //    var scopes = string.Join(",","read_customers", "write_customers","read_orders", "write_orders", "read_products", 
        //        "write_products","read_discounts", "write_discounts","read_inventory", "write_inventory", "read_checkouts", 
        //        "write_checkouts","read_fulfillments", "write_fulfillments","read_draft_orders", "write_draft_orders","read_reports");

        //    var oauthUrl = $"https://{config.Domain}/admin/oauth/authorize" +
        //                   $"?client_id={config.AppClientID}" +
        //                   $"&scope={scopes}" +
        //                   $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
        //                   $"&state={state}";

        //    return Ok(new { authorizationUrl = oauthUrl });
        //}

        //[HttpGet("Callback")]
        //public async Task<IActionResult> OAuthCallback([FromQuery] string shop, [FromQuery] string code, [FromQuery] string state)
        //{
        //    if (string.IsNullOrEmpty(shop) || string.IsNullOrEmpty(code))
        //        return BadRequest(new { error = "Missing shop or code parameter" });

        //    var config = await context.ShopifyConfigs
        //        .FirstOrDefaultAsync(c => c.Domain == shop);

        //    if (config == null)
        //        return NotFound(new { error = "Config not found for shop", shop });

        //    using var client = new HttpClient();
        //    var requestData = new Dictionary<string, string>
        //    {
        //        ["client_id"] = config.AppClientID,
        //        ["client_secret"] = config.AppSecret,
        //        ["code"] = code
        //    };

        //    var response = await client.PostAsync(
        //        $"https://{shop}/admin/oauth/access_token",
        //        new FormUrlEncodedContent(requestData)
        //    );

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        var errorBody = await response.Content.ReadAsStringAsync();
        //        return StatusCode((int)response.StatusCode,
        //            new { error = "Failed to get access token", details = errorBody });
        //    }

        //    var json = await response.Content.ReadAsStringAsync();
        //    var tokenResponse = System.Text.Json.JsonSerializer.Deserialize<ShopifyAccessTokenResponse>(json);

        //    config.AdminAccessToken = tokenResponse.AccessToken;
        //    config.UpdatedAt = DateTimeOffset.UtcNow;
        //    await context.SaveChangesAsync();

        //    var aa = Request.Host;
        //    //var redirectUri = $"{Request.Scheme}://{Request.Host}/api/Shopify/Auth/Callback";
        //    var frontendUrl = $"https://localhost:9000/integrations/shopify/shopifycreate?shop={shop}";
        //    return Redirect(frontendUrl);
        //}

        private string NormalizeDomain(string domain)
        {
            if (string.IsNullOrWhiteSpace(domain)) return null;

            domain = domain.Trim().ToLowerInvariant();

            if (domain.StartsWith("https://"))
                domain = domain.Substring(8);
            else if (domain.StartsWith("http://"))
                domain = domain.Substring(7);

            if (!domain.EndsWith(".myshopify.com"))
                domain += ".myshopify.com";

            return domain;
        }

        public class ShopifyAccessTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("scope")]
            public string Scope { get; set; }
        }
    }

    public class ShopifyCredentialsViewModel
    {
        public string StoreName { get; set; }
        public string AppClientID { get; set; }
        public string AppSecret { get; set; }
        public string Domain { get; set; }
        public int? TeamId { get; set; }
    }
}
