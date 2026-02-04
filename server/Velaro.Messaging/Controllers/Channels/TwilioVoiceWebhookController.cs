using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Twilio.AspNet.Common;
using Twilio.AspNet.Core;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Services;
using Velaro.Shared;
using Velaro.Shared.Services;
using Task = System.Threading.Tasks.Task;

namespace Velaro.Messaging.Controllers.Channels
{
    public class TwilioVoiceWebhookController(
        ITwilioVoiceService twilioVoiceService,
        MessagingContext context,
        ITwilioVoiceService twilioIvrService,
        IConfiguration configuration,
        IIVRErrorHandlingService errorHandlingService)
        : TwilioController
    {
        private static readonly ILoggingService Logger = new LoggingService<TwilioVoiceWebhookController>();


        [HttpPost, Route("twilio/webhook/voice/start")]
        public async Task<TwiMLResult> Start(VoiceRequest request)
        {
            var startTime = DateTime.UtcNow;
            Logger.Info($"[IVR-CTRL] Start BEGIN - From={request.From}, To={request.To}, CallSid={request.CallSid}");

            var response = new VoiceResponse();

            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

                // Create conversation first without modifying the response
                var conversation = await twilioVoiceService.StartConversationAsync(
                    response, request.To, request.From, request.CallSid, ipAddress);

                Logger.Info($"[IVR-CTRL] Start - conversation created: id={conversation.Id}, workflowJobId={conversation.WorkflowJob?.Id}, automationJobId={conversation.AutomationJob?.Id}");

                if (conversation.WorkflowJob != null || conversation.AutomationJob != null)
                {
                    var connect = new Connect();

                    // Get WebSocket URL with conversation and call information
                    var wsDomain = AppSettings.MessagingApiUrl.Replace("https://", "wss://");
                    var wsUrl = $"{wsDomain}/ws/elevenlabs/{conversation.Id}";
                    Logger.Info($"[IVR-CTRL] Start - WebSocket URL: {wsUrl}");

                    // Get the welcome greeting for this conversation
                    var welcomeGreeting = await twilioVoiceService.GetWelcomeGreetingAsync(conversation);
                    Logger.Info($"[IVR-CTRL] Start - welcomeGreeting: '{welcomeGreeting ?? "(null - workflow will provide)"}'");

                    var integration = await context.TwilioIntegrations
                        .Include(ti => ti.IVRVoiceConfiguration)
                        .FirstOrDefaultAsync(x => x.PhoneNumber == request.To && x.IsIvr);

                    var voiceConfig = integration?.IVRVoiceConfiguration;
                    if (voiceConfig != null)
                    {
                        Logger.Info($"[IVR-CTRL] Start - loaded voice config: id={voiceConfig.Id}, name='{voiceConfig.Name}'");
                    }
                    else
                    {
                        Logger.Info($"[IVR-CTRL] Start - no voice config found for integration, using appsettings fallback");
                    }

                    var relay = CreateElevenLabsConversationRelay(wsUrl, welcomeGreeting, voiceConfig);

                    relay.Parameter("conversationId", conversation.Id.ToString());
                    relay.Parameter("callSid", request.CallSid);
                    relay.Parameter("language", "en-US");

                    connect.Append(relay);
                    response.Append(connect);

                    var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                    var twiml = response.ToString();
                    Logger.Info($"[IVR-CTRL] Start END (success) - conversationId={conversation.Id}, elapsed={elapsed}ms");
                    Logger.Info($"[IVR-CTRL] Start TwiML response: {twiml}");
                }
                else
                {
                    Logger.Warn($"[IVR-CTRL] Start - NO workflow or automation job found for conversationId={conversation.Id}. Returning error message to caller.");

                    // Use error handling service to handle NO_WORKFLOW error
                    await errorHandlingService.HandleErrorAsync(
                        response,
                        IVRErrorCategory.NO_WORKFLOW,
                        conversation.SiteId,
                        conversation.TeamId,
                        conversation,
                        additionalContext: "No workflow or automation job configured for this IVR integration");

                    var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                    Logger.Info($"[IVR-CTRL] Start END (no workflow) - conversationId={conversation.Id}, elapsed={elapsed}ms");
                }
            }
            catch (Exception ex)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[IVR-CTRL] Start EXCEPTION - From={request.From}, To={request.To}, CallSid={request.CallSid}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");

                // Create a NEW response to avoid TwiML schema validation errors
                // (the existing response might already have Connect verbs that conflict with Say/Hangup)
                var errorResponse = new VoiceResponse();

                // Try to find the conversation to get siteId and teamId
                try
                {
                    var conversation = await context.Conversations
                        .Include(c => c.Contact)
                        .Where(c => c.Source == "TwilioIVR" &&
                                   c.StartTimestamp >= startTime.AddSeconds(-5) &&
                                   c.StartTimestamp <= startTime.AddSeconds(5))
                        .OrderByDescending(c => c.StartTimestamp)
                        .FirstOrDefaultAsync(c => c.Contact.Phone == request.From);

                    if (conversation != null)
                    {
                        // Use error handling service with conversation context
                        await errorHandlingService.HandleErrorAsync(
                            errorResponse,
                            IVRErrorCategory.SYSTEM_ERROR,
                            conversation.SiteId,
                            conversation.TeamId,
                            conversation,
                            ex,
                            $"Start webhook exception for CallSid={request.CallSid}");
                    }
                    else
                    {
                        Logger.Warn($"[IVR-CTRL] Start - could not find conversation to persist error: From={request.From}, To={request.To}, CallSid={request.CallSid}");

                        // Use error handling service without conversation context (default to siteId=0)
                        await errorHandlingService.HandleErrorAsync(
                            errorResponse,
                            IVRErrorCategory.SYSTEM_ERROR,
                            0, // Global default
                            null,
                            null,
                            ex,
                            $"Start webhook exception (no conversation found) for CallSid={request.CallSid}");
                    }
                }
                catch (Exception dbEx)
                {
                    Logger.Error($"[IVR-CTRL] Start - failed to handle error properly: {dbEx.Message}");

                    // Ultimate fallback
                    errorResponse.Say("We're sorry, we're experiencing technical difficulties. Please try your call again later.",
                        voice: Say.VoiceEnum.PollyMatthewNeural);
                    errorResponse.Hangup();
                }

                return new TwiMLResult(errorResponse);
            }

