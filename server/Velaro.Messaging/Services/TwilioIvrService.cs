using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MaxMind.GeoIP2.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Services;
using Conversation = Velaro.Messaging.Data.Conversations.Conversation;
using Task = System.Threading.Tasks.Task;

namespace Velaro.Messaging.Services;

public interface ITwilioVoiceService
{
    public Task<Conversation> StartConversationAsync(VoiceResponse response, string integrationPhone,
        string callerPhone, string callSid, string ipAddress = null);

    public Task<string> HandleInput(string input, Conversation conversation);

    public Task<string> GetWelcomeGreetingAsync(Conversation conversation);
}

public class TwilioIvrService(
    MessagingContext context,
    ConversationService conversationService,
    WorkflowJobProcessor workflowJobProcessor,
    ClientHubSender clientHub,
    ContactService contactService,
    AIService aiService,
    HttpRequestData httpRequestData,
    IConfiguration configuration,
    IGeoLocationService geoLocationService,
    IPronunciationNormalizationService pronunciationService)
    : ITwilioVoiceService
{
    private static readonly ILoggingService Logger = new LoggingService<TwilioIvrService>();
    private readonly IHttpContextAccessor _httpContextAccessor;

    public async Task<Conversation> StartConversationAsync(VoiceResponse response, string integrationPhone,
        string callerPhone, string callSid, string ipAddress = null)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[IVR] StartConversationAsync BEGIN - integrationPhone={integrationPhone}, callerPhone={callerPhone}, callSid={callSid}");

        try
        {
            // Just create the conversation - the controller handles ConversationRelay creation
            // to avoid duplicate TwiML elements (which causes Twilio Error 12200)
            var conversation = await CreateConversationAsync(response, integrationPhone, callerPhone, ipAddress);

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[IVR] StartConversationAsync END - conversationId={conversation.Id}, elapsed={elapsed}ms");

            // // commented out to avoid duplicate TwiML elements error from Twilio
            // // Set up ConversationRelay for ElevenLabs integration
            // var wsUrl = GetWebSocketUrl(callSid);
            // var welcomeGreeting = await GetWelcomeGreetingAsync(conversation);

            // var conversationRelay = CreateConversationRelayResponse(wsUrl, welcomeGreeting);
            // response.Append(conversationRelay);

            return conversation;
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[IVR] StartConversationAsync FAILED - integrationPhone={integrationPhone}, callerPhone={callerPhone}, elapsed={elapsed}ms, error={ex.Message}");
            throw;
        }
    }

    public async Task<Conversation> CreateConversationAsync(VoiceResponse response, string integrationPhone,
        string callerPhone, string ipAddress = null)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[IVR] CreateConversationAsync BEGIN - integrationPhone={integrationPhone}, callerPhone={callerPhone}");

        try
        {
            var integration = await GetIntegrationAsync(integrationPhone);
            Logger.Info($"[IVR] CreateConversationAsync - integration found: id={integration.Id}, siteId={integration.SiteId}, teamId={integration.TeamId}");

            var contact = await GetOrCreateContactAsync(integration.SiteId, callerPhone);
            Logger.Info($"[IVR] CreateConversationAsync - contact: id={contact.Id}, phone={contact.Phone}");

            var conversation = await GetOrCreateConversationAsync(integration, contact);

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[IVR] CreateConversationAsync END - conversationId={conversation.Id}, workflowJobId={conversation.WorkflowJob?.Id}, automationJobId={conversation.AutomationJob?.Id}, elapsed={elapsed}ms");

            return conversation;
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[IVR] CreateConversationAsync EXCEPTION - integrationPhone={integrationPhone}, callerPhone={callerPhone}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    public async Task<string> HandleInput(string input, Conversation conversation)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[IVR] HandleInput BEGIN - conversationId={conversation.Id}, input='{input}', workflowJobId={conversation.WorkflowJob?.Id}, automationJobId={conversation.AutomationJob?.Id}");

        try
        {
            // Normalize the input before processing using database-driven pronunciation rules
            var normalizedInput = await pronunciationService.NormalizeSpeechInputAsync(input, conversation.SiteId, conversation.TeamId);
            Logger.Info($"[IVR] HandleInput - normalized input from '{input}' to '{normalizedInput}' for conversationId={conversation.Id}");

            // Check for termination keywords in BOTH original and normalized input
            // For AI conversations, let the AI handle the goodbye naturally
            // For workflow conversations, provide a standard goodbye message
            if (IsTerminationKeyword(input) || IsTerminationKeyword(normalizedInput))
            {
                Logger.Info($"Termination keyword detected for conversation {conversation.Id}: original='{input}', normalized='{normalizedInput}'");
                await SaveContactMessageAsync(conversation, normalizedInput);

                // For non-AI conversations (workflows), send a goodbye message
                if (conversation.AutomationJob?.AIConfiguration == null)
                {
                    await SaveBotMessageAsync(conversation, "Thank you for calling. Goodbye!");
                    return "complete";
                }

                // For AI conversations, let the AI respond naturally to the goodbye,
                // but mark the conversation for completion after the AI responds
                Logger.Info($"[IVR] HandleInput - AI conversation detected, letting AI handle termination naturally");
            }
            else
            {
                // Process based on conversation type (non-termination case)
                await SaveContactMessageAsync(conversation, normalizedInput);
            }

            if (conversation.AutomationJob?.AIConfiguration != null)
            {
                Logger.Info($"[IVR] HandleInput - routing to AI conversation handler for conversationId={conversation.Id}, aiConfigId={conversation.AutomationJob.AIConfiguration.Id}");
                var result = await HandleAIConversation(conversation);
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;

                // If this was a termination keyword, mark as complete after AI responds
                if (IsTerminationKeyword(input) || IsTerminationKeyword(normalizedInput))
                {
                    Logger.Info($"[IVR] HandleInput END (AI+Termination) - conversationId={conversation.Id}, marking as complete after AI response, elapsed={elapsed}ms");
                    return "complete";
                }

                Logger.Info($"[IVR] HandleInput END (AI) - conversationId={conversation.Id}, result={result}, elapsed={elapsed}ms");
                return result;
            }
            else if (conversation.WorkflowJob != null)
            {
                var result = await HandleWorkflowConversation(normalizedInput, conversation);
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Info($"[IVR] HandleInput END (Workflow) - conversationId={conversation.Id}, result={result}, elapsed={elapsed}ms");
                return result;
            }
            else
            {
                // TODO: Future enhancement - implement agent transfer capability via Twilio <Dial>
                // For now, apologize and let them try again
                var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
                Logger.Error($"[IVR] HandleInput FALLBACK - No WorkflowJob or AutomationJob found for conversationId={conversation.Id}. This may indicate a database Include() issue or workflow not configured. elapsed={elapsed}ms");
                await SendTTSMessage(conversation, "Thank you for calling. Please hold while we connect you to an agent, or try again later.");
                return "fallback";
            }
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[IVR] HandleInput EXCEPTION - conversationId={conversation.Id}, input='{input}', elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            return "error";
        }
    }

    private async Task<TwilioIntegration> GetIntegrationAsync(string integrationPhone)
    {
        Logger.Info($"[IVR] GetIntegrationAsync - looking up integration for phone={integrationPhone}");

        var integration = await context.TwilioIntegrations
            .Include(ti => ti.Team)
            .FirstOrDefaultAsync(x => x.PhoneNumber == integrationPhone && x.IsIvr);

        if (integration == null)
        {
            Logger.Error($"[IVR] GetIntegrationAsync FAILED - no IVR integration found for phone={integrationPhone}");
            throw new InvalidOperationException($"IVR integration not found for phone: {integrationPhone}");
        }

        Logger.Info($"[IVR] GetIntegrationAsync - found integration: id={integration.Id}, siteId={integration.SiteId}, teamId={integration.TeamId}, teamName={integration.Team?.Name}");
        return integration;
    }

    private async Task<Contact> GetOrCreateContactAsync(int siteId, string callerPhone)
    {
        try
        {
            Logger.Info($"[IVR] GetOrCreateContactAsync - looking up contact: siteId={siteId}, callerPhone={callerPhone}");

            var existingContact = await context.Contacts
                .FirstOrDefaultAsync(c => c.SiteId == siteId && c.Phone == callerPhone);

            if (existingContact != null)
            {
                Logger.Info($"[IVR] GetOrCreateContactAsync - found existing contact: id={existingContact.Id}, name={existingContact.FallbackName}");
                return existingContact;
            }

            Logger.Info($"[IVR] GetOrCreateContactAsync - creating new contact for callerPhone={callerPhone}");
            var contact = new Contact
            {
                SiteId = siteId,
                Phone = callerPhone,
                FallbackName = callerPhone
            };

            await contactService.CreateContactAsync(contact);
            Logger.Info($"[IVR] GetOrCreateContactAsync - created new contact: id={contact.Id}");
            return contact;
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] GetOrCreateContactAsync EXCEPTION - siteId={siteId}, callerPhone={callerPhone}, error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    private async Task<Conversation> GetOrCreateConversationAsync(TwilioIntegration integration, Contact contact, string ipAddress = null)
    {
        try
        {
            // For IVR, ALWAYS create a new conversation for each call
            // This prevents issues when:
            // 1. Multiple people call from the same company phone number (shared caller ID)
            // 2. Same person calls multiple times - each call is independent
            // Unlike WhatsApp/SMS where you continue conversations, IVR calls are separate sessions
            // However, we need to auto-resolve any broken/stuck conversations
            // from this Contact so they don't interfere with future calls

            var existingConversations = await context.Conversations
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.ContactId == contact.Id)
                .Where(x => x.Source == ConversationSource.TwilioIvr)
                .Where(x => x.EndTimestamp == null)
                .ToListAsync();



            // Auto-resolve any broken conversations (with errors or no workflow)
            foreach (var oldConv in existingConversations)
            {
                if (oldConv.IVRErrorCode != null || oldConv.AutomationJobId == null)
                {
                    Logger.Info($"[IVR] GetOrCreateConversationAsync - Auto-resolving stuck conversation: " +
                        $"conversationId={oldConv.Id}, errorCode={oldConv.IVRErrorCode}, " +
                        $"automationJobId={oldConv.AutomationJobId}, reason=NewCallStarted");

                    oldConv.Status = ConversationStatus.Resolved;
                    oldConv.EndTimestamp = DateTime.UtcNow;
                    oldConv.ResolvedBy = "System";
                    oldConv.ResolvedReason = "IVRNewCallAutoCleanup";
                    await context.SaveChangesAsync();
                }
            }

            // NEVER resume existing IVR conversations - each call is independent

            // Extract IP address from request -- for testing purposes
            //ipAddress = "8.8.8.8";//HttpContext.Connection.RemoteIpAddress?.ToString();

            Logger.Info($"[IVR] GetOrCreateConversationAsync - creating new conversation: siteId={integration.SiteId}, teamId={integration.TeamId}, contactId={contact.Id}");

            // Perform geolocation lookup (city-level where available)
            var city = await geoLocationService.GetCityAsync(ipAddress);

            var model = new CreateConversationModel
            {
                SiteId = integration.SiteId,
                TeamId = integration.TeamId,
                ContactId = contact.Id,
                Source = ConversationSource.TwilioIvr
            };

            // Populate geo fields if lookup succeeded
            if (city != null)
            {
                model.GeoCountryCode = city.CountryCode;
                model.CountryName = GeolocationHelper.GetCountryNameFromCode(city.CountryCode, city.CountryName, Logger);
                model.CityName = city.CityName;
                model.Latitude = city.Latitude;
                model.Longitude = city.Longitude;
            }

            // Always include the ip address when available
            model.IpAddress = ipAddress;

            var (_, conversationId) = await conversationService.StartAsync(model);
            Logger.Info($"[IVR] GetOrCreateConversationAsync - conversationService.StartAsync returned conversationId={conversationId}");

            var conversation = await context.Conversations
                .Include(c => c.WorkflowJobs)
                .Include(c => c.AutomationJob)
                .FirstOrDefaultAsync(x => x.Id == conversationId);

            if (conversation == null)
            {
                Logger.Error($"[IVR] GetOrCreateConversationAsync FAILED - conversation not found after creation: conversationId={conversationId}");
                throw new InvalidOperationException("Failed to create conversation");
            }

            Logger.Info($"[IVR] GetOrCreateConversationAsync - conversation created: id={conversation.Id}");
            return conversation;
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] GetOrCreateConversationAsync EXCEPTION - siteId={integration.SiteId}, contactId={contact.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    public async Task SaveContactMessageAsync(Conversation conversation, string input)
    {
        try
        {
            Logger.Info($"[IVR] SaveContactMessageAsync - conversationId={conversation.Id}, input='{input}'");

            // Make this public so it can be called from the controller
            var message = new Message
            {
                SiteId = conversation.SiteId,
                Text = input,
                Conversation = conversation,
                Type = MessageType.Contact,
                Contact = conversation.Contact,
            };

            await clientHub.ReceiveMessageAsync(conversation, message);
            await context.Messages.AddAsync(message);
            await context.SaveChangesAsync();
            Logger.Info($"[IVR] SaveContactMessageAsync - saved message for conversationId={conversation.Id}");
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] SaveContactMessageAsync EXCEPTION - conversationId={conversation.Id}, input='{input}', error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    private async Task SaveBotMessageAsync(Conversation conversation, string text)
    {
        try
        {
            Logger.Info($"[IVR] SaveBotMessageAsync - conversationId={conversation.Id}, text='{text}'");

            var bot = GetBotForMessages(conversation);
            var message = new Message
            {
                SiteId = conversation.SiteId,
                Text = text,
                Conversation = conversation,
                Type = MessageType.Bot,
                Contact = conversation.Contact,
                Bot = bot
            };

            await context.Messages.AddAsync(message);
            await clientHub.ReceiveMessageAsync(conversation, message);
            await context.SaveChangesAsync();
            Logger.Info($"[IVR] SaveBotMessageAsync - saved bot message for conversationId={conversation.Id}");
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] SaveBotMessageAsync EXCEPTION - conversationId={conversation.Id}, text='{text}', error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    private async Task<string> HandleAIConversation(Conversation conversation)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[IVR] HandleAIConversation BEGIN - conversationId={conversation.Id}, aiConfigId={conversation.AutomationJob?.AIConfiguration?.Id}");

        try
        {
            await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);

            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[IVR] HandleAIConversation END - conversationId={conversation.Id}, elapsed={elapsed}ms");
            return "ai_processing";
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[IVR] HandleAIConversation EXCEPTION - conversationId={conversation.Id}, elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            return "error";
        }
    }

    private async Task<string> HandleWorkflowConversation(string input, Conversation conversation)
    {
        var startTime = DateTime.UtcNow;
        Logger.Info($"[IVR] HandleWorkflowConversation BEGIN - conversationId={conversation.Id}, workflowJobId={conversation.WorkflowJob.Id}, input='{input}'");

        try
        {
            var workflowContext = await GetWorkflowContextAsync(conversation.WorkflowJob);
            Logger.Info($"[IVR] HandleWorkflowConversation - workflowContext: currentNode={workflowContext.CurrentNode?.ActionType}, nextNodeType={workflowContext.NextNodeType}, hints='{workflowContext.Hints}'");

            // Send "thinking" message if next node is HTTP request
            if (workflowContext.NextNodeType == "httpRequest")
            {
                Logger.Info($"[IVR] HandleWorkflowConversation - next node is httpRequest, sending thinking message");
                await SendTTSMessage(conversation, "One moment while I retrieve your data");
            }

            var sanitizedInput = SanitizeInput(input);
            Logger.Info($"[IVR] HandleWorkflowConversation - sanitized input: '{input}' -> '{sanitizedInput}'");

            var workflowStartTime = DateTime.UtcNow;
            var output = await workflowJobProcessor.ContinueJobAsync(
                conversation.WorkflowJob.Id, sanitizedInput, httpRequestData);
            var workflowElapsed = (DateTime.UtcNow - workflowStartTime).TotalMilliseconds;
            Logger.Info($"[IVR] HandleWorkflowConversation - workflowJobProcessor.ContinueJobAsync completed in {workflowElapsed}ms, closeConversation={output?.CloseConversation}, botMessagesCount={output?.BotMessages?.Count ?? 0}");

            await ProcessWorkflowOutputAsync(conversation, output);

            var isComplete = IsConversationComplete(conversation, output);
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Info($"[IVR] HandleWorkflowConversation END - conversationId={conversation.Id}, isComplete={isComplete}, elapsed={elapsed}ms");

            if (isComplete)
            {
                return "complete";
            }

            return "continue";
        }
        catch (Exception ex)
        {
            var elapsed = (DateTime.UtcNow - startTime).TotalMilliseconds;
            Logger.Error($"[IVR] HandleWorkflowConversation EXCEPTION - conversationId={conversation.Id}, input='{input}', elapsed={elapsed}ms, error={ex.Message}, stackTrace={ex.StackTrace}");
            return "error";
        }
    }

    private async Task<WorkflowContext> GetWorkflowContextAsync(WorkflowJob workflowJob)
    {
        try
        {
            var nodes = DeserializeWorkflowNodes(workflowJob);
            var currentNode = GetCurrentNode(nodes, workflowJob.CurrentNodeId);
            var nextNode = GetNextNode(nodes, currentNode);
            var hints = ExtractHints(currentNode);

            return new WorkflowContext
            {
                CurrentNode = currentNode,
                NextNode = nextNode,
                NextNodeType = nextNode?.ActionType,
                Hints = hints
            };
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] GetWorkflowContextAsync EXCEPTION - workflowJobId={workflowJob?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    private Dictionary<int, WorkflowNode> DeserializeWorkflowNodes(WorkflowJob workflowJob)
    {
        try
        {
            return JsonConvert.DeserializeObject<Dictionary<int, WorkflowNode>>(
                workflowJob.WorkflowNodesBlob) ?? new Dictionary<int, WorkflowNode>();
        }
        catch (JsonException ex)
        {
            Logger.Error($"Failed to deserialize workflow nodes: {ex.Message}");
            throw new InvalidOperationException("Invalid workflow configuration", ex);
        }
    }

    private WorkflowNode GetCurrentNode(Dictionary<int, WorkflowNode> nodes, int nodeId)
    {
        if (!nodes.TryGetValue(nodeId, out var node))
        {
            throw new InvalidOperationException($"Current node {nodeId} not found in workflow");
        }
        return node;
    }

    private static WorkflowNode GetNextNode(Dictionary<int, WorkflowNode> nodes, WorkflowNode currentNode)
    {
        if (!currentNode.Child.HasValue)
            return null;

        nodes.TryGetValue(currentNode.Child.Value, out var nextNode);
        return nextNode;
    }

    private static string ExtractHints(WorkflowNode node)
    {
        if (node.Options?.Any() != true)
            return string.Empty;

        return string.Join(", ", node.Options.Select(x => x.Label));
    }

    private static string SanitizeInput(string input)
    {
        // First normalize spoken numbers to digits
        var normalized = NormalizeSpokenNumbers(input);

        // Then remove special characters
        return Regex.Replace(normalized, @"[^a-zA-Z0-9\s]", "");
    }

    private static bool IsTerminationKeyword(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Normalize the input: trim, lowercase, remove punctuation
        var normalized = input.Trim().ToLowerInvariant();
        normalized = Regex.Replace(normalized, @"[^\w\s]", "");

        // List of termination keywords and phrases
        var terminationKeywords = new[]
        {
            "goodbye",
            "good bye",
            "bye",
            "bye bye",
            "end call",
            "end the call",
            "hang up",
            "hangup",
            "stop",
            "quit",
            "exit",
            "cancel",
            "end",
            "terminate",
            "disconnect",
            "im done",
            "i am done",
            "im all done",
            "i am all done",
            "thats all",
            "that is all",
            "thats it",
            "that is it",
            "thats all i need",
            "that is all i need",
            "no more",
            "nothing else",
            "nothing more",
            "im good",
            "i am good",
            "all done",
            "all set",
            "finished",
            "done",
            "no thank you",
            "no thanks"
        };

        // Check for exact matches
        if (terminationKeywords.Contains(normalized))
        {
            Logger.Info($"Exact termination keyword match: '{normalized}' (original: '{input}')");
            return true;
        }

        // Check if input starts with common termination phrases
        var terminationStartPhrases = new[]
        {
            "goodbye",
            "bye",
            "end call",
            "hang up",
            "im done",
            "i am done",
            "thats all",
            "thats it",
            "no thanks",
            "no thank you",
            "nothing else",
            "nothing more"
        };

        if (terminationStartPhrases.Any(phrase => normalized.StartsWith(phrase)))
        {
            Logger.Info($"Termination phrase detected at start: '{normalized}' starts with a termination phrase (original: '{input}')");
            return true;
        }

        // Check if input ends with common termination phrases (e.g., "yeah that's all")
        var terminationEndPhrases = new[]
        {
            "thats all",
            "that is all",
            "im done",
            "i am done",
            "thats it",
            "that is it",
            "nothing else",
            "nothing more",
            "no more",
            "all done",
            "goodbye",
            "bye"
        };

        if (terminationEndPhrases.Any(phrase => normalized.EndsWith(phrase)))
        {
            Logger.Info($"Termination phrase detected at end: '{normalized}' ends with a termination phrase (original: '{input}')");
            return true;
        }

        return false;
    }

    private static string NormalizeSpokenNumbers(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var numberMappings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "zero", "0" },
            { "one", "1" },
            { "two", "2" },
            { "to", "2" },
            { "too", "2" },
            { "three", "3" },
            { "four", "4" },
            { "for", "4" },
            { "five", "5" },
            { "six", "6" },
            { "seven", "7" },
            { "eight", "8" },
            { "ate", "8" },
            { "nine", "9" },
            { "ten", "10" },
            { "first", "1" },
            { "second", "2" },
            { "third", "3" },
            { "fourth", "4" },
            { "fifth", "5" },
            { "sixth", "6" },
            { "seventh", "7" },
            { "eighth", "8" },
            { "ninth", "9" },
            { "tenth", "10" },
            { "option zero", "0" },
            { "option one", "1" },
            { "option two", "2" },
            { "option three", "3" },
            { "option four", "4" },
            { "option five", "5" },
            { "option six", "6" },
            { "option seven", "7" },
            { "option eight", "8" },
            { "option nine", "9" },
            { "number zero", "0" },
            { "number one", "1" },
            { "number two", "2" },
            { "number three", "3" },
            { "number four", "4" },
            { "number five", "5" },
            { "number six", "6" },
            { "number seven", "7" },
            { "number eight", "8" },
            { "number nine", "9" },
            { "press zero", "0" },
            { "press one", "1" },
            { "press two", "2" },
            { "press three", "3" },
            { "press four", "4" },
            { "press five", "5" },
            { "press six", "6" },
            { "press seven", "7" },
            { "press eight", "8" },
            { "press nine", "9" },
        };

        var result = input.Trim();

        if (numberMappings.TryGetValue(result, out var directMatch))
        {
            Logger.Info($"NormalizeSpokenNumbers: Direct match '{result}' -> '{directMatch}'");
            return directMatch;
        }

        foreach (var mapping in numberMappings)
        {
            var pattern = $@"\b{Regex.Escape(mapping.Key)}\b";
            var newResult = Regex.Replace(result, pattern, mapping.Value, RegexOptions.IgnoreCase);
            if (newResult != result)
            {
                Logger.Info($"NormalizeSpokenNumbers: Replaced '{mapping.Key}' with '{mapping.Value}' in '{result}'");
                result = newResult;
            }
        }

        return result;
    }

    private async Task SendTTSMessage(Conversation conversation, string text)
    {
        // Normalize the text for proper TTS pronunciation before sending using database-driven pronunciation rules
        var normalizedText = await pronunciationService.NormalizeTTSOutputAsync(text, conversation.SiteId, conversation.TeamId);

        // With ConversationRelay, TTS is handled automatically by Twilio
        // Messages are sent through the WebSocket connection to ConversationRelay
        // which handles the ElevenLabs TTS integration
        // Just logging this for now, but should never be used
        Logger.Info($"Message queued for TTS via ConversationRelay for conversation {conversation.Id}: {normalizedText}");

        // The WebSocket middleware will handle sending this message to ConversationRelay
    }

    private async Task ProcessWorkflowOutputAsync(Conversation conversation, WorkflowRunOutput output)
    {
        try
        {
            Logger.Info($"[IVR] ProcessWorkflowOutputAsync BEGIN - conversationId={conversation.Id}, botMessagesCount={output?.BotMessages?.Count ?? 0}");

            if (output?.BotMessages == null || !output.BotMessages.Any())
            {
                Logger.Info($"[IVR] ProcessWorkflowOutputAsync - no bot messages to process");
                return;
            }

            var bot = GetBotForMessages(conversation);
            Logger.Info($"[IVR] ProcessWorkflowOutputAsync - using bot: id={bot?.Id}, name={bot?.Name}");

            foreach (var messageText in output.BotMessages)
            {
                Logger.Info($"[IVR] ProcessWorkflowOutputAsync - processing message: '{messageText}'");
                var message = new Message
                {
                    SiteId = conversation.SiteId,
                    Text = messageText,
                    Conversation = conversation,
                    Type = MessageType.Bot,
                    Contact = conversation.Contact,
                    Bot = bot
                };

                await context.Messages.AddAsync(message);
                await clientHub.ReceiveMessageAsync(conversation, message);

                // Send to ElevenLabs for TTS
                await SendTTSMessage(conversation, messageText);

                // Small delay between messages
                await Task.Delay(500);
            }

            await context.SaveChangesAsync();
            Logger.Info($"[IVR] ProcessWorkflowOutputAsync END - conversationId={conversation.Id}");
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] ProcessWorkflowOutputAsync EXCEPTION - conversationId={conversation.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            throw;
        }
    }

    private BotProfile GetBotForMessages(Conversation conversation)
    {
        try
        {
            if (conversation.WorkflowJob?.Bot != null)
                return conversation.WorkflowJob.Bot;

            if (conversation.AutomationJob?.Bot != null)
                return conversation.AutomationJob.Bot;

            Logger.Warn("No bot associated with conversation, using default");
            return context.BotProfiles.FirstOrDefault();
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] GetBotForMessages EXCEPTION - conversationId={conversation?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            return null;
        }
    }

    private bool IsConversationComplete(Conversation conversation, WorkflowRunOutput output)
    {
        // Originally I was checking if the workflow job was null as well, but I dont think we need that logic anymore
        // Keeping this function anyway in case we need to add more checks in the future
        return output?.CloseConversation == true;
    }

    public async Task<string> GetWelcomeGreetingAsync(Conversation conversation)
    {
        try
        {
            Logger.Info($"[IVR] GetWelcomeGreetingAsync - conversationId={conversation.Id}, hasWorkflowJob={conversation.WorkflowJob != null}, hasAutomationJob={conversation.AutomationJob != null}");

            if (conversation.WorkflowJob?.Bot != null)
            {
                Logger.Info($"[IVR] GetWelcomeGreetingAsync - workflow detected, returning NULL (workflow Ask a Question node will provide greeting)");
                return null;
            }

            if (conversation.AutomationJob?.Bot != null)
            {
                return "Hello! I'm here to assist you.";
            }

            var defaultGreeting = "Welcome! How may I assist you?";
            Logger.Info($"[IVR] GetWelcomeGreetingAsync - no workflow or automation, returning default greeting: '{defaultGreeting}'");
            return defaultGreeting;
        }
        catch (Exception ex)
        {
            Logger.Error($"[IVR] GetWelcomeGreetingAsync EXCEPTION - conversationId={conversation?.Id}, error={ex.Message}, stackTrace={ex.StackTrace}");
            return "Welcome! How may I assist you?";
        }
    }

    // Helper class to hold workflow context
    private class WorkflowContext
    {
        public WorkflowNode CurrentNode { get; set; }
        public WorkflowNode NextNode { get; set; }
        public string NextNodeType { get; set; }
        public string Hints { get; set; }
    }
}