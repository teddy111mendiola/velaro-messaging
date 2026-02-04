using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Velaro.Messaging.Configuration;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public interface IShopifyOAuthService
{
    string GetAuthorizationUrl(ShopifyConfig config);
    Task<ShopifyTokenResponse> ExchangeCodeForTokenAsync(string shopDomain, string code, ShopifyConfig config);
    Task<ShopifyOAuthToken> GetTokenForStoreAsync(string shopDomain);
}

public class ShopifyOAuthService(MessagingContext context, IHttpClientFactory httpClientFactory, IOptions<McpConfiguration> configuration, IShopifyTokenStore tokenStore) : IShopifyOAuthService
{
    private static readonly ILoggingService Logger = new LoggingService<ShopifyOAuthService>();
  
    public string GetAuthorizationUrl(ShopifyConfig config)
    {
        //var redirectUri = $"{Request.Scheme}://{Request.Host}/api/Shopify/Auth/Callback";
        var redirectUri = $"https://180c001e1f05.ngrok-free.app/Shopify/callback";
        var state = Guid.NewGuid().ToString("N");

        var scopes = string.Join(",", new[]
        {
            "read_customers", "write_customers",
            "read_orders", "write_orders",
            "read_products", "write_products",
            "read_discounts", "write_discounts",
            "read_inventory", "write_inventory",
            "read_checkouts", "write_checkouts",
            "read_fulfillments", "write_fulfillments",
            "read_draft_orders", "write_draft_orders",
            "read_reports"
        });

        var oauthUrl = $"https://{config.Domain}/admin/oauth/authorize" +
                       $"?client_id={config.AppClientID}" +
                       $"&scope={scopes}" +
                       $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                       $"&state={state}";

        Logger.Info($"Generated OAuth authorization URL for shop: {config.Domain}");
        return oauthUrl;
    }

    public async Task<ShopifyTokenResponse> ExchangeCodeForTokenAsync(string shopDomain, string code, ShopifyConfig config)
    {
        if (string.IsNullOrEmpty(shopDomain))
        {
            throw new ArgumentNullException(nameof(shopDomain));
        }

        if (string.IsNullOrEmpty(code))
        {
            throw new ArgumentNullException(nameof(code));
        }

        if (!shopDomain.EndsWith(".myshopify.com"))
        {
            shopDomain = $"{shopDomain}.myshopify.com";
        }

        try
        {
            var httpClient = httpClientFactory.CreateClient();
            var tokenUrl = $"https://{shopDomain}/admin/oauth/access_token";

            var requestData = new Dictionary<string, string>
            {
                ["client_id"] = config.AppClientID,
                ["client_secret"] = config.AppSecret,
                ["code"] = code
            };

            var content = new FormUrlEncodedContent(requestData);

            Logger.Info($"Exchanging OAuth code for access token for shop: {shopDomain}");
            var response = await httpClient.PostAsync(tokenUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Logger.Error($"Failed to exchange OAuth code: {response.StatusCode} - {errorContent}");
                throw new InvalidOperationException($"OAuth token exchange failed: {response.StatusCode}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<ShopifyTokenResponse>(json);

            Logger.Info($"Successfully obtained and saved access token for shop: {shopDomain}");
            return tokenResponse;
            
        }
        catch (Exception ex)
        {
            Logger.Error($"Error exchanging OAuth code for shop '{shopDomain}': {ex.Message}");
            throw;
        }
    }

    public async Task<ShopifyOAuthToken> GetTokenForStoreAsync(string shopDomain)
    {
        if (string.IsNullOrEmpty(shopDomain))
        {
            throw new ArgumentNullException(nameof(shopDomain));
        }

        // Ensure shop domain is properly formatted
        if (!shopDomain.EndsWith(".myshopify.com"))
        {
            shopDomain = $"{shopDomain}.myshopify.com";
        }

        return await tokenStore.GetTokenAsync(shopDomain);
    }
}

public interface IShopifyTokenStore
{
    Task<ShopifyOAuthToken> GetTokenAsync(string shopDomain);
    Task SaveTokenAsync(string shopDomain, ShopifyOAuthToken token);
    Task DeleteTokenAsync(string shopDomain);
}

public class InMemoryShopifyTokenStore : IShopifyTokenStore
{
    private static readonly ILoggingService Logger = new LoggingService<InMemoryShopifyTokenStore>();
    private readonly Dictionary<string, ShopifyOAuthToken> _tokens = new();

    public Task<ShopifyOAuthToken> GetTokenAsync(string shopDomain)
    {
        _tokens.TryGetValue(shopDomain, out var token);
        Logger.Info($"Retrieved token for shop: {shopDomain} - Found: {token != null}");
        return Task.FromResult(token);
    }

    public Task SaveTokenAsync(string shopDomain, ShopifyOAuthToken token)
    {
        _tokens[shopDomain] = token;
        Logger.Info($"Saved token for shop: {shopDomain}");
        return Task.CompletedTask;
    }

    public Task DeleteTokenAsync(string shopDomain)
    {
        _tokens.Remove(shopDomain);
        Logger.Info($"Deleted token for shop: {shopDomain}");
        return Task.CompletedTask;
    }
}

public class ShopifyOAuthToken
{
    public string ShopDomain { get; set; }
    public string AccessToken { get; set; }
    public string Scope { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ShopifyTokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; }

    [JsonPropertyName("scope")]
    public string Scope { get; set; }
}