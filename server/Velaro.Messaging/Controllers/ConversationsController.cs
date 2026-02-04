using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Attributes;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ConversationsController(
        MessagingContext context,
        IMessageService messageService,
        ConversationService conversationService,
        IOpenAIService openAiService,
        IMessageScrubberService scrubberService)
        : ClientControllerBase
    {
        private readonly ILoggingService _logger = new LoggingService<ConversationsController>();
        private readonly IMessageScrubberService _scrubberService = scrubberService;

        [HttpGet("{id:long}/Messages")]
        public async Task<IActionResult> GetMessagesAsync(long id, long? lastMessageId = null, string language = null)
        {
            var conversation = await context.Conversations.Where(x => x.Id == id).Include(x => x.AssignedUser)
                .FirstOrDefaultAsync();
            
            // Use provided language parameter, fall back to agent's language, then default to English
            var lang = language ?? conversation?.AssignedUser?.Language ?? "en";

            // Auto-translate if requesting a non-English language and translations don't exist
            if (lang != "en" && conversation?.AssignedUser?.ChatTranslationsEnabled == true)
            {
                var agentLang = conversation.AssignedUser.Language ?? "en";
                try
                {
                    // Check if translations exist for this language
                    var existingTranslations = await context.MessageTranslations
                        .Where(x => x.SiteId == SiteId)
                        .Where(x => x.ConversationBaseId == id)
                        .Where(x => x.Language == lang)
                        .CountAsync();

                    // If no translations exist, generate them
                    if (existingTranslations == 0)
                    {
                        await messageService.UpdateTranslationsAsync(SiteId, id, lang, agentLang);
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error($"Auto-translation failed for conversation {id}: {ex.Message}");
                    // Continue anyway, return messages in original language
                }
            }

            var messages = await messageService.GetTranslatedMessagesAsync(
                siteId: SiteId,
                conversationBaseId: id,
                lastMessageId: lastMessageId,
                take: 100,
                language: lang
            );

            foreach (var message in messages)
            {
                message.Text = _scrubberService.ScrubMessage(message.Text);
            }

            var viewModels = messages.Select(entity => new MessageViewModel(entity));

            return Ok(viewModels);
        }

        [HttpGet("{userId:int}/Active")]
        public async Task<IActionResult> GetActiveAsync(int userId)
        {
            var conversations = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.AssignedUserId == userId)
                .Where(x => x.Status == ConversationStatus.Open)
                .ToListAsync();

            return Ok(conversations.Count);
        }

        [HttpGet("{userId:int}/LastSevenDays")]
        public async Task<IActionResult> GetLastSevenDaysAsync(int userId)
        {
            var conversations = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.AssignedUserId == userId)
                .Where(x => x.StartTimestamp >= DateTimeOffset.UtcNow.AddDays(-7))
                .ToListAsync();

            return Ok(conversations.Count);
        }

        [HttpGet("Contact/{contactId:long}")]
        public async Task<IActionResult> GetByContactAsync(long contactId)
        {
            var conversations = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.ContactId == contactId)
                .Include(x => x.Contact)
                .Include(x => x.AssignedUser)
                .ToListAsync();

            return Ok(conversations.Select(x => new ConversationBaseViewModel(x)));
        }

        [HttpPost("{id:long}/Resolve")]
        public async Task<IActionResult> ResolveAsync(long id, [FromBody] TopicModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var workspaceUser = await context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);

            await conversationService.ResolveAsync(SiteId, id, workspaceUser, ResolvedReason.AgentClosed, model.Topic);

            return Ok(new { });
        }

        [HttpPost("ResolveAll")]
        public async Task<IActionResult> ResolveAll()
        {
            var openConversations = await context.Conversations
                .Where(x => x.SiteId == SiteId && x.Status == ConversationStatus.Open).Include(x => x.Contact)
                .ToListAsync();

            var workspaceUser = await context.WorkspaceUsers.SingleAsync(x => x.Id == UserId);

            foreach (var conversation in openConversations)
            {
                await conversationService.ResolveAsync(SiteId, conversation.Id, workspaceUser,
                    ResolvedReason.AgentClosed, conversation.TopicOrDefault);
            }

            return Ok(new { });
        }

        // [HttpPost("{id:long}/Reopen")]
        // public async Task<IActionResult> ReopenAsync(long id)
        // {
        //     if (!ModelState.IsValid)
        //     {
        //         return BadRequest(ModelState);
        //     }
        //
        //     await conversationService.ReopenConversationAsync(SiteId, id);
        //
        //     return Ok(new { });
        // }

        [HttpPost("ExpandText")]
        public async Task<IActionResult> GetExpandedTextAsync(AiInformationModel aiInfo)
        {
            if (string.IsNullOrEmpty(aiInfo.Message))
            {
                return BadRequest("Message not provided for Text Expand");
            }

            var expandedText = await openAiService.ExpandTextAsync(aiInfo.Message);
            return Ok(expandedText);
        }

        [HttpPost("ShortenText")]
        public async Task<IActionResult> GetShortenedTextAsync(AiInformationModel aiInfo)
        {
            var shortenedText = await openAiService.ShortenTextAsync(aiInfo.Message);
            return Ok(shortenedText);
        }

        [HttpPost("AiResponse")]
        public async Task<IActionResult> GetAiResponseAsync(AiInformationModel aiInfo)
        {
            var conversation = await context.Conversations
                .Include(x => x.Messages)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == aiInfo.ConversationBaseId)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                _logger.Error("A conversation with the provided conversationBaseId was not found");
                NotFound();
            }

            var aiResponse = await openAiService.GenerateAiResponseAsync(conversation);
            return Ok(aiResponse);
        }

        [HttpPost("AdjustTone")]
        public async Task<IActionResult> GetToneAdjustedMessageAsync(AiInformationModel aiInfo)
        {
            var toneAdjustedMessage =
                await openAiService.GenerateToneAdjustedMessageAsync(aiInfo.Message, aiInfo.Tone);
            return Ok(toneAdjustedMessage);
        }

        [HttpPost("SpellingGrammarFix")]
        public async Task<IActionResult> GetSpellingGrammarFixedMessageAsync(AiInformationModel aiInfo)
        {
            var spellingGrammarFixedMessage =
                await openAiService.GenerateSpellingGrammarFixedMessage(aiInfo.Message);
            return Ok(spellingGrammarFixedMessage);
        }

        [HttpPost("{id:long}/Translate")]
        public async Task<IActionResult> TranslateConversationAsync(long id, [FromBody] TranslateConversationModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var conversation = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .Include(x => x.AssignedUser)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                return NotFound();
            }

            try
            {
                var sourceLanguage = conversation.AssignedUser?.Language ?? "en";
                if (sourceLanguage == model.TargetLanguage)
                {
                    model.TargetLanguage = "en";
                }

                await messageService.UpdateTranslationsAsync(
                    SiteId,
                    id,
                    model.TargetLanguage,
                    sourceLanguage
                );

                var translatedMessages = await messageService.GetTranslatedMessagesAsync(
                    siteId: SiteId,
                    conversationBaseId: id,
                    language: model.TargetLanguage
                );

                var result = translatedMessages.Select(m => new
                {
                    id = m.Id,
                    text = m.Text,
                    originalText = m.Text
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error translating conversation {id} to {model.TargetLanguage}: {ex.Message}");
                return BadRequest(new { error = "Failed to translate conversation" });
            }
        }

        [HttpPost("{id:long}/Messages/{messageId:long}/Translate")]
        public async Task<IActionResult> TranslateMessageAsync(long id, long messageId, [FromBody] TranslateConversationModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var conversation = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .Include(x => x.AssignedUser)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                return NotFound();
            }

            try
            {
                var message = await context.Messages
                    .Where(x => x.Id == messageId)
                    .Where(x => x.ConversationBaseId == id)
                    .FirstOrDefaultAsync();

                if (message == null)
                {
                    return NotFound(new { error = "Message not found" });
                }

                var sourceLanguage = message.Language ?? "en";
                var targetLanguage = model.TargetLanguage;

                if (sourceLanguage == targetLanguage)
                {
                    message.OriginalText = message.Text;
                    var viewModelNoTranslation = new MessageViewModel(message);
                    return Ok(viewModelNoTranslation);
                }

                var existingTranslation = await context.MessageTranslations
                    .Where(x => x.SiteId == SiteId)
                    .Where(x => x.MessageId == messageId)
                    .Where(x => x.Language == targetLanguage)
                    .FirstOrDefaultAsync();

                var originalText = message.Text;

                if (existingTranslation != null)
                {
                    message.OriginalText = originalText;
                    message.Text = existingTranslation.Text;
                }
                else
                {
                    await messageService.UpdateTranslationsAsync(
                        SiteId,
                        id,
                        targetLanguage,
                        sourceLanguage
                    );

                    var translatedMessage = await messageService.GetCurrentTranslatedMessage(
                        SiteId,
                        id,
                        messageId,
                        targetLanguage
                    );

                    if (translatedMessage != null)
                    {
                        translatedMessage.OriginalText = originalText;
                        message = translatedMessage;
                    }
                }

                message.Text = _scrubberService.ScrubMessage(message.Text);

                var viewModel = new MessageViewModel(message);
                return Ok(viewModel);
            }
            catch (Exception ex)
            {
                _logger.Error($"Error translating message {messageId} in conversation {id} to {model.TargetLanguage}: {ex.Message}");
                return BadRequest(new { error = "Failed to translate message" });
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PostAsync(long id, [FromBody] TopicModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var conversation = await context.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (conversation == null)
            {
                return NotFound();
            }

            conversation.Topic = model.Topic;

            await context.SaveChangesAsync();

            return Ok(new { });
        }
    }

    public class TopicModel
    {
        [Required] public string Topic { get; set; }
    }

    public class AiInformationModel
    {
        public string Message { get; set; }
        public string Tone { get; set; }
        public long ConversationBaseId { get; set; }
    }

    public class TranslateConversationModel
    {
        [Required]
        [ValidLanguageCode]
        public string TargetLanguage { get; set; }
    }
}