            return new TwiMLResult(response);
        }

        private ConversationRelay CreateElevenLabsConversationRelay(string wsUrl, string welcomeGreeting, IVRVoiceConfiguration voiceConfig = null)
        {
            try
            {
                string elevenLabsVoiceId;
                string elevenLabsModel;
                string elevenLabsSpeed;
                string elevenLabsStability;
                string elevenLabsSimilarity;
                string transcriptionProvider;
                string transcriptionLanguage;
                string speechModel;
                string hints;
                string interruptSensitivity;
                string interruptible;
                bool? reportInputDuringAgentSpeech;
                bool? dtmfDetection;
                int? speechTimeout;
                int? silenceDuration;
                int? maxSpeechTime;
                double? endOfSpeechTimeout;

                if (voiceConfig != null)
                {
                    Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - using database config: id={voiceConfig.Id}, name='{voiceConfig.Name}'");

                    elevenLabsVoiceId = voiceConfig.VoiceId ?? "21m00Tcm4TlvDq8ikWAM";
                    elevenLabsModel = NormalizeElevenLabsModel(voiceConfig.Model) ?? "turbo_v2_5";
                    elevenLabsSpeed = voiceConfig.Speed.ToString("F1") ?? "1.0";
                    elevenLabsStability = voiceConfig.Stability.ToString("F1") ?? "1.0";
                    elevenLabsSimilarity = voiceConfig.Similarity.ToString("F1") ?? "1.0";
                    transcriptionProvider = voiceConfig.TranscriptionProvider ?? "Deepgram";
                    transcriptionLanguage = voiceConfig.TranscriptionLanguage ?? "en-US";
                    speechModel = voiceConfig.SpeechModel ?? "nova-3-general";
                    hints = voiceConfig.VocabularyHints ?? "matrix, velaro, API, webhook";
                    interruptSensitivity = voiceConfig.InterruptSensitivity ?? "low";
                    interruptible = voiceConfig.Interruptible ?? "false";
                    reportInputDuringAgentSpeech = voiceConfig.ReportInputDuringAgentSpeech ?? false;
                    dtmfDetection = voiceConfig.DtmfDetection ? true : false;
                    speechTimeout = voiceConfig.SpeechTimeout ?? 15;
                    silenceDuration = voiceConfig.SilenceDuration ?? 2000;
                    maxSpeechTime = voiceConfig.MaxSpeechTime ?? 180;
                    endOfSpeechTimeout = voiceConfig.EndOfSpeechTimeout ?? 3.5;
                }
                else
                {
                    Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - using appsettings fallback (no database config found)");

                    elevenLabsVoiceId = configuration["ElevenLabs:VoiceId"] ?? "21m00Tcm4TlvDq8ikWAM";
                    elevenLabsModel = configuration["ElevenLabs:Model"] ?? "turbo_v2_5";
                    elevenLabsSpeed = configuration["ElevenLabs:Speed"] ?? "1.0";
                    elevenLabsStability = configuration["ElevenLabs:Stability"] ?? "1.0";
                    elevenLabsSimilarity = configuration["ElevenLabs:Similarity"] ?? "1.0";
                    transcriptionProvider = configuration["ConversationRelay:TranscriptionProvider"] ?? "Deepgram";
                    transcriptionLanguage = configuration["ConversationRelay:TranscriptionLanguage"] ?? "en-US";
                    speechModel = configuration["ConversationRelay:SpeechModel"] ?? "nova-3-general";
                    hints = configuration["ConversationRelay:VocabularyHints"] ?? "matrix, velaro, API, webhook";
                    interruptSensitivity = configuration["ConversationRelay:InterruptSensitivity"] ?? "low";
                    interruptible = configuration["ConversationRelay:Interruptible"] ?? "false";
                    reportInputDuringAgentSpeech = bool.TryParse(configuration["ConversationRelay:ReportInputDuringAgentSpeech"],
                        out var parsedValue) ? parsedValue : false;

                    dtmfDetection = bool.TryParse(configuration["ConversationRelay:DtmfDetection"],
                        out var parsedDtmf) ? parsedDtmf : true;

                    // Speech detection timeout settings
                    speechTimeout = int.TryParse(configuration["ConversationRelay:SpeechTimeout"], out var parsedSpeechTimeout)
                        ? parsedSpeechTimeout : 15;
                    silenceDuration = int.TryParse(configuration["ConversationRelay:SilenceDuration"], out var parsedSilenceDuration)
                        ? parsedSilenceDuration : 2000;
                    maxSpeechTime = int.TryParse(configuration["ConversationRelay:MaxSpeechTime"], out var parsedMaxSpeechTime)
                        ? parsedMaxSpeechTime : 180;
                    endOfSpeechTimeout = double.TryParse(configuration["ConversationRelay:EndOfSpeechTimeout"], out var parsedEndOfSpeechTimeout)
                        ? parsedEndOfSpeechTimeout : 3.5;
                }

                Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - voiceId={elevenLabsVoiceId}, model={elevenLabsModel}, speed={elevenLabsSpeed}, stability={elevenLabsStability}, similarity={elevenLabsSimilarity}");
                Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - wsUrl={wsUrl}");
                Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - interruption settings - interruptSensitivity={interruptSensitivity}, interruptible={interruptible}, reportInputDuringAgentSpeech={reportInputDuringAgentSpeech}");
                Logger.Info($"[IVR-CTRL] CreateElevenLabsConversationRelay - speech detection - speechTimeout={speechTimeout}s, silenceDuration={silenceDuration}ms, maxSpeechTime={maxSpeechTime}s, endOfSpeechTimeout={endOfSpeechTimeout}s");

                var relay = new ConversationRelay(wsUrl)
                {
                    // Text-to-Speech (TTS) configuration
                    TtsProvider = "ElevenLabs",
                    Voice = elevenLabsVoiceId,  // Use only voice ID per Twilio XML schema

                    // Speech-to-Text (STT) configuration
                    TranscriptionProvider = transcriptionProvider,
                    TranscriptionLanguage = transcriptionLanguage,

                    // Vocabulary hints for custom terms
                    Hints = hints,

                    // Speech detection configuration
                    ReportInputDuringAgentSpeech = reportInputDuringAgentSpeech,
                    InterruptSensitivity = interruptSensitivity,
                    Interruptible = interruptible,
                    Preemptible = false,
                    PartialPrompts = false,

                    // DTMF configuration
                    DtmfDetection = dtmfDetection,
                };

                // Apply speech timeout parameters for slow speaker support
                if (speechTimeout.HasValue)
                {
                    relay.Parameter("speechTimeout", speechTimeout.Value.ToString());
                }

                if (silenceDuration.HasValue)
                {
                    relay.Parameter("silenceDuration", silenceDuration.Value.ToString());
                }

                if (maxSpeechTime.HasValue)
                {
                    relay.Parameter("maxSpeechTime", maxSpeechTime.Value.ToString());
                }

                if (endOfSpeechTimeout.HasValue)
                {
                    relay.Parameter("endOfSpeechTimeout", endOfSpeechTimeout.Value.ToString("F1"));
                }

                // Pass ElevenLabs TTS parameters to WebSocket handler
                relay.Parameter("elevenLabsModel", elevenLabsModel);
                relay.Parameter("elevenLabsSpeed", elevenLabsSpeed);
                relay.Parameter("elevenLabsStability", elevenLabsStability);
                relay.Parameter("elevenLabsSimilarity", elevenLabsSimilarity);

                // Set speech model for transcription
                if (!string.IsNullOrEmpty(speechModel))
                {
                    relay.SpeechModel = speechModel;
                }

                // Set welcome greeting if available
                if (!string.IsNullOrEmpty(welcomeGreeting))
                {
                    relay.WelcomeGreeting = welcomeGreeting;
                }

                return relay;
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-CTRL] CreateElevenLabsConversationRelay EXCEPTION - wsUrl={wsUrl}, error={ex.Message}, stackTrace={ex.StackTrace}");
                throw new InvalidOperationException("Failed to create conversation relay configuration. Please check your voice settings.", ex);
            }
        }

        [HttpPost, Route("twilio/webhook/voice/process-messages/{conversationId}")]
        public async Task<IActionResult> ProcessMessages(long conversationId)
        {
            var startTime = DateTime.UtcNow;
            Logger.Info($"[IVR-CTRL] ProcessMessages BEGIN - conversationId={conversationId}");

            try
            {
                var conversation = await context.Conversations
                    .FirstOrDefaultAsync(c => c.Id == conversationId);

                if (conversation == null)
                {
                    Logger.Warn($"[IVR-CTRL] ProcessMessages - conversation {conversationId} not found");
                    return NotFound($"Conversation {conversationId} not found");
                }


                // Get all unprocessed bot messages since last contact message
                var messages = await GetUnprocessedBotMessages(conversationId);
                Logger.Info($"[IVR-CTRL] ProcessMessages - found {messages.Count} unprocessed bot messages");

                if (messages.Any())
                {
                    // Return the messages as JSON for the WebSocket to process
                    var messageData = messages.Select(m => new
                    {
                        text = m.Text,
                        timestamp = m.Timestamp,
                        type = "bot_message"
                    }).ToList();

                    var hints = GetHintsForCurrentNode(conversation);
                    var expectingInput = ShouldExpectUserInput(conversation);
                    var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                    Logger.Info($"[IVR-CTRL] ProcessMessages END - conversationId={conversationId}, messageCount={messageData.Count}, hints='{hints}', expectingInput={expectingInput}, elapsed={elapsed}ms");

                    return Ok(new
                    {
                        conversationId = conversationId,
                        messages = messageData,
                        hints = hints,
                        expectingInput = expectingInput
                    });
                }

                var elapsedNoMessages = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Info($"[IVR-CTRL] ProcessMessages END (no messages) - conversationId={conversationId}, elapsed={elapsedNoMessages}ms");
                return Ok(new { conversationId = conversationId, messages = new List<object>() });
            }
            catch (Exception ex)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[IVR-CTRL] ProcessMessages EXCEPTION - conversationId={conversationId}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        [HttpPost, Route("twilio/webhook/voice/handle-input/{conversationId}")]
        public async Task<IActionResult> HandleVoiceInput(long conversationId, [FromBody] VoiceInputRequest request)
        {
            var startTime = DateTime.UtcNow;
            Logger.Info($"[IVR-CTRL] HandleVoiceInput BEGIN - conversationId={conversationId}, input='{request?.Input}', callSid={request?.CallSid}");

            try
            {
                var conversation = await context.Conversations
                    .Include(c => c.Contact)
                    .FirstOrDefaultAsync(c => c.Id == conversationId);

                if (conversation == null)
                {
                    Logger.Warn($"[IVR-CTRL] HandleVoiceInput - conversation {conversationId} not found");
                    return NotFound($"Conversation {conversationId} not found");
                }

                Logger.Info($"[IVR-CTRL] HandleVoiceInput - found conversation: contactId={conversation.Contact?.Id}");

                // Process the user input using the existing service
                var result = await twilioVoiceService.HandleInput(request.Input, conversation);
                Logger.Info($"[IVR-CTRL] HandleVoiceInput - service returned result: '{result}'");

                // Return status and any new messages
                var newMessages = await GetUnprocessedBotMessages(conversationId);
                var hints = GetHintsForCurrentNode(conversation);
                var expectingInput = result != "complete" && result != "error";

                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Info($"[IVR-CTRL] HandleVoiceInput END - conversationId={conversationId}, result={result}, newMessagesCount={newMessages.Count}, hints='{hints}', expectingInput={expectingInput}, elapsed={elapsed}ms");

                return Ok(new
                {
                    conversationId = conversationId,
                    status = result,
                    messages = newMessages.Select(m => new
                    {
                        text = m.Text,
                        timestamp = m.Timestamp,
                        type = "bot_message"
                    }).ToList(),
                    hints = hints,
                    expectingInput = expectingInput
                });
            }
            catch (Exception ex)
            {
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[IVR-CTRL] HandleVoiceInput EXCEPTION - conversationId={conversationId}, input='{request?.Input}', elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        private async Task<List<Message>> GetUnprocessedBotMessages(long conversationId)
        {
            try
            {
                var lastContactMessageTime = await context.Messages
                    .Where(m => m.ConversationBaseId == conversationId && m.Type == MessageType.Contact)
                    .OrderByDescending(m => m.Timestamp)
                    .Select(m => m.Timestamp)
                    .FirstOrDefaultAsync();

                return await context.Messages
                    .Where(m => m.ConversationBaseId == conversationId
                                && m.Type == MessageType.Bot
                                && m.Timestamp > lastContactMessageTime)
                    .OrderBy(m => m.Timestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-CTRL] GetUnprocessedBotMessages EXCEPTION - conversationId={conversationId}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Return empty list rather than throwing to prevent call failures
                return new List<Message>();
            }
        }

        private bool ShouldExpectUserInput(Velaro.Messaging.Data.Conversations.Conversation conversation)
        {
            try
            {
                // Check if conversation is still active and expecting input
                return conversation.EndTimestamp == null &&
                       (conversation.WorkflowJob != null || conversation.AutomationJob != null);
            }
            catch (Exception ex)
            {
                Logger.Error($"[IVR-CTRL] ShouldExpectUserInput EXCEPTION - conversationId={conversation?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Default to false to prevent hanging calls
                return false;
            }
        }

        public class VoiceInputRequest
        {
            public string Input { get; set; }
            public string CallSid { get; set; }
        }
        private static string GetHintsForCurrentNode(Velaro.Messaging.Data.Conversations.Conversation conversation)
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
                Logger.Error($"[IVR-CTRL] GetHintsForCurrentNode EXCEPTION - conversationId={conversation?.Id}, workflowJobId={conversation?.WorkflowJob?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Return empty string rather than throwing to prevent call failures
                return "";
            }
        }

        private static string NormalizeElevenLabsModel(string model)
        {
            if (string.IsNullOrEmpty(model))
                return null;

            return model.Replace("eleven_", "");
        }
    }
}