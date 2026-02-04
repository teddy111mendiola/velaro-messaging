using System.Collections.Generic;

namespace Velaro.Messaging.Configuration
{
    public class McpConfiguration
    {
        public ShopifyMcpSettings ShopifySettings { get; set; }
        public PaddleSettings PaddleSettings { get; set; }
        public StripeSettings StripeSettings { get; set; }
    }

    public class ShopifyMcpSettings
    {
        public string ServerCommand { get; set; }
        public string[] ServerArgs { get; set; }
        public string ShopDomain { get; set; }
        public string AccessToken { get; set; }
        public int TimeoutMs { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string RedirectUri { get; set; }
        public string[] Scopes { get; set; } = new[] { "read_products", "read_customers", "read_orders" };
    }

    public class PaddleSettings
    {
        public string ApiKey { get; set; }
        public string Environment { get; set; }
        public string ServerEndpoint { get; set; }
        public int TimeoutMs { get; set; }
    }

    public class StripeSettings
    {
        public string SecretKey { get; set; }
        public string PublishableKey { get; set; }
        public string ServerEndpoint { get; set; }
        public int TimeoutMs { get; set; }
    }
}
