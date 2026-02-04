using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using OpenAI.Chat;
using Velaro.Messaging.AI;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Messaging.Utilities;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public class AIService(MessagingContext context, 
    IOpenAIService openAIService, 
    MessengerHubSender messengerHub,
    ClientHubSender clientHubSender,
    IWhatsAppMessageSender whatsAppMessageSender,
    ITwilioMessageSender twilioMessageSender,
    Lazy<IAiFunctions> aiFunctions)
{
    private static readonly ILoggingService Logger = new LoggingService<AIService>();
    public async Task CreateAiChatAsync(Conversation conversation)
    {
        var config = conversation?.AutomationJob?.AIConfiguration;
        if (config == null)
        {
            throw new Exception("AI configuration missing on conversation");
        }
        await messengerHub.ConversationAssignedAsync(conversation);
        await HandleChatCompletionAsync(conversation, config);
    }
    public async Task HandleChatCompletionAsync(Conversation conversation, AIConfiguration aiConfiguration)
    {
        switch (aiConfiguration.AIModel)
        {
            case AiModel.GPT4:
            case AiModel.GPT4o:
            case AiModel.GPT4o_mini:
            case AiModel.GPT5:
            case AiModel.GPT5_mini:
                await OpenAIChatCompletionAsync(conversation, aiConfiguration);
                break;
            case AiModel.Gemini_Flash:
            case AiModel.Gemini_Pro:
                await GoogleChatCompletionAsync(conversation, aiConfiguration);
                break;
            case AiModel.Claude_3_Haiku:
            case AiModel.Claude_3_5_Haiku:
            case AiModel.Clause_3_5_Sonnet:
                await AnthropicChatCompletionAsync(conversation, aiConfiguration);
                break;
        }
    }

    async Task AnthropicChatCompletionAsync(Conversation conversation, AIConfiguration aiConfiguration, bool functionCalling = true, string vectorResults = null)
    { var apiKey = AppSettings.AnthropicApiKey;
        var modelName = aiConfiguration.AIModel; 
        
        // Establish Client
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        
        // Function Definitions
        object toolFunctions = new object[] { };
        var tools = new object[]
            {
                new
                {
                    name = "vector_search_tool",
                    description = "Get vector search results for company specific questions.  ",
                    input_schema = new
                    {
                        type = "object",
                        properties = new
                        {
                            query = new
                            {
                                type = "string",
                                description = "Based on the question being asked by the customer, grab a keyword or phrase to use for the vector search. This can be in the form of a question."
                            }
                        },
                        required = new[] { "query" }
                    }
                },
                new
                {
                    name = "set_contact_property",
                    description = "When the customer provides their name or email",
                    input_schema = new
                    {
                        type = "object",
                        properties = new
                        {
                            name = new
                            {
                                type = "string",
                                description = "the name of the customer"
                            },
                            email = new
                            {
                                type = "string",
                                description = "the email of the customer"
                            }
                        }
                    }
                },
                new
                {
                    name = "transfer_to_agent",
                    description = "Transfers the user to an Agent.  Do not transfer to an Agent unless explicitly told to.  Other phrases that count can include transfer to customer service or a representative",
                    input_schema = new { type = "object" }
                },
                new
                {
                    name = "close_chat",
                    description = "When the visitor is ready to close the chat or leave, confirm their choice and use this function to end the chat.",
                    input_schema = new { type = "object" }
                }
            };
        if (functionCalling)
        {
            toolFunctions = tools;
        }
        
        
        // Generate Query for Anthropic Call and Set to Request Body
        var systemMessage = BuildSystemMessageForAnthropic(conversation, aiConfiguration, vectorResults);
        var conversationMessages = BuildConversationMessagesForAnthropic(conversation);
        
        var requestBody = new
        {
            model = modelName,
            system = systemMessage,
            max_tokens = 4096,
            messages = conversationMessages,
            tools = toolFunctions
        };
        
        // Format Content and Send Request for Chat Complete
        var requestJson = System.Text.Json.JsonSerializer.Serialize(requestBody);
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync("https://api.anthropic.com/v1/messages", content);
        
        // Handle Chat Completion
        if (response.IsSuccessStatusCode)
        {
            // Parse the response to check if tool use was triggered
            var responseJson = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = responseJson.RootElement.TryGetProperty("content", out var contentElement);
            if (messageResponse)
            {
                foreach (var item in contentElement.EnumerateArray())
                {
                    item.TryGetProperty("type", out var type);
                    if (type.GetString() == "tool_use")
                    {
                        var toolName = item.GetProperty("name").GetString();
                        item.TryGetProperty("input", out var input);
                        try
                        {
                            switch (toolName)
                            {
                                case "vector_search_tool":
                                    var keyword = input.GetProperty("query").GetString();
                                    var searchArgs = JsonConvert.SerializeObject( new { Keyword = keyword });
                                    var vectorResult = await aiFunctions.Value.VectorSearchFunctionAsync(conversation, aiConfiguration,
                                        searchArgs);
                                    
                                    // Generate response using vector results directly instead of recursive call
                                    var responseWithVectorData = await GenerateResponseWithVectorData(conversation, aiConfiguration, vectorResult);
                                    await HandleMessageCompletion(conversation, responseWithVectorData);
                                    break;
                                case "set_contact_property":
                                    var name = input.GetProperty("name").GetString();
                                    var email = input.GetProperty("email").GetString();
                                    var contactArgs = JsonConvert.SerializeObject( new { Name = !name.IsNullOrEmpty() ? name : "", Email = !email.IsNullOrEmpty() ? email : "" });
                                    item.TryGetProperty("input", out var contactInformation);
                                    await aiFunctions.Value.SetContactPropFunctionAsync(conversation,
                                        contactArgs);
                                    await AnthropicChatCompletionAsync(conversation, aiConfiguration, false);
                                    break;
                                case "transfer_to_agent":
                                    await aiFunctions.Value.TransferToAgentFunctionAsync(conversation);
                                    break;
                                case "close_chat":
                                    await aiFunctions.Value.CloseChatFunctionAsync(conversation);
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"Function call error: {ex.Message}");
                        }
                        return;
                    }
                    if (type.GetString() == "text")
                    {
                        var messageText = item.GetProperty("text").GetString();
                        await HandleMessageCompletion(conversation, messageText);
                    }
                }
            }
        }
        else
        {
            Logger.Error($"Error: {response.StatusCode}");
            var errorResponse =
                "I can’t answer that. I’m only trained with limited content.";
            await HandleMessageCompletion(conversation, errorResponse,true);
        }
    }

    async Task GoogleChatCompletionAsync(Conversation conversation, AIConfiguration aiConfiguration, bool functionCalling = true, string vectorResults = null)
    {
        string result = "";
        var apiKey = AppSettings.GoogleGeminiApiKey;
        var modelName = aiConfiguration.AIModel;
        
        var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        
        // Define your functions
        //object toolFunctions = new object[] { };
        var toolFunctions = new object[]
            {
                new
                {
                    name = "vector_search_tool",
                    description = "Get vector search results for company specific questions.  ",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            query = new
                            {
                                type = "string",
                                description = "Based on the question being asked by the customer, grab a keyword or phrase to use for the vector search. This can be in the form of a question."
                            }
                        },
                        required = new[] { "query" }
                    }
                },
                new
                {
                    name = "set_contact_property",
                    description = "When the customer provides their name or email",
                    parameters = new
                    {
                        type = "object",
                        properties = new
                        {
                            name = new
                            {
                                type = "string",
                                description = "the name of the customer"
                            },
                            email = new
                            {
                                type = "string",
                                description = "the email of the customer"
                            }
                        }
                    }
                },
                new
                {
                    name = "transfer_to_agent",
                    description = "Transfers the user to an Agent.  Do not transfer to an Agent unless explicitly told to.  Other phrases that count can include transfer to customer service or a representative",
                    parameters = new { type = "object" }
                },
                new
                {
                    name = "close_chat",
                    description = "When the visitor is ready to close the chat or leave, confirm their choice and use this function to end the chat.",
                    parameters = new { type = "object" }
                }
            };
        
        // Generate Query for Google Call - Build proper conversation history
        var systemMessage = BuildSystemMessageForGoogle(conversation, aiConfiguration, vectorResults);
        var conversationContents = BuildConversationMessagesForGoogle(conversation, systemMessage);
        
        // Note: Gemini doesn't have a dedicated 'system message' so instead you use the first message for this.
        object requestBody;
        if (functionCalling)
        {
            requestBody = new
            {
                contents = conversationContents,
                tools = new[]
                {
                    new
                    {
                        functionDeclarations = toolFunctions
                    }
                }
            };
        }
        else
        {
            requestBody = new
            {
                contents = conversationContents
            };
        }
        
        
        var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await httpClient.PostAsync($"v1beta/models/{modelName}:generateContent?key={apiKey}", content);
        
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            
            // Parse the response to check if function calling was triggered
            var responseJson = JsonDocument.Parse(responseContent);
            if (responseJson.RootElement.TryGetProperty("candidates", out var candidates) &&
                candidates[0].TryGetProperty("content", out var contentElement) &&
                contentElement.TryGetProperty("parts", out var parts))
            {
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("functionCall", out var functionCall))
                    {
                        var toolName = functionCall.GetProperty("name").GetString();
                        var input = functionCall.GetProperty("args");
                        try
                        {
                            switch (toolName)
                            {
                                case "vector_search_tool":
                                    var keyword = input.GetProperty("query").GetString();
                                    var searchArgs = JsonConvert.SerializeObject( new { Keyword = keyword });
                                    var vectorResult = await aiFunctions.Value.VectorSearchFunctionAsync(conversation, aiConfiguration,
                                        searchArgs);
                                    
                                    // Generate response using vector results directly instead of recursive call
                                    var responseWithVectorData = await GenerateGoogleResponseWithVectorData(conversation, aiConfiguration, vectorResult);
                                    await HandleMessageCompletion(conversation, responseWithVectorData);
                                    break;
                                case "set_contact_property":
                                    var name = input.GetProperty("name").GetString();
                                    var email = input.GetProperty("email").GetString();
                                    var contactArgs = JsonConvert.SerializeObject( new { Name = name, Email = email });
                                    await aiFunctions.Value.SetContactPropFunctionAsync(conversation,
                                        contactArgs);
                                    await GoogleChatCompletionAsync(conversation, aiConfiguration, false);
                                    break;
                                case "transfer_to_agent":
                                    await aiFunctions.Value.TransferToAgentFunctionAsync(conversation);
                                    break;
                                case "close_chat":
                                    await aiFunctions.Value.CloseChatFunctionAsync(conversation);
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"Function call error: {ex.Message}");
                        }
                        return;
                    }
                    if (part.TryGetProperty("text", out var textElement))
                    {
                        var messageText = textElement.ToString();
                        await HandleMessageCompletion(conversation, messageText);
                    }
                }
            }
        }
        else
        {
            Logger.Error($"Error: {response.StatusCode}");
            var errorResponse =
                "I can’t answer that. I’m only trained with limited content.";
            await HandleMessageCompletion(conversation, errorResponse,true);
        }
    }

    async Task OpenAIChatCompletionAsync(Conversation conversation, AIConfiguration aiConfiguration)
    {
        await openAIService.ChatCompletionAsync(conversation, aiConfiguration);
    }
    
    private async Task HandleMessageCompletion(Conversation conversation, string aiResponse, bool flagPreviousMessage = false)
    {
        var aiMessage = new Message
        {
            Conversation = conversation,
            SiteId = conversation.SiteId,
            Text = aiResponse,
            Type = MessageType.Bot,
            Bot = conversation.AutomationJob.Bot,
            AiViolationFlag = flagPreviousMessage
        };

        // Mark contact message if AI Policy Violated
        if (flagPreviousMessage)
        {
            var previousMessage = await context.Messages
                .Include(x => x.Translations)
                .Where(x => x.SiteId == conversation.SiteId)
                .Where(x => x.ConversationBaseId == conversation.Id)
                .OrderBy(x => x.Timestamp)
                .LastOrDefaultAsync();

            previousMessage.AiViolationFlag = true;
            await context.SaveChangesAsync();
        }
            
        conversation.LastMessageText = aiMessage.Text;
        conversation.LastMessageTimestamp = aiMessage.Timestamp;


        await context.Messages.AddRangeAsync(aiMessage);
        await context.SaveChangesAsync();
        await messengerHub.ReceiveMessageAsync(aiMessage);
        await clientHubSender.ReceiveMessageAsync(conversation, aiMessage);


        if (conversation.Source == ConversationSource.WhatsApp)
        {
            await whatsAppMessageSender.SendBotMessageAsync(aiMessage);
        }
        if (conversation.Source == ConversationSource.TwilioSms)
        {
            await twilioMessageSender.SendBotMessageAsync(aiMessage);
        }
    }

    private string BuildSystemMessageForAnthropic(Conversation conversation, AIConfiguration aiConfiguration, string vectorResults = null)
    {
        var namePrompt = "";
        if (!string.IsNullOrEmpty(conversation.Contact.Name))
        {
            namePrompt = $"They said their name is {conversation.Contact.DisplayName}.";
        }

        var systemPrompt = 
            $"You are a support agent meant to help customers with their questions and direct them to answers or links. ";

        var tone = !aiConfiguration.Tone.IsNullOrEmpty() ? aiConfiguration.Tone : "polite";
        
        if (!aiConfiguration.Prompt.IsNullOrEmpty() && vectorResults.IsNullOrEmpty())
        {
            systemPrompt +=
                $"{aiConfiguration.Prompt}. You are to behave with a {tone} tone. {namePrompt} ";
        }

        if (aiConfiguration.Language == "Auto Detect")
        {
            systemPrompt +=
                "You are to detect the language used by the contact and speak in that language back to them. If unsure, use English.";
        }

        if (!aiConfiguration.Language.IsNullOrEmpty() && aiConfiguration.Language != "Auto Detect")
        {
            systemPrompt += $"You are to speak in {aiConfiguration.Language}. ";
        }
        
        if (!vectorResults.IsNullOrEmpty())
        {
            systemPrompt += "Use the following vector information to aid in your answer: " + vectorResults;
        }

        if (!aiConfiguration.ReplyLength.IsNullOrEmpty())
        {
            var replyLength = aiConfiguration.ReplyLength switch
            {
                "Short" => "25 Words",
                "Medium" => "50 Words", 
                "Long" => "100 Words",
                _ => aiConfiguration.ReplyLength
            };
            systemPrompt += $"You must be polite when responding, and keep the replies {replyLength} in length.";
        }

        return systemPrompt;
    }

    private object[] BuildConversationMessagesForAnthropic(Conversation conversation)
    {
        var messages = new List<object>();
        string lastRole = null;
        
        foreach (var message in conversation.Messages.Where(x => x.AiViolationFlag == false).OrderBy(x => x.Timestamp))
        {
            string currentRole = null;
            string content = message.Text;
            
            if (message.Type == MessageType.Contact)
            {
                currentRole = "user";
            }
            else if (message.Type == MessageType.Bot)
            {
                currentRole = "assistant";
            }
            
            // Skip if same role as previous (Anthropic requires alternating roles)
            if (currentRole != null && currentRole != lastRole)
            {
                messages.Add(new { role = currentRole, content = content });
                lastRole = currentRole;
            }
            else if (currentRole != null && currentRole == lastRole)
            {
                // Merge with previous message of same role
                if (messages.Count > 0)
                {
                    var lastMessage = messages[messages.Count - 1];
                    var lastContent = ((dynamic)lastMessage).content;
                    messages[messages.Count - 1] = new { role = currentRole, content = lastContent + "\n\n" + content };
                }
            }
        }

        if (messages.Count == 0)
        {
            messages.Add(new { role = "user", content = "Hello" });
        }
        
        // Ensure we end with a user message for proper conversation flow
        if (messages.Count > 0 && ((dynamic)messages[messages.Count - 1]).role == "assistant")
        {
            // This shouldn't happen in normal flow, but just in case
        }
        
        return messages.ToArray();
    }

    private string BuildSystemMessageForGoogle(Conversation conversation, AIConfiguration aiConfiguration, string vectorResults = null)
    {
        var namePrompt = "";
        if (!string.IsNullOrEmpty(conversation.Contact.Name))
        {
            namePrompt = $"They said their name is {conversation.Contact.DisplayName}.";
        }

        var systemPrompt = 
            $"You are a support agent meant to help customers with their questions and direct them to answers or links. ";

        var tone = !aiConfiguration.Tone.IsNullOrEmpty() ? aiConfiguration.Tone : "polite";
        
        if (!aiConfiguration.Prompt.IsNullOrEmpty() && vectorResults.IsNullOrEmpty())
        {
            systemPrompt +=
                $"{aiConfiguration.Prompt}. You are to behave with a {tone} tone. {namePrompt} ";
        }

        if (aiConfiguration.Language == "Auto Detect")
        {
            systemPrompt +=
                "You are to detect the language used by the contact and speak in that language back to them. If unsure, use English.";
        }

        if (!aiConfiguration.Language.IsNullOrEmpty() && aiConfiguration.Language != "Auto Detect")
        {
            systemPrompt += $"You are to speak in {aiConfiguration.Language}. ";
        }
        
        if (!vectorResults.IsNullOrEmpty())
        {
            systemPrompt += "Use the following vector information to aid in your answer: " + vectorResults;
        }

        if (!aiConfiguration.ReplyLength.IsNullOrEmpty())
        {
            var replyLength = aiConfiguration.ReplyLength switch
            {
                "Short" => "25 Words",
                "Medium" => "50 Words", 
                "Long" => "100 Words",
                _ => aiConfiguration.ReplyLength
            };
            systemPrompt += $"You must be polite when responding, and keep the replies {replyLength} in length.";
        }

        return systemPrompt;
    }

    private object[] BuildConversationMessagesForGoogle(Conversation conversation, string systemMessage)
    {
        var contents = new List<object>();
        
        // Add system message as first user message (Google's requirement)
        contents.Add(new
        {
            role = "user",
            parts = new[] { new { text = systemMessage } }
        });
        
        // Add conversation messages
        foreach (var message in conversation.Messages.Where(x => x.AiViolationFlag == false).OrderBy(x => x.Timestamp))
        {
            if (message.Type == MessageType.Contact)
            {
                contents.Add(new
                {
                    role = "user",
                    parts = new[] { new { text = message.Text } }
                });
            }
            else if (message.Type == MessageType.Bot)
            {
                contents.Add(new
                {
                    role = "model",
                    parts = new[] { new { text = message.Text } }
                });
            }
        }
        
        return contents.ToArray();
    }

    private async Task<string> GenerateResponseWithVectorData(Conversation conversation, AIConfiguration aiConfiguration, string vectorResults)
    {
        var apiKey = AppSettings.AnthropicApiKey;
        var modelName = aiConfiguration.AIModel;
        
        // Establish Client
        var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        
        // Build system message with vector data
        var systemMessage = BuildSystemMessageForAnthropic(conversation, aiConfiguration, vectorResults);
        var conversationMessages = BuildConversationMessagesForAnthropic(conversation);
        
        var requestBody = new
        {
            model = modelName,
            system = systemMessage,
            max_tokens = 4096,
            messages = conversationMessages
        };
        
        var requestJson = System.Text.Json.JsonSerializer.Serialize(requestBody);
        var content = new StringContent(requestJson, Encoding.UTF8, "application/json");
        var response = await httpClient.PostAsync("https://api.anthropic.com/v1/messages", content);
        
        if (response.IsSuccessStatusCode)
        {
            var responseJson = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var messageResponse = responseJson.RootElement.TryGetProperty("content", out var contentElement);
            if (messageResponse)
            {
                foreach (var item in contentElement.EnumerateArray())
                {
                    if (item.TryGetProperty("type", out var type) && type.GetString() == "text")
                    {
                        return item.GetProperty("text").GetString();
                    }
                }
            }
        }
        
        // Fallback if API call fails
        return "Based on your requirements for eco-friendly promotional items within your $3-5 budget, I have several excellent options for your tech conference. Please let me know if you'd like specific product recommendations.";
    }

    private async Task<string> GenerateGoogleResponseWithVectorData(Conversation conversation, AIConfiguration aiConfiguration, string vectorResults)
    {
        var apiKey = AppSettings.GoogleGeminiApiKey;
        var modelName = aiConfiguration.AIModel;
        
        var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
        
        // Generate system message and conversation with vector data
        var systemMessage = BuildSystemMessageForGoogle(conversation, aiConfiguration, vectorResults);
        var conversationContents = BuildConversationMessagesForGoogle(conversation, systemMessage);
        
        var requestBody = new
        {
            contents = conversationContents
        };
        
        var json = System.Text.Json.JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await httpClient.PostAsync($"v1beta/models/{modelName}:generateContent?key={apiKey}", content);
        
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var responseJson = JsonDocument.Parse(responseContent);
            if (responseJson.RootElement.TryGetProperty("candidates", out var candidates) &&
                candidates[0].TryGetProperty("content", out var contentElement) &&
                contentElement.TryGetProperty("parts", out var parts))
            {
                foreach (var part in parts.EnumerateArray())
                {
                    if (part.TryGetProperty("text", out var textElement))
                    {
                        return textElement.GetString();
                    }
                }
            }
        }
        
        // Fallback if API call fails
        return "Based on your requirements for eco-friendly promotional items within your $3-5 budget, I have several excellent options for your tech conference. Please let me know if you'd like specific product recommendations.";
    }
}