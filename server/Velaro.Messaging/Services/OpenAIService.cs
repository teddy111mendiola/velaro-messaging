using System;
using System.ClientModel;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using ChatGptNet;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.AI;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Shared.Services;
using Velaro.Messaging.Utilities;
using OpenAI.Chat;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public interface IOpenAIService
    {
        public Task ChatCompletionAsync(Conversation conversation, AIConfiguration config, bool functionCalling = true, string vectorResults = null);

        public Task<string> CreateChatSummaryAsync(Conversation conversation);
        public Task<string> ExpandTextAsync(string message);
        public Task<string> ShortenTextAsync(string message);
        public Task<string> GenerateAiResponseAsync(Conversation conversation);
        public Task<string> GenerateToneAdjustedMessageAsync(string message, string tone);
        public Task<string> GenerateSpellingGrammarFixedMessage(string message);
    }

    public class OpenAIService(
        MessagingContext context,
        MessengerHubSender messengerHub,
        IChatGptClient client,
        ClientHubSender clientHubSender,
        Lazy<IAiFunctions> aiFunctions,
        IWhatsAppMessageSender whatsAppMessageSender,
        ITwilioMessageSender twilioMessageSender)
        : IOpenAIService
    {
        private static readonly ILoggingService Logger = new LoggingService<OpenAIService>();

        public async Task<string> CreateChatSummaryAsync(Conversation conversation)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateSummaryQuery(conversation);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            try
            {
                ChatCompletion summary = await client.CompleteChatAsync(query);
                return summary.Content.FirstOrDefault()?.Text;
            }
            catch (Exception e)
            {
                Logger.Debug(e.Message);
            }

            return "ok";
        }

        public async Task<string> ExpandTextAsync(string message)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateExpandTextQuery(message);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            ChatCompletion expandedText = await client.CompleteChatAsync(query);
            return expandedText.Content.FirstOrDefault()?.Text;
        }

        public async Task<string> ShortenTextAsync(string message)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateShortenTextQuery(message);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            ChatCompletion shortenText = await client.CompleteChatAsync(query);
            return shortenText.Content.FirstOrDefault()?.Text;
        }

        public async Task<string> GenerateAiResponseAsync(Conversation conversation)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateAiResponseQuery(conversation);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            ChatCompletion aiResponse = await client.CompleteChatAsync(query);
            return aiResponse.Content.FirstOrDefault()?.Text;
        }
        
        public async Task<string> GenerateToneAdjustedMessageAsync(string message, string tone)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateToneAdjustedMessageQuery(message, tone);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            ChatCompletion toneAdjustedMessage = await client.CompleteChatAsync(query);
            return toneAdjustedMessage.Content.FirstOrDefault()?.Text;
        }

        public async Task<string> GenerateSpellingGrammarFixedMessage(string message)
        {
            ChatClient client = EstablishClientAsync("velaro-gpt-4o-mini");
            var queryInfo = AiQueryExtensions.GenerateSpellingGrammarFixQuery(message);
            ChatMessage[] query =
            {
                new SystemChatMessage(queryInfo.SystemMessage),
                new UserChatMessage(queryInfo.QueryMessage)
            };
            ChatCompletion fixedMessage = await client.CompleteChatAsync(query);
            return fixedMessage.Content.FirstOrDefault()?.Text;
        }
        
        private ChatClient EstablishClientAsync(string deploymentName)
        {
            AzureOpenAIClient azureClient = new(new Uri(AppSettings.AzureOpenAiEndpoint),
                new ApiKeyCredential(AppSettings.OpenAiApiKey));
            ChatClient client = azureClient.GetChatClient(deploymentName);
            return client;
        }

        public async Task ChatCompletionAsync(Conversation conversation, AIConfiguration config, bool functionCalling = true, string vectorResults = null)
        {
            // Establish Client and Functions for Tool Calling
            var error = "";
            ChatCompletion aiResponse = null;
            ChatClient client = EstablishClientAsync(config.AIModel);
            ChatCompletionOptions options = new();
            //options.Temperature = Convert.ToSingle(config.Temperature);
            if (functionCalling){
                options = new()
                    {
                        Tools = { GetTransferToAgentTool, SetContactPropTool, CloseChatTool}
                    };
                if (!config.IndexName.IsNullOrEmpty())
                {
                    options.Tools.Add(VectorSearchTool);
                }
            }
            
            // Generate Query for GPT Call - Build proper conversation history
            var systemMessage = BuildSystemMessage(conversation, config, vectorResults);
            var conversationMessages = BuildConversationMessages(conversation);
            
            var messageList = new List<ChatMessage> { new SystemChatMessage(systemMessage) };
            messageList.AddRange(conversationMessages);
            var query = messageList.ToArray();

            // Execute Complete Chat
            try
            {
               aiResponse = await client.CompleteChatAsync(query,options);
            }
            catch (Exception e)
            {
                Logger.Exception(e, new Dictionary<object, object>
                {
                    { "conversationBaseId", conversation.Id },
                    { "message", query }
                });
                var errorResponse =
                    "I can’t answer that. I’m only trained with limited content.";
                await HandleMessageCompletion(conversation, errorResponse, true);
                return;
            }

            // Function Calling Logic
            if (aiResponse.FinishReason == ChatFinishReason.ToolCalls)
            {
                foreach (ChatToolCall toolCall in aiResponse.ToolCalls)
                {
                    if (toolCall.FunctionName == GetTransferToAgentTool.FunctionName)
                    {
                        await aiFunctions.Value.TransferToAgentFunctionAsync(conversation);
                        return;
                    }

                    if (toolCall.FunctionName == SetContactPropTool.FunctionName)
                    {
                        await aiFunctions.Value.SetContactPropFunctionAsync(conversation,
                            toolCall.FunctionArguments.ToString());
                        await ChatCompletionAsync(conversation, config, false);
                        return;
                    }

                    if (toolCall.FunctionName == CloseChatTool.FunctionName)
                    {
                        await aiFunctions.Value.CloseChatFunctionAsync(conversation);
                        return;
                    }

                    if (toolCall.FunctionName == VectorSearchTool.FunctionName)
                    {
                         var vectorResult = await aiFunctions.Value.VectorSearchFunctionAsync(conversation, config,
                             toolCall.FunctionArguments.ToString());
                         await ChatCompletionAsync(conversation, config, false, vectorResult);
                         return;
                    }
                }
            }

            // Add Message to Conversation and Trigger Signal R Event
            await HandleMessageCompletion(conversation, aiResponse.Content.FirstOrDefault()?.Text);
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
        
        private static readonly ChatTool GetTransferToAgentTool = ChatTool.CreateFunctionTool(
            functionName: "GetTransferToAgentTool",
            functionDescription: "Transfers the user to an Agent.  Do not transfer to an Agent unless explicitly told to.  Other phrases that count can include transfer to customer service or a representative"
        );

        private static readonly ChatTool SetContactPropTool = ChatTool.CreateFunctionTool(
            functionName: "SetContactPropTool",
            functionDescription: "When the customer provides their name or email",
            functionParameters: BinaryData.FromString("""
              {
                  "type": "object",
                  "properties": {
                      "name": {  
                          "type": "string",
                          "description": "The name of the customer"
                      },
                      "email": {
                          "type": "string",
                          "description": "The email address of the customer"
                      }
                  }
              }
              """)
        );

        private static readonly ChatTool CloseChatTool = ChatTool.CreateFunctionTool(
            functionName: "CloseChatTool",
            functionDescription:
            "When the visitor is ready to close the chat or leave, confirm their choice and use this function to end the chat.  Also use this if the contact is very clearly just wasting time asking needless questions."
        );

        private static readonly ChatTool VectorSearchTool = ChatTool.CreateFunctionTool(
            functionName: "VectorSearchTool",
            functionDescription:
            "When the visitor asks a question that feels specific to the website that you are assigned to.  If you are meant to provide a link, provide it in a way where the link will cause a separate webpage to be created.",
            functionParameters: BinaryData.FromString("""
              {
                  "type": "object",
                  "properties": {
                      "keyword": {
                          "type": "string",
                          "description": "Relevant word or a full question for a vector search based on the most recent message from the contact"
                      }
                  }
              }
              """)
        );

        private string BuildSystemMessage(Conversation conversation, AIConfiguration config, string vectorResults = null)
        {
            var namePrompt = "";
            if (!string.IsNullOrEmpty(conversation.Contact.Name))
            {
                namePrompt = $"They said their name is {conversation.Contact.DisplayName}.";
            }

            var systemPrompt = 
                $"You are a support agent meant to help customers with their questions and direct them to answers or links. ";

            var tone = !config.Tone.IsNullOrEmpty() ? config.Tone : "polite";
            
            if (!config.Prompt.IsNullOrEmpty() && vectorResults.IsNullOrEmpty())
            {
                systemPrompt +=
                    $"{config.Prompt}. You are to behave with a {tone} tone. {namePrompt} ";
            }

            if (config.Language == "Auto Detect")
            {
                systemPrompt +=
                    "You are to detect the language used by the contact and speak in that language back to them. If unsure, use English.";
            }

            if (!config.Language.IsNullOrEmpty() && config.Language != "Auto Detect")
            {
                systemPrompt += $"You are to speak in {config.Language}. ";
            }
            
            if (!vectorResults.IsNullOrEmpty())
            {
                systemPrompt += "Use the following vector information to aid in your answer: " + vectorResults;
            }

            if (!config.ReplyLength.IsNullOrEmpty())
            {
                var replyLength = config.ReplyLength switch
                {
                    "Short" => "25 Words",
                    "Medium" => "50 Words", 
                    "Long" => "100 Words",
                    _ => config.ReplyLength
                };
                systemPrompt += $"You must be polite when responding, and keep the replies {replyLength} in length.";
            }

            return systemPrompt;
        }

        private List<ChatMessage> BuildConversationMessages(Conversation conversation)
        {
            var messages = new List<ChatMessage>();
            
            foreach (var message in conversation.Messages.Where(x => x.AiViolationFlag == false).OrderBy(x => x.Timestamp))
            {
                if (message.Type == MessageType.Contact)
                {
                    messages.Add(new UserChatMessage(message.Text));
                }
                else if (message.Type == MessageType.Bot)
                {
                    messages.Add(new AssistantChatMessage(message.Text));
                }
            }
            
            return messages;
        }
        
    }
}