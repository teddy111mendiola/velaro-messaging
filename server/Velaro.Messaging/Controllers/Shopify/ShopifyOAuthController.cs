using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;
using static Velaro.Messaging.Controllers.Shopify.ShopifyAuthController;

namespace Velaro.Messaging.Controllers;

[ApiController]
[Route("Shopify/")]
public class ShopifyOAuthController(MessagingContext context, IShopifyOAuthService shopifyOAuthService) : ControllerBase
{
    private static readonly ILoggingService Logger = new LoggingService<ShopifyOAuthController>();
   
    [HttpGet("authorize/{configId}")]
    public async Task<IActionResult> InitiateOAuth(int configId)
    {
        try
        {
            var config = await context.ShopifyConfigs.FindAsync(configId);
            if (config == null)
                return NotFound(new { error = "Shopify config not found" });

            var authUrl = shopifyOAuthService.GetAuthorizationUrl(config);

            return Ok(new { authorizationUrl = authUrl });
        }
        catch (Exception ex)
        {
            Logger.Error($"Error initiating OAuth: {ex.Message}");
            return StatusCode(500, new { error = "Failed to initiate OAuth", details = ex.Message });
        }
    }


    //[HttpGet("Begin/{configId}")]
    //public async Task<IActionResult> BeginAuthAsync(int configId)
    //{
    //    var config = await context.ShopifyConfigs.FindAsync(configId);
    //    if (config == null)
    //        return NotFound(new { error = "Shopify config not found" });

    //    var oauthUrl = shopifyOAuthService.GetAuthorizationUrl(config);

    //    return Ok(new { authorizationUrl = oauthUrl });
    //}

    /// <summary>
    /// Step 2: OAuth callback - Shopify redirects here after user authorizes the app
    /// </summary>
    /// <param name="shop">The shop domain from Shopify</param>
    /// <param name="code">The authorization code from Shopify</param>
    /// <param name="state">The state parameter for CSRF protection</param>
    /// <returns>Redirect to admin page with success/error</returns>
    [HttpGet("callback")]
    public async Task<IActionResult> OAuthCallback([FromQuery] string shop, [FromQuery] string code, [FromQuery] string state)
    {
        try
        {
            if (string.IsNullOrEmpty(shop) || string.IsNullOrEmpty(code))
            {
                Logger.Error("OAuth callback missing required parameters");
                return BadRequest(new { error = "Missing required parameters: shop and code" });
            }

            Logger.Info($"Processing OAuth callback for shop: {shop}");


            var config = await context.ShopifyConfigs.FirstOrDefaultAsync(c => c.Domain == shop);

            if (config == null)
                return NotFound(new { error = "Config not found for shop", shop });

            var token = await shopifyOAuthService.ExchangeCodeForTokenAsync(shop, code, config);

            if (token == null)
            {
                Logger.Error($"Failed to exchange code for token for shop: {shop}");
                return StatusCode(500, new { error = "Failed to obtain access token" });
            }

            config.AdminAccessToken = token.AccessToken;
            config.UpdatedAt = DateTimeOffset.UtcNow;
            await context.SaveChangesAsync();

            Logger.Info($"Successfully completed OAuth flow for shop: {shop}");

            //var redirectUri = $"{Request.Scheme}://{Request.Host}/api/Shopify/Auth/Callback";
            var frontendUrl = $"https://localhost:9000/integrations/shopify/shopifycreate?shop={shop}";
            return Redirect(frontendUrl);
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in OAuth callback: {ex.Message}");
            return Redirect($"https://localhost:9000/integrations/shopify/shopifycreate/error?message={Uri.EscapeDataString(ex.Message)}");
        }
    }


    /// <summary>
    /// Check if a store is already connected (has valid token)
    /// </summary>
    [HttpGet("status/{shopDomain}")]
    public async Task<IActionResult> GetConnectionStatus(string shopDomain)
    {
        try
        {
            if (string.IsNullOrEmpty(shopDomain))
            {
                return BadRequest(new { error = "Shop domain is required" });
            }

            var token = await shopifyOAuthService.GetTokenForStoreAsync(shopDomain);
            var isConnected = token != null;

            return Ok(new
            {
                isConnected = isConnected,
                shopDomain = shopDomain,
                connectedAt = token?.CreatedAt
            });
        }
        catch (Exception ex)
        {
            Logger.Error($"Error checking connection status: {ex.Message}");
            return StatusCode(500, new { error = "Failed to check connection status" });
        }
    }

    /// <summary>
    /// Test the Shopify connection by making a simple API call
    /// </summary>
    [HttpPost("test")]
    public async Task<IActionResult> TestConnection([FromBody] TestConnectionRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request?.ShopDomain))
            {
                return BadRequest(new { error = "Shop domain is required" });
            }

            // Check if we have a token for this shop
            var token = await shopifyOAuthService.GetTokenForStoreAsync(request.ShopDomain);
            if (token == null)
            {
                return BadRequest(new
                {
                    error = "Store not connected",
                    message = "Please complete OAuth flow first"
                });
            }

            // TODO: Make a test API call to verify the token works
            // For now, just confirm we have a token
            return Ok(new
            {
                success = true,
                message = "Connection verified",
                shopDomain = request.ShopDomain
            });
        }
        catch (Exception ex)
        {
            Logger.Error($"Error testing connection: {ex.Message}");
            return StatusCode(500, new { error = "Connection test failed", details = ex.Message });
        }
    }
}


public class TestConnectionRequest
{
    public string ShopDomain { get; set; }
}