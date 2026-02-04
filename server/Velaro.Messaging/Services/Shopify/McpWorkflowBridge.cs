using System;
using System.Threading.Tasks;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Shopify
{
    /// <summary>
    /// Bridge service to connect MCP clients with workflow system
    /// </summary>
    public interface IMcpWorkflowBridge
    {
        Task<object> InvokeShopifyToolAsync(string shopDomain, string toolName, object arguments);
    }

    public class McpWorkflowBridge : IMcpWorkflowBridge
    {
        private static readonly ILoggingService Logger = new LoggingService<McpWorkflowBridge>();
        private readonly IShopifyMcpClient _shopifyMcpClient;

        public McpWorkflowBridge(IShopifyMcpClient shopifyMcpClient)
        {
            _shopifyMcpClient = shopifyMcpClient ?? throw new ArgumentNullException(nameof(shopifyMcpClient));
        }

        public async Task<object> InvokeShopifyToolAsync(string shopDomain, string toolName, object arguments)
        {
            try
            {
                Logger.Info($"Invoking Shopify tool '{toolName}' for shop: {shopDomain}");

                return toolName switch
                {
                    "search_products" => await HandleSearchProducts(shopDomain, arguments),
                    "get_product" => await HandleGetProduct(shopDomain, arguments),
                    "get_recommended_products" => await HandleGetRecommendedProducts(shopDomain, arguments),
                    _ => throw new NotSupportedException($"Tool '{toolName}' is not supported")
                };
            }
            catch (Exception ex)
            {
                Logger.Error($"Error invoking Shopify tool '{toolName}': {ex.Message}");
                throw;
            }
        }

        private async Task<object> HandleSearchProducts(string shopDomain, object arguments)
        {
            dynamic args = arguments;
            string query = args.query ?? "";
            string customerId = args.customer_id ?? null;

            return await _shopifyMcpClient.SearchProductsAsync(shopDomain, query, customerId);
        }

        private async Task<object> HandleGetProduct(string shopDomain, object arguments)
        {
            dynamic args = arguments;
            string productId = args.product_id ?? throw new ArgumentException("product_id is required");
            string customerId = args.customer_id ?? null;

            return await _shopifyMcpClient.GetProductByIdAsync(shopDomain, productId, customerId);
        }

        private async Task<object> HandleGetRecommendedProducts(string shopDomain, object arguments)
        {
            dynamic args = arguments;
            string customerId = args.customer_id ?? throw new ArgumentException("customer_id is required");

            return await _shopifyMcpClient.GetRecommendedProductsAsync(shopDomain, customerId);
        }
    }
}
