using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Velaro.Messaging.Configuration;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Shopify;

public class ShopifyMcpProcessClient : IMcpClient
{
    private static readonly ILoggingService Logger = new LoggingService<ShopifyMcpProcessClient>();
    private readonly ShopifyMcpSettings _settings;
    private Process _mcpProcess;
    private StreamWriter _processInput;
    private StreamReader _processOutput;
    private bool _isConnected = false;

    public ShopifyMcpProcessClient(ShopifyMcpSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public async Task<McpResponse> SendAsync(McpRequest request)
    {
        if (!_isConnected)
        {
            throw new InvalidOperationException("MCP client is not connected");
        }

        try
        {
            // Send request
            var json = JsonSerializer.Serialize(request);
            Logger.Info($"Sending MCP request: {request.Method}");

            await _processInput.WriteLineAsync(json);
            await _processInput.FlushAsync();

            // Read response
            var responseLine = await _processOutput.ReadLineAsync();
            if (string.IsNullOrEmpty(responseLine))
            {
                throw new InvalidOperationException("No response received from MCP server");
            }

            var response = JsonSerializer.Deserialize<McpResponse>(responseLine);
            Logger.Info($"Received MCP response for request ID: {request.Id}");

            return response;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error in MCP request '{request.Method}': {ex.Message}");
            throw;
        }
    }

    public Task<bool> IsConnectedAsync()
    {
        return Task.FromResult(_isConnected && _mcpProcess != null && !_mcpProcess.HasExited);
    }

    public async Task ConnectAsync()
    {
        try
        {
            if (_isConnected && _mcpProcess != null && !_mcpProcess.HasExited)
            {
                return; // Already connected
            }

            // Dispose existing process if any
            await DisconnectAsync();

            // Start the MCP server process
            var startInfo = new ProcessStartInfo
            {
                FileName = _settings.ServerCommand,
                Arguments = string.Join(" ", _settings.ServerArgs ?? new string[0]),
                UseShellExecute = false,
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            // Add environment variables
            startInfo.EnvironmentVariables["SHOPIFY_SHOP_DOMAIN"] = _settings.ShopDomain;
            startInfo.EnvironmentVariables["SHOPIFY_ACCESS_TOKEN"] = _settings.AccessToken;

            Logger.Info($"Starting MCP server: {startInfo.FileName} {startInfo.Arguments}");

            _mcpProcess = Process.Start(startInfo);
            if (_mcpProcess == null)
            {
                throw new InvalidOperationException("Failed to start MCP server process");
            }

            _processInput = _mcpProcess.StandardInput;
            _processOutput = _mcpProcess.StandardOutput;

            // Initialize the MCP connection
            var initRequest = new McpRequest
            {
                Method = "initialize",
                Id = "init",
                Params = new
                {
                    protocolVersion = "2025-06-18",
                    capabilities = new { },
                    clientInfo = new
                    {
                        name = "Velaro Messaging",
                        version = "1.0.0"
                    }
                }
            };

            var initResponse = await SendAsync(initRequest);
            if (initResponse.Error != null)
            {
                throw new InvalidOperationException($"MCP initialization failed: {initResponse.Error.Message}");
            }

            // Send initialized notification
            var notifyRequest = new McpRequest
            {
                Method = "notifications/initialized",
                Params = new { }
            };
            // Don't wait for response on notifications
            var notifyJson = JsonSerializer.Serialize(notifyRequest);
            await _processInput.WriteLineAsync(notifyJson);
            await _processInput.FlushAsync();

            _isConnected = true;
            Logger.Info("Successfully connected to Shopify MCP server");
        }
        catch (Exception ex)
        {
            Logger.Error($"Failed to connect to MCP server: {ex.Message}");
            await DisconnectAsync();
            throw;
        }
    }

    public async Task DisconnectAsync()
    {
        _isConnected = false;

        try
        {
            _processInput?.Close();
            _processOutput?.Close();

            if (_mcpProcess != null && !_mcpProcess.HasExited)
            {
                _mcpProcess.Kill();
                await Task.Delay(1000); // Give it time to cleanup
            }

            _mcpProcess?.Dispose();
            _mcpProcess = null;
            _processInput = null;
            _processOutput = null;

            Logger.Info("Disconnected from MCP server");
        }
        catch (Exception ex)
        {
            Logger.Error($"Error during MCP disconnect: {ex.Message}");
        }
    }

    public void Dispose()
    {
        DisconnectAsync().Wait();
    }
}