using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Hubs
{
    public class CobrowseHub : Hub
    {
        private readonly ILoggingService _logger = new LoggingService<CobrowseHub>();
        
        private string SessionId
        {
            get
            {
                var httpContext = Context.GetHttpContext();
                return httpContext.Request.Query["sessionId"];
            }
        }
        
        private bool IsRecorder
        {
            get
            {
                var httpContext = Context.GetHttpContext();
                return httpContext.Request.Query["client"] == "Recorder";
            }
        }

        private bool IsPlayer
        {
            get
            {
                var httpContext = Context.GetHttpContext();
                return httpContext.Request.Query["client"] == "Player";
            }
        }

        // public async Task SendEvent(string dataJson)
        // {
        //     _logger.Info($"SendEvent called - sessionId: {SessionId}, data: {System.Text.Json.JsonSerializer.Serialize(dataJson)}");
        //     try
        //     {
        //         var playersInGroup = Clients.Player(SessionId);
        //         _logger.Info($"Sending to Player group: Player:{SessionId}");
        //         await Clients.Player(SessionId).SendAsync("ReceiveEvent", dataJson);
        //         _logger.Info($"Event sent successfully to Player:{SessionId}");
        //     }
        //     catch (Exception e)
        //     {
        //         _logger.Error($"Error sending event to Player:{SessionId} - {e.Message}\n{e.StackTrace}");
        //         throw;
        //     }
        // }
        
        public async Task SendEventJson(string dataJson)
        {
            Console.WriteLine($"[CobrowseHub] SendEventJson sid={SessionId}, len={dataJson?.Length}");
            await Clients.Player(SessionId).SendAsync("ReceiveEvent", dataJson);
        }

        public async Task StartRecording()
        {
            _logger.Info($"start recording sessionId = {SessionId}");
            await Clients.Recorder(SessionId).SendAsync("ReceiveStart");
        }

        public async Task StopRecording()
        {
            _logger.Info($"stop recording sessionId = {SessionId}");
            await Clients.Recorder(SessionId).SendAsync("ReceiveStop");
        }

        public override async Task OnConnectedAsync()
        {
            _logger.Info($"Connection attempt - SessionId: {SessionId}, IsRecorder: {IsRecorder}, IsPlayer: {IsPlayer}, ConnectionId: {Context.ConnectionId}");
        
            if (IsRecorder)
            {
                _logger.Info($"Adding Recorder to group - sessionId: {SessionId}, connectionId: {Context.ConnectionId}");
                await Groups.AddRecorderAsync(Context.ConnectionId, SessionId);
                _logger.Info($"Recorder successfully added to group Recorder:{SessionId}");
            }

            if (IsPlayer)
            {
                _logger.Info($"Adding Player to group - sessionId: {SessionId}, connectionId: {Context.ConnectionId}");
                await Groups.AddPlayerAsync(Context.ConnectionId, SessionId);
                _logger.Info($"Player successfully added to group Player:{SessionId}");

                // Optional: immediately ask any connected recorder to snapshot.
                // (If the recorder isn't connected yet, the Player will also retry on the client.)
                await Clients.Recorder(SessionId).SendAsync("RequestSnapshot");
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
        
        public Task RequestSnapshot()
        {
            _logger.Info($"RequestSnapshot - sessionId: {SessionId}");
            return Clients.Recorder(SessionId).SendAsync("RequestSnapshot");
        }
        
    }

    public static class HubClientExtensions
    {
        public static IClientProxy Recorder(this IHubCallerClients clients, string sessionId)
        {
            return clients.Group($"Recorder:{sessionId}");
        }

        public static IClientProxy Player(this IHubCallerClients clients, string sessionId)
        {
            return clients.Group($"Player:{sessionId}");
        }

        public static Task AddRecorderAsync(this IGroupManager groupManager, string connectionId, string sessionId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Recorder:{sessionId}");
        }

        public static Task AddPlayerAsync(this IGroupManager groupManager, string connectionId, string sessionId)
        {
            return groupManager.AddToGroupAsync(connectionId, $"Player:{sessionId}");
        }
    }
}