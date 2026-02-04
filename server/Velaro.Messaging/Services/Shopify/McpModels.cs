using System;
using System.Threading.Tasks;

namespace Velaro.Messaging.Services.Shopify
{
    // MCP Protocol interfaces and models
    public interface IMcpClient : IDisposable
    {
        Task<McpResponse> SendAsync(McpRequest request);
        Task<bool> IsConnectedAsync();
        Task ConnectAsync();
        Task DisconnectAsync();
    }

    public interface IMcpClientFactory
    {
        Task<IMcpClient> GetShopifyClientAsync(string shopDomain);
        Task<IMcpClient> GetPaddleClientAsync();
        Task<IMcpClient> GetStripeClientAsync();
    }

    public class McpRequest
    {
        public string Method { get; set; }
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public object Params { get; set; }
    }

    public class McpResponse
    {
        public string Id { get; set; }
        public object Result { get; set; }
        public McpError Error { get; set; }
    }

    public class McpError
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }
}
