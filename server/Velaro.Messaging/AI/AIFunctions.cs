using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Models;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Conversations;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.AI
{
    public interface IAiFunctions
    {
        public Task TransferToAgentFunctionAsync(Conversation conversation);
        public Task SetContactPropFunctionAsync(Conversation conversation, string args);
        public Task CloseChatFunctionAsync(Conversation conversation);
        public Task<string> VectorSearchFunctionAsync(Conversation conversation, AIConfiguration config, string args);
    }

    public class AiFunctions(
        TransferService transferService,
        ClientHubSender clientHub,
        Lazy<ConversationService> conversationService,
        IAzureIndexService azureIndexService) : IAiFunctions
    {
        private readonly ILoggingService _logger = new LoggingService<AiFunctions>();

        public async Task TransferToAgentFunctionAsync(Conversation conversation)
        {
            var request = new TransferRequest
            {
                ConversationBaseId = conversation.Id,
                SiteId = conversation.SiteId,
                TeamId = conversation.TeamId,
                OnlyToAgents = true
            };
            await transferService.TransferConversationAsync(request);
        }

        public async Task SetContactPropFunctionAsync(Conversation conversation, string args)
        {
            var parse = JsonConvert.DeserializeObject<Result>(args);
            if (parse.Name != null)
            {
                conversation.Contact.SetName(parse.Name);
            }

            conversation.Contact.Email = parse.Email ?? conversation.Contact.Email;
            await clientHub.ContactUpdatedAsync(conversation.Contact);
        }

        public async Task CloseChatFunctionAsync(Conversation conversation)
        {
            await conversationService.Value.ResolveAsync(conversation.SiteId, conversation.Id, null, ResolvedReason.BotClosed,
                conversation.TopicOrDefault);
        }

        public async Task<string> VectorSearchFunctionAsync(Conversation conversation, AIConfiguration config,
            string args)
        {
            // Get Index
            var index = await azureIndexService.GetIndexByName(config.SiteId, config.IndexName);
            string searchResults = "";
            
            // Parse Keyword for Query
            var parse = JsonConvert.DeserializeObject<Search>(args);
            if (index != null)
            {
                var queryResult = await azureIndexService.QueryIndexAsync(parse.Keyword, index);
                searchResults = queryResult;
            }
            return searchResults;
        }

        class Result
        {
            public string Name { get; set; }
            public string Email { get; set; }
        }

        class Search
        {
            public string Keyword { get; set; }
        }
    }
};