using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.WebSockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Twilio.Security;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Workflows;
using Velaro.Shared;
using Velaro.Shared.Services;

public class RelayWebSocketMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ILoggingService Logger = new LoggingService<RelayWebSocketMiddleware>();

    public RelayWebSocketMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        // Handle ConversationRelay WebSocket connections
        if (ctx.Request.Path.StartsWithSegments("/ws/elevenlabs"))
        {
            await HandleConversationRelay(ctx);
            return;
        }

        await _next(ctx);
    }

    private async Task HandleConversationRelay(HttpContext ctx)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[WS] HandleConversationRelay BEGIN - path={ctx.Request.Path}, remoteIP={ctx.Connection.RemoteIpAddress}");

        try
        {
            if (!ctx.WebSockets.IsWebSocketRequest)
            {
                Logger.Warn($"[WS] HandleConversationRelay - not a WebSocket request, returning 400");
                ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            // Validate Twilio signature for WebSocket handshake
            if (!ValidateTwilioSignature(ctx))
            {
                Logger.Warn($"[WS] HandleConversationRelay - invalid Twilio signature from IP: {ctx.Connection.RemoteIpAddress}");
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            // Extract conversation ID from path: /ws/elevenlabs/{conversationId}
            var pathSegments = ctx.Request.Path.Value.Split('/');
            var conversationId = pathSegments.Length > 3 ? pathSegments[3] : null;

            if (string.IsNullOrEmpty(conversationId))
            {
                Logger.Warn("[WS] HandleConversationRelay - no conversationId in path");
                ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            Logger.Info($"[WS] HandleConversationRelay - conversationId={conversationId}, validating conversation state");

            // Validate conversation state
            if (!await ValidateConversationForVoice(conversationId, ctx.RequestServices))
            {
                Logger.Warn($"[WS] HandleConversationRelay - conversation {conversationId} validation failed, returning 403");
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            var validationElapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] HandleConversationRelay - conversationId={conversationId} validated, elapsed={validationElapsed}ms, accepting WebSocket");

            // Accept WebSocket connection with protocol if requested
            var protocol = ctx.WebSockets.WebSocketRequestedProtocols.FirstOrDefault();
            using var ws = await ctx.WebSockets.AcceptWebSocketAsync(protocol);

            var acceptElapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] HandleConversationRelay - WebSocket accepted for conversationId={conversationId}, protocol={protocol ?? "(none)"}, elapsed={acceptElapsed}ms");

            await HandleConversationRelayMessages(ws, conversationId, ctx.RequestServices);
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[WS] HandleConversationRelay EXCEPTION - path={ctx.Request.Path}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");

            if (!ctx.Response.HasStarted)
            {
                ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }
        }
    }

    private async Task HandleConversationRelayMessages(WebSocket ws, string conversationId, IServiceProvider services)
    {
        var connectionStartTime = DateTime.UtcNow;
        var messageCount = 0;

        try
        {
            // Don't send agent_ready - ConversationRelay doesn't expect it
            Logger.Info($"[WS] HandleConversationRelayMessages BEGIN - conversationId={conversationId}, wsState={ws.State}");

            var buffer = new byte[4096];
            while (ws.State == WebSocketState.Open)
            {
                var result = await ws.ReceiveAsync(buffer, CancellationToken.None);
                messageCount++;

                if (result.MessageType == WebSocketMessageType.Close || result.CloseStatus.HasValue)
                {
                    var connectionDuration = (DateTime.UtcNow - connectionStartTime).TotalSeconds;
                    Logger.Info($"[WS] HandleConversationRelayMessages - CLOSE received for conversationId={conversationId}, messagesProcessed={messageCount}, connectionDurationSec={connectionDuration}");
                    await CloseVelaroConversation(conversationId, services);
                    break;
                }

                if (result.MessageType != WebSocketMessageType.Text) continue;

                var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                Logger.Info($"[WS] HandleConversationRelayMessages - RAW message #{messageCount} for conversationId={conversationId}: {message}");

                var json = JObject.Parse(message);
                // ConversationRelay uses "type" instead of "event"
                var eventType = json["type"]?.ToString() ?? json["event"]?.ToString();

                Logger.Info($"[WS] HandleConversationRelayMessages - PARSED eventType={eventType} for conversationId={conversationId}");

                await HandleConversationRelayEvent(ws, conversationId, json, services);
            }

            // If we exit the loop, the WebSocket is no longer open
            var totalDuration = (DateTime.UtcNow - connectionStartTime).TotalSeconds;
            Logger.Info($"[WS] HandleConversationRelayMessages - loop exited for conversationId={conversationId}, wsState={ws.State}, messagesProcessed={messageCount}, totalDurationSec={totalDuration}");
        }
        catch (WebSocketException ex)
        {
            var duration = (DateTime.UtcNow - connectionStartTime).TotalSeconds;
            Logger.Info($"[WS] HandleConversationRelayMessages - WebSocketException for conversationId={conversationId} (likely caller hang-up): {ex.Message}, messagesProcessed={messageCount}, durationSec={duration}");
            await CloseVelaroConversation(conversationId, services);
        }
        catch (Exception ex)
        {
            var duration = (DateTime.UtcNow - connectionStartTime).TotalSeconds;
            Logger.Error($"[WS] HandleConversationRelayMessages EXCEPTION - conversationId={conversationId}, messagesProcessed={messageCount}, durationSec={duration}, error={ex.Message}, stackTrace={ex.StackTrace}");
            await CloseVelaroConversation(conversationId, services);
        }
        finally
        {
            // Ensure conversation is closed when WebSocket handler exits
            Logger.Info($"[WS] HandleConversationRelayMessages FINALLY - closing conversationId={conversationId}");
            await CloseVelaroConversation(conversationId, services);
        }
    }

    private async Task HandleConversationRelayEvent(WebSocket ws, string conversationId, JObject json, IServiceProvider services)
    {
        var startTime = DateTime.UtcNow;
        // ConversationRelay uses "type" instead of "event"
        var eventType = json["type"]?.ToString() ?? json["event"]?.ToString();
        Logger.Info($"[WS-EVENT] Event received - type={eventType}, conversationId={conversationId}, timestamp={startTime:HH:mm:ss.fff}");

        try
        {
            switch (eventType)
            {
                case "speech":
                    Logger.Info($"[WS] HandleConversationRelayEvent - routing to SPEECH handler, conversationId={conversationId}");
                    await HandleSpeechEvent(ws, conversationId, json, services);
                    break;

                case "dtmf":
                    Logger.Info($"[WS] HandleConversationRelayEvent - routing to DTMF handler, conversationId={conversationId}");
                    await HandleDtmfEvent(ws, conversationId, json, services);
                    break;

                case "status":
                    Logger.Info($"[WS] HandleConversationRelayEvent - routing to STATUS handler, conversationId={conversationId}");
                    await HandleStatusEvent(ws, conversationId, json, services);
                    break;

                case "connection_ready":
                    Logger.Info($"[WS] HandleConversationRelayEvent - CONNECTION_READY for conversationId={conversationId}");
                    break;

                case "setup":
                    Logger.Info($"[WS] HandleConversationRelayEvent - SETUP received, sending initial messages for conversationId={conversationId}");
                    await SendInitialMessages(ws, conversationId, services);
                    break;

                case "start":
                    Logger.Info($"[WS] HandleConversationRelayEvent - START received, sending initial messages for conversationId={conversationId}");
                    await SendInitialMessages(ws, conversationId, services);
                    break;

                case "error":
                    var description = json["description"]?.ToString();
                    Logger.Error($"[WS] HandleConversationRelayEvent - ERROR from Twilio for conversationId={conversationId}: {description}");
                    break;

                case "prompt":
                    var voicePrompt = json["voicePrompt"]?.ToString();
                    var isLast = json["last"]?.Value<bool>() ?? false;
                    Logger.Info($"[WS] HandleConversationRelayEvent - PROMPT for conversationId={conversationId}: voicePrompt='{voicePrompt}', isLast={isLast}");

                    if (isLast)
                    {
                        if (!string.IsNullOrEmpty(voicePrompt))
                        {
                            var trimmedPrompt = voicePrompt.Trim();

                            var isSingleDigit = trimmedPrompt.Length == 1 && char.IsDigit(trimmedPrompt[0]);

                            if (isSingleDigit)
                            {
                                Logger.Info($"Single digit voice command in prompt for conversation {conversationId}: '{trimmedPrompt}' - bypassing all filters");
                            }
                            else
                            {
                                if (trimmedPrompt.Length < 2)
                                {
                                    Logger.Info($"Ignoring short prompt for conversation {conversationId}: '{trimmedPrompt}'");
                                    break;
                                }

                                var falsePositives = new[] { "uh", "um", "mhm", "hmm", "ah", "er", ".", "..", "..." };
                                if (falsePositives.Contains(trimmedPrompt.ToLower()))
                                {
                                    Logger.Info($"Ignoring false positive prompt for conversation {conversationId}: '{trimmedPrompt}'");
                                    break;
                                }
                            }

                            var mockSpeechEvent = new JObject
                            {
                                ["type"] = "speech",
                                ["speech_result"] = voicePrompt,
                                ["transcript"] = voicePrompt,
                                ["text"] = voicePrompt
                            };
                            await HandleSpeechEvent(ws, conversationId, mockSpeechEvent, services);
                        }

                    }
                    else
                    {
                        Logger.Info($"Ignoring prompt event - either not last or empty: {voicePrompt}");
                    }
                    break;

                default:
                    Logger.Warn($"[WS] HandleConversationRelayEvent - UNHANDLED eventType={eventType} for conversationId={conversationId}, fullJson={json}");

                    var possibleDtmf = json["dtmf"]?.ToString() ??
                                       json["digit"]?.ToString() ??
                                       json["key"]?.ToString() ??
                                       json["dtmfDigit"]?.ToString() ??
                                       json["tone"]?.ToString();

                    if (!string.IsNullOrEmpty(possibleDtmf))
                    {
                        Logger.Info($"[WS] HandleConversationRelayEvent - detected DTMF in unhandled event: digit='{possibleDtmf}' for conversationId={conversationId}");
                        await HandleDtmfEvent(ws, conversationId, json, services);
                    }
                    break;
            }

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] HandleConversationRelayEvent END - eventType={eventType}, conversationId={conversationId}, elapsed={elapsed}ms");
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[WS] HandleConversationRelayEvent EXCEPTION - eventType={eventType}, conversationId={conversationId}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");

            // Send user-friendly error message - use global rules (siteId=0) for error cases
            var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);
            await SendTtsMessage(ws, "I'm sorry, I encountered an error processing that event. Please try again.", siteId, teamId, services);
        }
    }

    private async Task HandleSpeechEvent(WebSocket ws, string conversationId, JObject json, IServiceProvider services)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // ConversationRelay may use different field names - check multiple possibilities
            var speechResult = json["speech_result"]?.ToString() ??
                              json["text"]?.ToString() ??
                              json["transcript"]?.ToString() ??
                              json["speech"]?.ToString();

            var callSid = json["call_sid"]?.ToString() ??
                         json["callSid"]?.ToString() ??
                         json["sessionId"]?.ToString();

            // Track interruption-related data
            var duringAgentSpeech = json["during_agent_speech"]?.Value<bool>();
            var interrupted = json["interrupted"]?.Value<bool>();
            var partialResult = json["partial"]?.Value<bool>();
            var confidence = json["confidence"]?.Value<double>();

            Logger.Info($"[WS-INTERRUPT] Speech event received - conversationId={conversationId}, text='{speechResult}', confidence={confidence}, duringAgentSpeech={duringAgentSpeech}, interrupted={interrupted}");

            if (string.IsNullOrEmpty(speechResult))
            {
                Logger.Warn($"[WS] HandleSpeechEvent - EMPTY speech result for conversationId={conversationId}, fullJson={json}");
                return;
            }

            var trimmedSpeech = speechResult.Trim();
            var isSingleDigit = trimmedSpeech.Length == 1 && char.IsDigit(trimmedSpeech[0]);

            if (isSingleDigit)
            {
                Logger.Info($"[WS-INTERRUPT] Single digit detected - conversationId={conversationId}, digit='{trimmedSpeech}' (bypassing filters)");
            }
            else
            {
                if (confidence.HasValue && confidence.Value < 0.5)
                {
                    Logger.Warn($"[WS-INTERRUPT-FILTERED] Low confidence - conversationId={conversationId}, text='{speechResult}', confidence={confidence.Value:F2}, duringAgentSpeech={duringAgentSpeech}");
                    return;
                }

                if (trimmedSpeech.Length < 2)
                {
                    Logger.Warn($"[WS-INTERRUPT-FILTERED] Too short - conversationId={conversationId}, text='{speechResult}', duringAgentSpeech={duringAgentSpeech}");
                    return;
                }

                var falsePositives = new[] { "uh", "um", "mhm", "hmm", "ah", "er", ".", "..", "..." };
                if (falsePositives.Contains(trimmedSpeech.ToLower()))
                {
                    Logger.Warn($"[WS-INTERRUPT-FILTERED] False positive - conversationId={conversationId}, text='{speechResult}', duringAgentSpeech={duringAgentSpeech}");
                    return;
                }
            }

            Logger.Info($"[WS-INTERRUPT-ACCEPTED] Processing speech - conversationId={conversationId}, text='{speechResult}', confidence={confidence:F2}, duringAgentSpeech={duringAgentSpeech}, interrupted={interrupted}");

            using var scope = services.CreateScope();
            var twilioVoiceService = scope.ServiceProvider.GetRequiredService<ITwilioVoiceService>();
            var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

            Logger.Info($"[WS] HandleSpeechEvent - loading conversation from database with Includes");
            var conversation = await context.Conversations
                .Include(c => c.Contact)
                .Include(c => c.WorkflowJobs)  // Collection property - WorkflowJob is computed from this
                .Include(c => c.AutomationJob)  // Direct navigation property
                    .ThenInclude(aj => aj.AIConfiguration)
                .FirstOrDefaultAsync(c => c.Id == long.Parse(conversationId));

            if (conversation == null)
            {
                Logger.Error($"[WS] HandleSpeechEvent - conversation {conversationId} NOT FOUND in database");
                var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);
                await SendTtsMessage(ws, "I'm sorry, there was an error with your request.", siteId, teamId, services);
                return;
            }

            Logger.Info($"[WS] HandleSpeechEvent - loaded conversation: id={conversation.Id}, contactId={conversation.Contact?.Id}");

            // Process the input using the service
            var serviceStartTime = DateTime.UtcNow;
            var result = await twilioVoiceService.HandleInput(speechResult, conversation);
            var serviceElapsed = (DateTime.UtcNow - serviceStartTime).TotalMilliseconds;

            Logger.Info($"[WS] HandleSpeechEvent - HandleInput returned result='{result}' in {serviceElapsed}ms");

            var newMessages = await GetUnprocessedBotMessagesFromDb(conversationId, context);
            Logger.Info($"[WS] HandleSpeechEvent - found {newMessages.Count} bot messages to send");

            for (int i = 0; i < newMessages.Count; i++)
            {
                var message = newMessages[i];
                var isLastMessage = i == newMessages.Count - 1;
                var isFinalMessage = result == "complete" && isLastMessage;

                Logger.Info($"[WS] HandleSpeechEvent - sending TTS: '{message.Text}' (isLastMessage={isLastMessage}, isFinalMessage={isFinalMessage})");
                await SendTtsMessage(ws, message.Text, conversation.SiteId, conversation.TeamId, services, isFinalMessage);

                await Task.Delay(500);
            }

            if (result == "complete")
            {

                if (newMessages.Count > 0)
                {
                    var lastMessage = newMessages.Last();
                    var speechDuration = CalculateSpeechDuration(lastMessage.Text);
                    Logger.Info($"[WS] HandleSpeechEvent - waiting {speechDuration}ms for AI to finish speaking before closing");

                    var waitStart = DateTime.UtcNow;
                    while ((DateTime.UtcNow - waitStart).TotalMilliseconds < speechDuration)
                    {
                        if (ws.State != WebSocketState.Open)
                        {
                            Logger.Info($"WebSocket closed during speech delay for conversation {conversationId}");
                            break;
                        }
                        await Task.Delay(100);
                    }

                }
            }

            if (result == "complete" || result == "error")
            {

                Logger.Info($"Conversation {conversationId} - closing conversation and WebSocket (status: {result})");
                await CloseVelaroConversation(conversationId, services);

                if (ws.State == WebSocketState.Open)
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Conversation completed", CancellationToken.None);
                }
            }

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] HandleSpeechEvent END - conversationId={conversationId}, result={result}, messageseSent={newMessages.Count}, elapsed={elapsed}ms");
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[WS] HandleSpeechEvent EXCEPTION - conversationId={conversationId}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);
            await SendTtsMessage(ws, "I'm sorry, I encountered an error processing your request.", siteId, teamId, services);
        }
    }

    private async Task HandleDtmfEvent(WebSocket ws, string conversationId, JObject json, IServiceProvider services)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // ConversationRelay DTMF events may use different field names
            var dtmfDigit = json["dtmf"]?.ToString() ??
                           json["digit"]?.ToString() ??
                           json["key"]?.ToString();

            var callSid = json["call_sid"]?.ToString() ??
                         json["callSid"]?.ToString() ??
                         json["sessionId"]?.ToString();

            // Track interruption-related data for DTMF input
            var duringAgentSpeech = json["during_agent_speech"]?.Value<bool>();
            var interrupted = json["interrupted"]?.Value<bool>();

            Logger.Info($"[WS-INTERRUPT] DTMF event received - conversationId={conversationId}, digit='{dtmfDigit}', duringAgentSpeech={duringAgentSpeech}, interrupted={interrupted}");

            if (string.IsNullOrEmpty(dtmfDigit))
            {
                Logger.Warn($"[WS-INTERRUPT-FILTERED] Empty DTMF digit - conversationId={conversationId}");
                return;
            }

            Logger.Info($"[WS-INTERRUPT-ACCEPTED] Processing DTMF - conversationId={conversationId}, digit='{dtmfDigit}', duringAgentSpeech={duringAgentSpeech}");

            // Call the service directly to process the DTMF input
            using var scope = services.CreateScope();
            var twilioVoiceService = scope.ServiceProvider.GetRequiredService<ITwilioVoiceService>();
            var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

            // Get the conversation with all required relationships
            Logger.Info($"[WS] HandleDtmfEvent - loading conversation from database with Includes");
            var conversation = await context.Conversations
                .Include(c => c.Contact)
                .Include(c => c.WorkflowJobs)  // Collection property - WorkflowJob is computed from this
                .Include(c => c.AutomationJob)  // Direct navigation property
                    .ThenInclude(aj => aj.AIConfiguration)
                .FirstOrDefaultAsync(c => c.Id == long.Parse(conversationId));

            if (conversation == null)
            {
                Logger.Error($"[WS] HandleDtmfEvent - conversation {conversationId} NOT FOUND in database");
                var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);
                await SendTtsMessage(ws, "I'm sorry, there was an error with your request.", siteId, teamId, services);
                return;
            }

            Logger.Info($"[WS] HandleDtmfEvent - loaded conversation: id={conversation.Id}");

            // Process the DTMF digit using the service (same as speech input)
            var serviceStartTime = DateTime.UtcNow;
            var result = await twilioVoiceService.HandleInput(dtmfDigit, conversation);
            var serviceElapsed = (DateTime.UtcNow - serviceStartTime).TotalMilliseconds;

            Logger.Info($"[WS] HandleDtmfEvent - HandleInput returned result='{result}' in {serviceElapsed}ms");

            // Get new bot messages after processing
            var newMessages = await GetUnprocessedBotMessagesFromDb(conversationId, context);
            Logger.Info($"[WS] HandleDtmfEvent - found {newMessages.Count} bot messages to send");

            for (int i = 0; i < newMessages.Count; i++)
            {
                var message = newMessages[i];
                var isLastMessage = i == newMessages.Count - 1;
                var isFinalMessage = result == "complete" && isLastMessage;

                Logger.Info($"[WS] HandleDtmfEvent - sending TTS: '{message.Text}' (isLastMessage={isLastMessage}, isFinalMessage={isFinalMessage})");
                await SendTtsMessage(ws, message.Text, conversation.SiteId, conversation.TeamId, services, isFinalMessage);

                // Small delay between messages
                await Task.Delay(500);
            }

            if (result == "complete")
            {

                if (newMessages.Count > 0)
                {
                    var lastMessage = newMessages.Last();
                    var speechDuration = CalculateSpeechDuration(lastMessage.Text);
                    Logger.Info($"[WS] HandleDtmfEvent - waiting {speechDuration}ms for AI to finish speaking before closing");

                    var waitStart = DateTime.UtcNow;
                    while ((DateTime.UtcNow - waitStart).TotalMilliseconds < speechDuration)
                    {
                        if (ws.State != WebSocketState.Open)
                        {
                            Logger.Info($"WebSocket closed during speech delay for conversation {conversationId}");
                            break;
                        }
                        await Task.Delay(100);
                    }
                }
            }

            if (result == "complete" || result == "error")
            {

                Logger.Info($"Conversation {conversationId} - closing conversation and WebSocket (status: {result})");
                await CloseVelaroConversation(conversationId, services);

                if (ws.State == WebSocketState.Open)
                {
                    await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Conversation completed", CancellationToken.None);
                }
            }

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] HandleDtmfEvent END - conversationId={conversationId}, result={result}, messagesSent={newMessages.Count}, elapsed={elapsed}ms");
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[WS] HandleDtmfEvent EXCEPTION - conversationId={conversationId}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);
            await SendTtsMessage(ws, "I'm sorry, I encountered an error processing your selection.", siteId, teamId, services);
        }
    }

    private async Task HandleStatusEvent(WebSocket ws, string conversationId, JObject json, IServiceProvider services)
    {
        try
        {
            var callStatus = json["call_status"]?.ToString() ??
                            json["callStatus"]?.ToString() ??
                            json["status"]?.ToString();

            Logger.Info($"[WS] HandleStatusEvent - conversationId={conversationId}, callStatus='{callStatus}', fullJson={json}");

            // Check for various call ending statuses
            if (callStatus == "ended" || callStatus == "completed" ||
                callStatus == "canceled" || callStatus == "failed" ||
                callStatus == "busy" || callStatus == "no-answer")
            {
                Logger.Info($"[WS] HandleStatusEvent - CALL ENDED for conversationId={conversationId}, status='{callStatus}', closing Velaro conversation");

                // Close the Velaro conversation when the call ends
                await CloseVelaroConversation(conversationId, services);

                try
                {
                    if (ws.State == WebSocketState.Open)
                    {
                        Logger.Info($"[WS] HandleStatusEvent - closing WebSocket for conversationId={conversationId}");
                        await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Call ended", CancellationToken.None);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warn($"[WS] HandleStatusEvent - error closing WebSocket for conversationId={conversationId}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"[WS] HandleStatusEvent EXCEPTION - conversationId={conversationId}, error={ex.Message}, stackTrace={ex.StackTrace}");
        }
    }

    private async Task CloseVelaroConversation(string conversationId, IServiceProvider services)
    {
        Logger.Info($"[WS] CloseVelaroConversation BEGIN - conversationId={conversationId}");

        try
        {
            int siteId;
            long convId;
            string contactPhone;
            bool shouldResolve;

            // First scope: Check if conversation needs closing and update EndTimestamp
            using (var scope = services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

                var conversation = await context.Conversations.Include(conversationBase => conversationBase.Contact)
                    .FirstOrDefaultAsync(c => c.Id == long.Parse(conversationId));

                if (conversation != null && conversation.EndTimestamp == null)
                {
                    // Capture values we need
                    siteId = conversation.SiteId;
                    convId = conversation.Id;
                    contactPhone = conversation.Contact?.Phone;
                    shouldResolve = true;

                    Logger.Info($"[WS] CloseVelaroConversation - closing conversationId={conversationId}, contactPhone={contactPhone}");

                    // End the conversation
                    conversation.EndTimestamp = DateTime.UtcNow;
                    await context.SaveChangesAsync();
                }
                else
                {
                    Logger.Info($"[WS] CloseVelaroConversation - conversationId={conversationId} already closed or not found (EndTimestamp={conversation?.EndTimestamp})");
                    shouldResolve = false;
                    siteId = 0;
                    convId = 0;
                    contactPhone = null;
                }
            } // DbContext disposed here

            // Second scope: Call ResolveAsync with a fresh DbContext (no tracking conflicts)
            if (shouldResolve)
            {
                using var resolveScope = services.CreateScope();
                var conversationService = resolveScope.ServiceProvider.GetRequiredService<ConversationService>();

                try
                {
                    await conversationService.ResolveAsync(
                        siteId,
                        convId,
                        null, // No specific user for this case
                        "Call ended", $"Call with {contactPhone}");
                    Logger.Info($"[WS] CloseVelaroConversation - successfully resolved conversationId={conversationId}");
                }
                catch (Exception ex)
                {
                    Logger.Error($"[WS] CloseVelaroConversation - ResolveAsync failed for conversationId={conversationId}: {ex.Message}");
                    // The direct database update above should still work as a fallback
                }
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"[WS] CloseVelaroConversation EXCEPTION - conversationId={conversationId}, error={ex.Message}, stackTrace={ex.StackTrace}");
        }
    }

    private async Task SendInitialMessages(WebSocket ws, string conversationId, IServiceProvider services)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[WS] SendInitialMessages BEGIN - conversationId={conversationId}");

        try
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

            // Get site/team info for pronunciation rules
            var (siteId, teamId) = await GetConversationSiteInfoAsync(conversationId, services);

            // Retry logic to handle race condition where workflow background job
            // hasn't finished creating the initial "Ask a Question" message yet
            List<Message> messages = null;
            const int maxRetries = 5;
            const int retryDelayMs = 500;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                messages = await GetUnprocessedBotMessagesFromDb(conversationId, context);

                if (messages.Count > 0)
                {
                    Logger.Info($"[WS] SendInitialMessages - found {messages.Count} messages on attempt {attempt} for conversationId={conversationId}");
                    break;
                }

                if (attempt < maxRetries)
                {
                    Logger.Info($"[WS] SendInitialMessages - no messages yet, waiting {retryDelayMs}ms (attempt {attempt}/{maxRetries}) for conversationId={conversationId}");
                    await Task.Delay(retryDelayMs);
                }
            }

            if (messages == null || messages.Count == 0)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Warn($"[WS] SendInitialMessages - NO messages found after {maxRetries} attempts for conversationId={conversationId}, elapsed={elapsed}ms - workflow may not be configured");
                await SendTtsMessage(ws, "Hello, thank you for calling. Please hold while we connect you.", siteId, teamId, services);
                return;
            }

            foreach (var message in messages)
            {
                Logger.Info($"[WS] SendInitialMessages - sending TTS: '{message.Text}' for conversationId={conversationId}");
                await SendTtsMessage(ws, message.Text, siteId, teamId, services);

                // Small delay between messages
                await Task.Delay(500);
            }

            var totalElapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[WS] SendInitialMessages END - conversationId={conversationId}, messagesSent={messages.Count}, elapsed={totalElapsed}ms");
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[WS] SendInitialMessages EXCEPTION - conversationId={conversationId}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
        }
    }

    private async Task<List<Message>> GetUnprocessedBotMessagesFromDb(string conversationId, MessagingContext context)
    {
        try
        {
            if (context == null)
            {
                Logger.Warn($"GetUnprocessedBotMessages - null DB context for conversationId={conversationId}");
                return new List<Message>();
            }

            if (!long.TryParse(conversationId, out var conversationIdLong))
            {
                Logger.Warn($"GetUnprocessedBotMessages - invalid conversationId format: {conversationId}");
                return new List<Message>();
            }

            var lastContactMessageTime = await context.Messages
                .Where(m => m.ConversationBaseId == conversationIdLong && m.Type == MessageType.Contact)
                .OrderByDescending(m => m.Timestamp)
                .Select(m => m.Timestamp)
                .FirstOrDefaultAsync();

            var messages = await context.Messages
                .Where(m => m.ConversationBaseId == conversationIdLong
                            && m.Type == MessageType.Bot
                            && m.Timestamp > lastContactMessageTime)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            Logger.Info($"GetUnprocessedBotMessages for conversation {conversationId}: found {messages.Count} messages since {lastContactMessageTime}");

            return messages;
        }
        catch (Exception ex)
        {
            // Friendly handling: log the error for diagnostics and return an empty list so the caller can continue gracefully.
            Logger.Error($"GetUnprocessedBotMessages EXCEPTION - conversationId={conversationId}, error={ex.Message}, stackTrace={ex.StackTrace}");
            return new List<Message>();
        }
    }

    private async Task SendWebSocketMessage(WebSocket ws, object message)
    {
        // Check if WebSocket is still open before sending
        if (ws.State != WebSocketState.Open)
        {
            Logger.Warn($"Cannot send message - WebSocket is {ws.State}");
            return;
        }

        var json = JsonConvert.SerializeObject(message);
        var bytes = Encoding.UTF8.GetBytes(json);
        Logger.Info($"Sending WebSocket message: {json}");

        try
        {
            await ws.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);
        }
        catch (WebSocketException ex)
        {
            Logger.Warn($"WebSocket send failed (caller likely hung up): {ex.Message}");
        }
    }

    private async Task SendTtsMessage(WebSocket ws, string text, int siteId, int? teamId, IServiceProvider services, bool isFinalMessage = false)
    {
        var sendStartTime = DateTime.UtcNow;

        // Clean the text for TTS - remove URLs and make it speech-friendly
        var cleanText = CleanTextForTts(text);

        // Normalize for proper pronunciation using database-driven pronunciation rules
        cleanText = await NormalizeTTSOutputAsync(cleanText, siteId, teamId, services);

        // Calculate estimated speech duration for tracking
        var estimatedDuration = CalculateSpeechDuration(cleanText);

        // ConversationRelay expects text token format for TTS messages
        // For the final message in a conversation (goodbye), make it non-interruptible
        // so the user hears the complete message even if they try to interrupt
        var message = new
        {
            type = "text",
            token = cleanText,
            last = true,
            interruptible = !isFinalMessage,  // Final messages cannot be interrupted
            preemptible = false
        };

        Logger.Info($"[WS-TTS-SEND] Sending TTS - text='{cleanText}', interruptible={!isFinalMessage}, estimatedDuration={estimatedDuration}ms, timestamp={sendStartTime:HH:mm:ss.fff}");
        await SendWebSocketMessage(ws, message);
    }

    /// <summary>
    /// Calculates estimated speech duration in milliseconds based on text length.
    /// Uses average speaking rate of ~150 words per minute (2.5 words per second).
    /// Adds buffer time for processing and transmission.
    /// </summary>
    private int CalculateSpeechDuration(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        // Count words (split by whitespace)
        var wordCount = text.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

        // Average speaking rate: ~150 words per minute = 2.5 words per second = 400ms per word
        var baseDuration = wordCount * 400;

        // Add buffer: 500ms for TTS processing + network latency + 1000ms safety margin
        var bufferTime = 1500;

        return baseDuration + bufferTime;
    }

    private string CleanTextForTts(string text)
    {
        try
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Pattern to match markdown links [title](url) and replace with just the title
            var markdownLinkPattern = @"\[([^\]]*)\]\([^)]+\)";
            text = Regex.Replace(text, markdownLinkPattern, "$1", RegexOptions.IgnoreCase);

            // Pattern to match bare URLs and replace with generic text
            var urlPattern = @"https?://[^\s]+";
            text = Regex.Replace(text, urlPattern, "the link", RegexOptions.IgnoreCase);

            // Clean up extra spaces that might be left from URL removal
            text = Regex.Replace(text, @"\s+", " ").Trim();

            return text;
        }
        catch (Exception ex)
        {
            Logger.Error($"CleanTextForTts EXCEPTION - error={ex.Message}, stackTrace={ex.StackTrace}");
            // Return original text if cleaning fails
            return text ?? string.Empty;
        }
    }

    private async Task<string> NormalizeTTSOutputAsync(string output, int siteId, int? teamId, IServiceProvider services)
    {
        try
        {
            if (string.IsNullOrEmpty(output))
                return output;

            using var scope = services.CreateScope();
            var pronunciationService = scope.ServiceProvider.GetRequiredService<IPronunciationNormalizationService>();

            return await pronunciationService.NormalizeTTSOutputAsync(output, siteId, teamId);
        }
        catch (Exception ex)
        {
            Logger.Error($"NormalizeTTSOutputAsync EXCEPTION - siteId={siteId}, error={ex.Message}, stackTrace={ex.StackTrace}");
            // Return original output if normalization fails
            return output ?? string.Empty;
        }
    }

    /// <summary>
    /// Helper method to get SiteId and TeamId from a conversation ID.
    /// Returns (0, null) on error to use global pronunciation rules.
    /// </summary>
    private async Task<(int siteId, int? teamId)> GetConversationSiteInfoAsync(string conversationId, IServiceProvider services)
    {
        try
        {
            if (!long.TryParse(conversationId, out var conversationIdLong))
            {
                Logger.Warn($"GetConversationSiteInfoAsync - invalid conversationId format: {conversationId}");
                return (0, null);
            }

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

            var conversation = await context.Conversations
                .Where(c => c.Id == conversationIdLong)
                .Select(c => new { c.SiteId, c.TeamId })
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                Logger.Warn($"GetConversationSiteInfoAsync - conversation {conversationId} not found");
                return (0, null);
            }

            return (conversation.SiteId, conversation.TeamId);
        }
        catch (Exception ex)
        {
            Logger.Error($"GetConversationSiteInfoAsync EXCEPTION - conversationId={conversationId}, error={ex.Message}");
            return (0, null); // Return default on error
        }
    }

    private bool ValidateTwilioSignature(HttpContext ctx)
    {
        try
        {
            // For WebSocket requests, the header name is lowercase
            var signature = ctx.Request.Headers["x-twilio-signature"].FirstOrDefault();
            if (string.IsNullOrEmpty(signature))
            {
                // Also check for standard casing as fallback
                signature = ctx.Request.Headers["X-Twilio-Signature"].FirstOrDefault();
                if (string.IsNullOrEmpty(signature))
                {
                    Logger.Warn("No Twilio signature header found in WebSocket request");

                    // Log all headers for debugging
                    Logger.Info("Available headers:");
                    foreach (var header in ctx.Request.Headers)
                    {
                        Logger.Info($"  {header.Key}: {header.Value}");
                    }

                    // For development/testing with ngrok, you might need to temporarily bypass
                    // TODO: Remove this bypass in production!
                    if (AppSettings.AspNetCoreEnvironment == "Development")
                    {
                        Logger.Warn("DEVELOPMENT MODE: Bypassing Twilio signature validation for WebSocket");
                        return true;
                    }

                    return false;
                }
            }

            // Get Twilio Auth Token from configuration
            var authToken = AppSettings.TwilioAuthToken;
            if (string.IsNullOrEmpty(authToken))
            {
                Logger.Error("Twilio Auth Token not configured - cannot validate signature");
                return false;
            }

            // For ngrok URLs, we need to use the actual public URL that Twilio sees
            var scheme = ctx.Request.Scheme;
            var host = ctx.Request.Host.ToString();

            // Check for X-Forwarded headers (common with proxies/ngrok)
            if (ctx.Request.Headers.ContainsKey("X-Forwarded-Proto"))
            {
                scheme = ctx.Request.Headers["X-Forwarded-Proto"].FirstOrDefault() ?? scheme;
            }

            if (ctx.Request.Headers.ContainsKey("X-Forwarded-Host"))
            {
                host = ctx.Request.Headers["X-Forwarded-Host"].FirstOrDefault() ?? host;
            }

            // Build the URL that Twilio actually signed
            var path = ctx.Request.Path.Value;
            var queryString = ctx.Request.QueryString.Value ?? "";

            // Try multiple URL variations that Twilio might have signed
            var urlVariations = new List<string>();

            // Standard URL
            urlVariations.Add($"{scheme}://{host}{path}{queryString}");

            // With trailing slash
            if (!path.EndsWith("/"))
            {
                urlVariations.Add($"{scheme}://{host}{path}/{queryString}");
            }

            // WebSocket URLs might use wss:// instead of https://
            if (scheme == "https")
            {
                urlVariations.Add($"wss://{host}{path}{queryString}");
                if (!path.EndsWith("/"))
                {
                    urlVariations.Add($"wss://{host}{path}/{queryString}");
                }
            }

            // Use Twilio's RequestValidator
            var validator = new RequestValidator(authToken);

            // For WebSocket handshake, there's typically no POST body
            var parameters = new Dictionary<string, string>();

            // Try validation with each URL variation
            foreach (var url in urlVariations)
            {
                Logger.Info($"Trying signature validation with URL: {url}");
                if (validator.Validate(url, parameters, signature))
                {
                    Logger.Info($"Signature validated successfully with URL: {url}");
                    return true;
                }
            }

            Logger.Warn($"Twilio signature validation failed for all URL variations");
            Logger.Warn($"Signature received: {signature}");

            // For development/testing, you might need to temporarily bypass
            // TODO: Remove this bypass in production!
            if (AppSettings.AspNetCoreEnvironment == "Development")
            {
                Logger.Warn("DEVELOPMENT MODE: Bypassing failed Twilio signature validation");
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error validating Twilio signature: {ex.Message}");
            return false;
        }
    }

    private async Task<bool> ValidateConversationForVoice(string conversationId, IServiceProvider services)
    {
        try
        {
            if (!long.TryParse(conversationId, out var conversationIdLong))
            {
                Logger.Warn($"Invalid conversation ID format: {conversationId}");
                return false;
            }

            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MessagingContext>();

            // First check if it's a Conversation (not just ConversationBase)
            var conversationBase = await context.ConversationBases
                .FirstOrDefaultAsync(c => c.Id == conversationIdLong);

            if (conversationBase == null)
            {
                Logger.Warn($"Conversation {conversationId} not found");
                return false;
            }

            // Check if it's actually a Conversation type (not Call or other types)
            if (!(conversationBase.Type is ConversationBaseType.Conversation))
            {
                Logger.Warn($"Conversation {conversationId} is not a regular Conversation type");
                return false;
            }

            // Now query as Conversation type to access WorkflowJob and AutomationJob
            var conversation = await context.Conversations
                .FirstOrDefaultAsync(c => c.Id == conversationIdLong);

            if (conversation == null)
            {
                Logger.Warn($"Conversation {conversationId} not found as Conversation type");
                return false;
            }

            // Check if conversation is active
            if (conversation.EndTimestamp != null)
            {
                Logger.Warn($"Conversation {conversationId} is already ended");
                return false;
            }

            // Check if conversation has voice capability (workflow or automation)
            if (conversation.WorkflowJob == null && conversation.AutomationJob == null)
            {
                Logger.Warn($"Conversation {conversationId} has no voice workflow or automation");
                return false;
            }

            // Check if conversation was created recently (within last 5 minutes)
            // This prevents replay attacks on old conversations
            if (conversation.StartTimestamp < DateTime.UtcNow.AddMinutes(-5))
            {
                Logger.Warn($"Conversation {conversationId} is too old (created at {conversation.StartTimestamp})");
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            Logger.Error($"Error validating conversation {conversationId}: {ex.Message}");
            return false;
        }
    }

    private async Task SendHintsUpdate(WebSocket ws, string hints)
    {
        try
        {
            if (string.IsNullOrEmpty(hints))
                return;

            // ConversationRelay supports dynamic hint updates via WebSocket
            var message = new
            {
                type = "update_hints",
                hints = hints
            };

            await SendWebSocketMessage(ws, message);
            Logger.Info($"Updated speech recognition hints: {hints}");
        }
        catch (Exception ex)
        {
            Logger.Error($"SendHintsUpdate EXCEPTION - error={ex.Message}, stackTrace={ex.StackTrace}");
            // Don't throw - this is a non-critical enhancement feature
        }
    }
    private string GetHintsForCurrentNode(Velaro.Messaging.Data.Conversations.Conversation conversation)
    {
        try
        {
            if (conversation.WorkflowJob == null)
                return "";

            var nodes = JsonConvert.DeserializeObject<Dictionary<int, WorkflowNode>>(
                conversation.WorkflowJob.WorkflowNodesBlob);

            if (!nodes.TryGetValue(conversation.WorkflowJob.CurrentNodeId, out var currentNode))
                return "";

            if (currentNode.Options == null || currentNode.Options.Length == 0)
                return "";

            return string.Join(", ", currentNode.Options.Select(x => x.Label));
        }
        catch (Exception ex)
        {
            Logger.Error($"GetHintsForCurrentNode EXCEPTION - conversationId={conversation?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            // Return empty string if hints retrieval fails
            return string.Empty;
        }
    }
}


/* ───────── extension helper (same file or separate) ───────── */
public static class RelayWebSocketExtensions
{
    public static IApplicationBuilder UseConversationRelay(
        this IApplicationBuilder app) =>
        app.UseMiddleware<RelayWebSocketMiddleware>();
}
