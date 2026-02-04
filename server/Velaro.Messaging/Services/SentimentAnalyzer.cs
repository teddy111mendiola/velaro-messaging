using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OpenAI.Chat;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface ISentimentAnalyzer
    {
        Task AnalyzeAsync(Conversation conversation);
        Task AIAnalyzeAsync(Conversation conversation);
    }

    public class SentimentAnalyzer : ISentimentAnalyzer
    {
        private static readonly ILoggingService Logger = new LoggingService<SentimentAnalyzer>();
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly MessagingContext _context;
        private readonly IDbContextFactory<MessagingContext> _contextFactory;

        public SentimentAnalyzer(IHttpClientFactory httpClientFactory, MessagingContext context, IDbContextFactory<MessagingContext> contextFactory)
        {
            _httpClientFactory = httpClientFactory;
            _context = context;
            _contextFactory = contextFactory;
        }

        public async Task AnalyzeAsync(Conversation conversation)
        {
            if (!IsConfigured())
            {
                Logger.Warn("CognitiveServicesUrl and CognitiveServicesApiKey are not configured");
                return;
            }

            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", AppSettings.CognitiveServicesApiKey);
            var url = $"{AppSettings.CognitiveServicesUrl}/text/analytics/v3.1/sentiment?stringIndexType=TextElement_v8 HTTP/1.1";

            var messageDict = conversation.Messages.ToDictionary(x => x.Id.ToString(), x => x);

            var documents = conversation.Messages.Select(x => new
            {
                id = x.Id,
                text = x.Text,
                language = "en"
            });

            var json = JsonConvert.SerializeObject(new { documents });
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                Logger.Warn($"sentiment analysis failure {response.StatusCode}");
                return;
            }

            var responseJson = await response.Content.ReadFromJsonAsync<SentimentResponse>();

            if (responseJson == null)
            {
                Logger.Warn("sentiment analysis json is null");
                return;
            }

            foreach (var document in responseJson.Documents)
            {
                var message = messageDict[document.Id];
                message.Sentiment = document.Sentiment;
            }

            var positiveCount = conversation.Messages.Count(x => x.Sentiment == "positive");
            var negativeCount = conversation.Messages.Count(x => x.Sentiment == "negative");

            if (positiveCount > negativeCount)
            {
                conversation.Sentiment = "positive";
            }
            else if (positiveCount < negativeCount)
            {
                conversation.Sentiment = "negative";
            }
            else
            {
                conversation.Sentiment = "neutral";
            }
        }

        public async Task AIAnalyzeAsync(Conversation conversation)
        {
            try
            {
                // Run all three analysis functions in parallel
                var sentimentTask = AnalyzeSentimentAsync(conversation);
                var scoreTask = AnalyzeSentimentScoreAsync(conversation);
                var intentTask = DetectCustomerIntentAsync(conversation);

                await Task.WhenAll(sentimentTask, scoreTask, intentTask);
            }
            catch (Exception e)
            {
                Logger.Exception(e, new System.Collections.Generic.Dictionary<object, object>
                {
                    { "conversationBaseId", conversation.Id },
                    { "error", "AI Analysis failed" }
                });
            }
        }

        private async Task AnalyzeSentimentAsync(Conversation conversation)
        {
            try
            {
                var chatClient = EstablishChatClient(AiModel.GPT5_mini);

                var conversationText = string.Join("\n", conversation.Messages
                    .OrderBy(m => m.Timestamp)
                    .Select(m => $"{m.Type}: {m.Text}"));

                ChatMessage[] query =
                {
                    new SystemChatMessage("You are a sentiment analysis expert. Analyze the overall sentiment of the conversation and respond with ONLY one word: either 'positive' or 'negative'."),
                    new UserChatMessage($"Analyze the sentiment of this conversation:\n\n{conversationText}")
                };

                ChatCompletion response = await chatClient.CompleteChatAsync(query);
                var sentiment = response.Content.FirstOrDefault()?.Text?.Trim().ToLower();

                if (sentiment == "positive" || sentiment == "negative")
                {
                    // Use a separate context instance for this parallel operation
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    
                    // Attach the conversation to this context and update it
                    context.Conversations.Attach(conversation);
                    conversation.Sentiment = sentiment;
                    context.Entry(conversation).Property(c => c.Sentiment).IsModified = true;
                    
                    var strategy = context.Database.CreateExecutionStrategy();
                    await strategy.ExecuteAsync(async () => await context.SaveChangesAsync());
                }
            }
            catch (Exception e)
            {
                Logger.Exception(e, new System.Collections.Generic.Dictionary<object, object>
                {
                    { "conversationBaseId", conversation.Id },
                    { "error", "Sentiment analysis failed" }
                });
            }
        }

        private async Task AnalyzeSentimentScoreAsync(Conversation conversation)
        {
            try
            {
                var chatClient = EstablishChatClient(AiModel.GPT5_mini);

                var conversationText = string.Join("\n", conversation.Messages
                    .OrderBy(m => m.Timestamp)
                    .Select(m => $"{m.Type}: {m.Text}"));

                ChatMessage[] query =
                {
                    new SystemChatMessage("You are a sentiment analysis expert. Analyze the sentiment intensity of the conversation and provide a score from 1 to 10, where 1 is extremely negative and 10 is extremely positive. Respond with ONLY the number."),
                    new UserChatMessage($"Rate the sentiment of this conversation:\n\n{conversationText}")
                };

                ChatCompletion response = await chatClient.CompleteChatAsync(query);
                var scoreText = response.Content.FirstOrDefault()?.Text?.Trim();

                if (int.TryParse(scoreText, out int score) && score >= 1 && score <= 10)
                {
                    // Use a separate context instance for this parallel operation
                    await using var context = await _contextFactory.CreateDbContextAsync();
                    
                    var note = new ConversationNote
                    {
                        ConversationBaseId = conversation.Id,
                        Text = $"Sentiment Score: {score}/10",
                        CreatedAt = DateTimeOffset.UtcNow
                    };

                    context.ConversationNotes.Add(note);
                    var strategy = context.Database.CreateExecutionStrategy();
                    await strategy.ExecuteAsync(async () => await context.SaveChangesAsync());
                }
            }
            catch (Exception e)
            {
                Logger.Exception(e, new System.Collections.Generic.Dictionary<object, object>
                {
                    { "conversationBaseId", conversation.Id },
                    { "error", "Sentiment score analysis failed" }
                });
            }
        }

        private async Task DetectCustomerIntentAsync(Conversation conversation)
        {
            try
            {
                var chatClient = EstablishChatClient(AiModel.GPT5_mini);

                var conversationText = string.Join("\n", conversation.Messages
                    .OrderBy(m => m.Timestamp)
                    .Select(m => $"{m.Type}: {m.Text}"));

                // Use a separate context instance for this parallel operation
                await using var context = await _contextFactory.CreateDbContextAsync();

                // Get top 10 existing intent categories for this site
                var existingIntents = await context.ConversationNotes
                    .Where(n => n.ConversationBase.SiteId == conversation.SiteId)
                    .Where(n => n.Text.StartsWith("Customer Intent:"))
                    .GroupBy(n => n.Text)
                    .OrderByDescending(g => g.Count())
                    .Take(10)
                    .Select(g => g.Key.Replace("Customer Intent:", "").Trim())
                    .ToListAsync();

                var systemPrompt = "You are a customer intent categorization expert. Analyze the conversation and categorize the customer's primary intent into a short, general category (3-5 words maximum). ";

                if (existingIntents.Any())
                {
                    var intentList = string.Join(", ", existingIntents.Select(i => $"'{i}'"));
                    systemPrompt += $"Try to use one of these existing categories if applicable: {intentList}. ";
                }

                systemPrompt += "If none of the existing categories fit well, you may create a new category. Use common business categories and be consistent with similar intents.";

                ChatMessage[] query =
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage($"Categorize the customer intent in this conversation:\n\n{conversationText}")
                };

                ChatCompletion response = await chatClient.CompleteChatAsync(query);
                var intent = response.Content.FirstOrDefault()?.Text?.Trim();

                if (!string.IsNullOrEmpty(intent))
                {
                    var note = new ConversationNote
                    {
                        ConversationBaseId = conversation.Id,
                        Text = $"Customer Intent: {intent}",
                        CreatedAt = DateTimeOffset.UtcNow
                    };

                    context.ConversationNotes.Add(note);
                    var strategy = context.Database.CreateExecutionStrategy();
                    await strategy.ExecuteAsync(async () => await context.SaveChangesAsync());
                }
            }
            catch (Exception e)
            {
                Logger.Exception(e, new System.Collections.Generic.Dictionary<object, object>
                {
                    { "conversationBaseId", conversation.Id },
                    { "error", "Customer intent detection failed" }
                });
            }
        }

        private ChatClient EstablishChatClient(string deploymentName)
        {
            var azureClient = new AzureOpenAIClient(
                new Uri(AppSettings.AzureOpenAiEndpoint),
                new System.ClientModel.ApiKeyCredential(AppSettings.OpenAiApiKey));
            return azureClient.GetChatClient(deploymentName);
        }

        private bool IsConfigured()
        {
            var url = AppSettings.CognitiveServicesUrl;
            var key = AppSettings.CognitiveServicesApiKey;
            return !string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(key);
        }
    }

    public class SentimentResponse
    {
        [JsonProperty("documents")]
        public SentimentDocument[] Documents { get; set; }

        [JsonProperty("errors")]
        public object[] Errors { get; set; }

        [JsonProperty("errors")]
        public string ModelVersion { get; set; }
    }

    public class SentimentDocument
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sentiment")]
        public string Sentiment { get; set; }

        [JsonProperty("confidenceScores")]
        public ConfidenceScores ConfidenceScores { get; set; }

        [JsonProperty("sentences")]
        public Sentence[] Sentences { get; set; }

        [JsonProperty("warnings")]
        public object[] Warnings { get; set; }
    }

    public class ConfidenceScores
    {
        [JsonProperty("positive")]
        public float Positive { get; set; }

        [JsonProperty("neutral")]
        public float Neutral { get; set; }

        [JsonProperty("negative")]
        public float Negative { get; set; }
    }

    public class Sentence
    {
        [JsonProperty("sentiment")]
        public string Sentiment { get; set; }

        [JsonProperty("confidenceScores")]
        public ConfidenceScores ConfidenceScores { get; set; }

        [JsonProperty("offset")]
        public int Offset { get; set; }

        [JsonProperty("length")]
        public int Length { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }
    }
}
