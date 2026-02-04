using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Velaro.Messaging.Configuration;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Shopify;

public interface IShopifyMcpClient
{
    Task<List<Product>> SearchProductsAsync(string shopDomain, string query, string customerId = null);
    Task<Product> GetProductByIdAsync(string shopDomain, string productId, string customerId = null);
    Task<List<Product>> GetRecommendedProductsAsync(string shopDomain, string customerId);
}

public class ShopifyMcpClient : IShopifyMcpClient
{
    private static readonly ILoggingService Logger = new LoggingService<ShopifyMcpClient>();
    private readonly IMcpClientFactory _mcpClientFactory;

    public ShopifyMcpClient(IMcpClientFactory mcpClientFactory)
    {
        _mcpClientFactory = mcpClientFactory ?? throw new ArgumentNullException(nameof(mcpClientFactory));
    }

    public async Task<List<Product>> SearchProductsAsync(string shopDomain, string query, string customerId = null)
    {
        try
        {
            var mcpClient = await _mcpClientFactory.GetShopifyClientAsync(shopDomain);
            if (mcpClient == null)
            {
                Logger.Error($"Failed to get Shopify MCP client for shop: {shopDomain}");
                return new List<Product>();
            }

            var request = new McpRequest
            {
                Method = "tools/call",
                Params = new
                {
                    name = "search_products",
                    arguments = new { query, customer_id = customerId }
                }
            };

            Logger.Info($"Searching products with query: '{query}' for customer: {customerId}");
            var response = await mcpClient.SendAsync(request);

            if (response?.Result != null)
            {
                var products = JsonSerializer.Deserialize<List<Product>>(response.Result.ToString());
                Logger.Info($"Found {products?.Count ?? 0} products for query: '{query}'");
                return products ?? new List<Product>();
            }

            Logger.Warn($"No results returned for product search query: '{query}'");
            return new List<Product>();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error searching products with query '{query}': {ex.Message}");
            return new List<Product>();
        }
    }

    public async Task<Product> GetProductByIdAsync(string shopDomain, string productId, string customerId = null)
    {
        try
        {
            var mcpClient = await _mcpClientFactory.GetShopifyClientAsync(shopDomain);
            if (mcpClient == null)
            {
                Logger.Error($"Failed to get Shopify MCP client for shop: {shopDomain}");
                return null;
            }

            var request = new McpRequest
            {
                Method = "tools/call",
                Params = new
                {
                    name = "get_product",
                    arguments = new { product_id = productId, customer_id = customerId }
                }
            };

            Logger.Info($"Getting product by ID: {productId} for customer: {customerId}");
            var response = await mcpClient.SendAsync(request);

            if (response?.Result != null)
            {
                var product = JsonSerializer.Deserialize<Product>(response.Result.ToString());
                Logger.Info($"Retrieved product: {product?.Title} (ID: {productId})");
                return product;
            }

            Logger.Warn($"Product not found with ID: {productId}");
            return null;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting product by ID '{productId}': {ex.Message}");
            return null;
        }
    }

    public async Task<List<Product>> GetRecommendedProductsAsync(string shopDomain, string customerId)
    {
        try
        {
            var mcpClient = await _mcpClientFactory.GetShopifyClientAsync(shopDomain);
            if (mcpClient == null)
            {
                Logger.Error($"Failed to get Shopify MCP client for shop: {shopDomain}");
                return new List<Product>();
            }

            var request = new McpRequest
            {
                Method = "tools/call",
                Params = new
                {
                    name = "get_recommended_products",
                    arguments = new { customer_id = customerId }
                }
            };

            Logger.Info($"Getting recommended products for customer: {customerId}");
            var response = await mcpClient.SendAsync(request);

            if (response?.Result != null)
            {
                var products = JsonSerializer.Deserialize<List<Product>>(response.Result.ToString());
                Logger.Info($"Found {products?.Count ?? 0} recommended products for customer: {customerId}");
                return products ?? new List<Product>();
            }

            Logger.Warn($"No recommended products found for customer: {customerId}");
            return new List<Product>();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error getting recommended products for customer '{customerId}': {ex.Message}");
            return new List<Product>();
        }
    }
}

public class Product
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
    public bool Available { get; set; }
    public int InventoryQuantity { get; set; }
    public List<string> Images { get; set; } = new();
    public List<ProductVariant> Variants { get; set; } = new();
    public Dictionary<string, object> Metadata { get; set; } = new();
}

public class ProductVariant
{
    public string Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
    public bool Available { get; set; }
    public int InventoryQuantity { get; set; }
    public Dictionary<string, string> Options { get; set; } = new();
}