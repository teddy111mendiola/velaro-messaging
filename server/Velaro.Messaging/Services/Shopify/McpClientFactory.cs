using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Velaro.Messaging.Configuration;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Shopify
{
    public class McpClientFactory : IMcpClientFactory
    {
        private static readonly ILoggingService Logger = new LoggingService<McpClientFactory>();
        private readonly McpConfiguration _configuration;
        private readonly IShopifyOAuthService _shopifyOAuthService;
        private readonly ConcurrentDictionary<string, IMcpClient> _shopifyClients = new();
        private IMcpClient _paddleClient;
        private IMcpClient _stripeClient;

        public McpClientFactory(
            IOptions<McpConfiguration> configuration,
            IShopifyOAuthService shopifyOAuthService)
        {
            _configuration = configuration?.Value ?? throw new ArgumentNullException(nameof(configuration));
            _shopifyOAuthService = shopifyOAuthService ?? throw new ArgumentNullException(nameof(shopifyOAuthService));
        }

        public async Task<IMcpClient> GetShopifyClientAsync(string shopDomain)
        {
            if (string.IsNullOrEmpty(shopDomain))
            {
                throw new ArgumentNullException(nameof(shopDomain));
            }

            // Normalize shop domain
            if (!shopDomain.EndsWith(".myshopify.com"))
            {
                shopDomain = $"{shopDomain}.myshopify.com";
            }

            // Check if client already exists
            if (_shopifyClients.TryGetValue(shopDomain, out var existingClient))
            {
                if (await existingClient.IsConnectedAsync())
                {
                    return existingClient;
                }

                // Remove disconnected client
                _shopifyClients.TryRemove(shopDomain, out _);
            }

            // Create new client
            try
            {
                Logger.Info($"Creating new MCP client for Shopify shop: {shopDomain}");

                // Get the access token for this shop
                var token = await _shopifyOAuthService.GetTokenForStoreAsync(shopDomain);
                if (token == null)
                {
                    Logger.Error($"No access token found for shop: {shopDomain}");
                    return null;
                }

                // Create settings for this specific shop
                var settings = new ShopifyMcpSettings
                {
                    ServerCommand = _configuration.ShopifySettings.ServerCommand,
                    ServerArgs = _configuration.ShopifySettings.ServerArgs,
                    ShopDomain = shopDomain,
                    AccessToken = token.AccessToken,
                    TimeoutMs = _configuration.ShopifySettings.TimeoutMs
                };

                var client = new ShopifyMcpProcessClient(settings);
                await client.ConnectAsync();

                // Store the client
                _shopifyClients.TryAdd(shopDomain, client);

                Logger.Info($"Successfully created and connected MCP client for shop: {shopDomain}");
                return client;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to create MCP client for shop '{shopDomain}': {ex.Message}");
                return null;
            }
        }

        public async Task<IMcpClient> GetPaddleClientAsync()
        {
            if (_paddleClient != null && await _paddleClient.IsConnectedAsync())
            {
                return _paddleClient;
            }

            Logger.Info("Creating new MCP client for Paddle");
            // TODO: Implement Paddle MCP client when needed
            throw new NotImplementedException("Paddle MCP client not yet implemented");
        }

        public async Task<IMcpClient> GetStripeClientAsync()
        {
            if (_stripeClient != null && await _stripeClient.IsConnectedAsync())
            {
                return _stripeClient;
            }

            Logger.Info("Creating new MCP client for Stripe");
            // TODO: Implement Stripe MCP client when needed
            throw new NotImplementedException("Stripe MCP client not yet implemented");
        }
    }
}
