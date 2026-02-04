using System;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.Net.Http;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public interface ICobrowseService
    {
        Task<string> StartCobrowseSessionAsync(int siteId, long conversationId, int userId);
        Task StopCobrowseSessionAsync(int siteId, long conversationId, int userId);
        Task AcceptCobrowseRequestAsync(int siteId, long conversationId);
        Task DeclineCobrowseRequestAsync(int siteId, long conversationId);
        Task<CobrowseConfig> GetCobrowseConfigAsync(string sessionId);
        string GenerateSessionId();
    }

    public class CobrowseService(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        IMessageService messageService,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration) : ICobrowseService
    {
        public async Task<string> StartCobrowseSessionAsync(int siteId, long conversationId, int userId)
        {
            var conversation = await GetConversationAsync(siteId, conversationId);
            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            var sessionId = GenerateSessionId(); // Use local session ID for clean implementation
            var rootUrl = (AppSettings.MessagingApiUrl ?? string.Empty).TrimEnd('/') + "/";
            conversation.CobrowseRootUrl = rootUrl;

            conversation.CobrowseSessionId = sessionId;
            conversation.CobrowseState = "Pending";
            conversation.CobrowseRootUrl = rootUrl;

            await context.SaveChangesAsync();

            // Send cobrowse request to visitor via messenger hub
            await messengerHub.CobrowseRequestAsync(conversationId, sessionId, rootUrl);

            // Notify agents via client hub
            await clientHub.CobrowseStateUpdatedAsync(siteId, conversationId, "Pending", sessionId);

            // Add system message
            var cobrowseMessage = new Message()
            {
                Text = $"Co-browse session has been requested.",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.LastMessageText = cobrowseMessage.Text;
            conversation.Messages.Add(cobrowseMessage);
            await context.SaveChangesAsync();

            return sessionId;
        }

        public async Task StopCobrowseSessionAsync(int siteId, long conversationId, int userId)
        {
            var conversation = await GetConversationAsync(siteId, conversationId);
            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            conversation.CobrowseSessionId = null;
            conversation.CobrowseState = "Stopped";
            conversation.CobrowseRootUrl = null;

            await context.SaveChangesAsync();

            // Notify visitor to stop cobrowse
            await messengerHub.StopCobrowseAsync(conversationId);

            // Notify agents
            await clientHub.CobrowseStateUpdatedAsync(siteId, conversationId, "Stopped", null);

            // Add system message
            var cobrowseMessage = new Message()
            {
                Text = $"Co-browse session has been stopped.",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.LastMessageText = cobrowseMessage.Text;
            conversation.Messages.Add(cobrowseMessage);
            await context.SaveChangesAsync();
        }

        public async Task AcceptCobrowseRequestAsync(int siteId, long conversationId)
        {
            var conversation = await GetConversationAsync(siteId, conversationId);
            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            conversation.CobrowseState = "Recording";

            await context.SaveChangesAsync();

            // Notify agents
            await clientHub.CobrowseStateUpdatedAsync(siteId, conversationId, "Recording", conversation.CobrowseSessionId);

            // Add system message
            var cobrowseMessage = new Message()
            {
                Text = $"Visitor has accepted the co-browse request.",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.LastMessageText = cobrowseMessage.Text;
            conversation.Messages.Add(cobrowseMessage);
            await context.SaveChangesAsync();
        }

        public async Task DeclineCobrowseRequestAsync(int siteId, long conversationId)
        {
            var conversation = await GetConversationAsync(siteId, conversationId);
            if (conversation == null)
                throw new ArgumentException("Conversation not found");

            conversation.CobrowseSessionId = null;
            conversation.CobrowseState = "Declined";
            conversation.CobrowseRootUrl = null;

            await context.SaveChangesAsync();

            // Notify agents
            await clientHub.CobrowseStateUpdatedAsync(siteId, conversationId, "Declined", null);

            // Add system message
            var cobrowseMessage = new Message()
            {
                Text = $"Visitor has declined the co-browse request.",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.LastMessageText = cobrowseMessage.Text;
            conversation.Messages.Add(cobrowseMessage);
        }

        public string GenerateSessionId()
        {
            return Guid.NewGuid().ToString("N")[..16]; // 16-character session ID
        }

        private async Task<Conversation> GetConversationAsync(int siteId, long conversationId)
        {
            return await context.Conversations
                .Where(x => x.SiteId == siteId && x.Id == conversationId)
                .FirstOrDefaultAsync();
        }

        public async Task<CobrowseConfig> GetCobrowseConfigAsync(string sessionId)
        {
            // e.g. "https://localhost:5001/messaging"
            var localBackendUrl = AppSettings.MessagingApiUrl;

            // ensure a single trailing slash
            var baseUrl = (localBackendUrl ?? "").TrimEnd('/') + "/";

            return new CobrowseConfig
            {
                SessionId = sessionId,
                CobrowseUrlRoot = baseUrl,           // <— ends with “/”
                HubUrl = localBackendUrl?.TrimEnd('/') // "/EventHub" is appended by client
            };
        }

        private async Task<string> GetCobrowseSessionIdFromService()
        {
            var cobrowseUrlRoot = GetCobrowseRootUrl();
            var cobrowseLicense = GetCobrowseLicense();
            
            if (string.IsNullOrEmpty(cobrowseUrlRoot) || string.IsNullOrEmpty(cobrowseLicense))
            {
                // Fallback to generated session ID for development
                return GenerateSessionId();
            }

            try
            {
                var httpClient = httpClientFactory.CreateClient();
                var json = JsonConvert.SerializeObject(new { license = cobrowseLicense });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await httpClient.PostAsync($"{cobrowseUrlRoot}/api/session", content);
                
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(responseContent);
                    return result?.sessionId ?? GenerateSessionId();
                }
            }
            catch (Exception ex)
            {
                // Log the error (in a real implementation)
                Console.WriteLine($"Error getting session from cobrowse service: {ex.Message}");
            }
            
            // Fallback to generated session ID
            return GenerateSessionId();
        }

        private string GetCobrowseRootUrl()
        {
            // Use IConfiguration to read from appsettings.json or web.config
            try 
            {
                // Try reading from IConfiguration (works with both appsettings.json and web.config AppSettings)
                var configValue = configuration["CobrowseUrlRoot"];
                if (!string.IsNullOrEmpty(configValue))
                {
                    Console.WriteLine($"CobrowseService: Using CobrowseUrlRoot from IConfiguration: {configValue}");
                    return configValue;
                }

                // Also try the AppSettings section
                var appSettingsValue = configuration["AppSettings:CobrowseUrlRoot"];
                if (!string.IsNullOrEmpty(appSettingsValue))
                {
                    Console.WriteLine($"CobrowseService: Using CobrowseUrlRoot from AppSettings section: {appSettingsValue}");
                    return appSettingsValue;
                }
                
                Console.WriteLine("CobrowseService: CobrowseUrlRoot not found in config, using default");
                return AppSettings.MessagingApiUrl;; // Local backend default
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CobrowseService: Error reading config: {ex.Message}");
                return AppSettings.MessagingApiUrl;; // Local backend default
            }
        }

        private string GetCobrowseLicense()
        {
            try 
            {
                // Use reflection to safely access AppSettings properties
                var type = typeof(AppSettings);
                var property = type.GetProperty("CobrowseLicense");
                return property?.GetValue(null) as string;
            }
            catch
            {
                return null;
            }
        }
    }

    public class CobrowseConfig
    {
        public string SessionId { get; set; }
        public string CobrowseUrlRoot { get; set; }
        public string HubUrl { get; set; }
    }
}