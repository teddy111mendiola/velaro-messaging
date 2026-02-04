using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NLog;
using Velaro.Messaging.AI;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IMessageService
    {
        Task UpdateTranslationsAsync(int siteId, long conversationBaseId, string language, string secondaryLanguage);

        Task<IEnumerable<Message>> GetTranslatedMessagesAsync(
            int siteId,
            long conversationBaseId,
            long? lastMessageId = null,
            int take = 100,
            string language = "en");

        Task<Message> GetCurrentTranslatedMessage(int siteId,
            long conversationBaseId,
            long messageId,
            string language);
    }

    public class MessageService(MessagingContext context, IGoogleTranslateService googleTranslateService)
        : IMessageService
    {
        private readonly ILoggingService _logger = new LoggingService<MessageService>();
        public async Task UpdateTranslationsAsync(int siteId, long conversationBaseId, string language, string secondaryLanguage)
        {
            _logger.Debug($"Primary Language: {language}.  Secondary Language: {secondaryLanguage}");
            if (LanguageService.IsLanguageSame(language, secondaryLanguage))
            {
                return;
            }
            
            var translationsToRemove = await context.MessageTranslations
                .Where(x => x.SiteId == siteId)
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .Where(x => x.Language == language)
                .ToListAsync();
            
            context.MessageTranslations.RemoveRange(translationsToRemove);

            var messages = await context.Messages
                .Include(x => x.Translations)
                .Where(x => x.SiteId == siteId)
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .ToListAsync();

            var messageGrouping = messages
                .Where(x => x.Language != language)
                .GroupBy(x => x.Language);

            var translationsToAdd = new List<MessageTranslation>();
            
            foreach (var grouping in messageGrouping)
            {
                var entities = grouping.Select(x => x).ToList();
                var sourceTexts = entities.Select(x => x.Text);
                
                if (LanguageService.GetDefaultCodeForCode(grouping.Key) ==
                    LanguageService.GetDefaultCodeForCode(language))
                {
                    continue;
                }
                var translationResponse = await googleTranslateService
                    .TranslateAsync(sourceTexts, LanguageService.GetDefaultCodeForCode(grouping.Key), LanguageService.GetDefaultCodeForCode(language));

                var translations = translationResponse.Data.Translations.ToList();

                for (var i = 0; i < translations.Count; i++)
                {
                    var message = entities[i];
                    var translatedText = translations[i].TranslatedText;

                    translationsToAdd.Add(new MessageTranslation
                    {
                        SiteId = siteId,
                        ConversationBaseId = conversationBaseId,
                        MessageId = message.Id,
                        Language = language,
                        Text = translatedText
                    });
                }
            }

            context.MessageTranslations.AddRange(translationsToAdd);
            await context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Message>> GetTranslatedMessagesAsync(
            int siteId,
            long conversationBaseId,
            long? lastMessageId = null,
            int take = 100,
            string language = "en")
        {
            var query = context.Messages
                .AsNoTracking()
                .Include(x => x.Attachments)
                .Include(x => x.Translations)
                .Include(x => x.Contact)
                .Include(x => x.User)
                .Include(x => x.Bot)
                .Where(x => x.SiteId == siteId)
                .Where(x => x.ConversationBaseId == conversationBaseId);

            if (lastMessageId != null)
            {
                query = query.Where(x => x.Id < lastMessageId);
            }

            var messages = await query
                .OrderBy(x => x.Id)
                .Take(take)
                .ToListAsync();

            foreach (var message in messages.Where(x => x.Language != language))
            {
                var translation = message.Translations.SingleOrDefault(x => x.Language == language);

                if (translation != null)
                {
                    message.OriginalText = message.Text; // Store original before replacing
                    message.Text = translation.Text;
                }
            }

            return messages;
        }

        public async Task<Message> GetCurrentTranslatedMessage(int siteId, 
            long conversationBaseId, 
            long messageId,
            string language)
        {
            var query = context.Messages
                .AsNoTracking()
                .Include(x => x.Attachments)
                .Include(x => x.Conversation)
                .Include(x => x.Translations)
                .Include(x => x.Contact)
                .Include(x => x.User)
                .Include(x => x.Bot)
                .Where(x => x.SiteId == siteId)
                .Where(x => x.ConversationBaseId == conversationBaseId);

            var message = await query.Where(x => x.Id == messageId).FirstOrDefaultAsync();

            var translation = message.Translations.Where(x => x.MessageId == messageId).SingleOrDefault(x => x.Language == language);
            if (translation != null)
            {
                message.OriginalText = message.Text; // Store original before replacing
                message.Text = translation.Text;
            }
            return message;
        }
    }
}
