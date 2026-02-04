using System.Linq;
using System.Threading.Tasks;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Services
{
    public interface IArchiveService
    {
        Task Archive(ConversationBase conversation);
    }

    public class ArchiveService(ITranscriptService transcriptService) : IArchiveService
    {
        public async Task Archive(ConversationBase conversationBase)
        {
            var transcriptId = conversationBase.Id.ToString();
            var existingTranscript = await transcriptService.GetAsync(transcriptId);
            if (existingTranscript != null)
            {
                // Optionally log or handle the duplicate case
                return;
            }

            var transcript = new Transcript
            {
                Id = conversationBase.Id.ToString(),
                SiteId = conversationBase.SiteId,
                TeamId = conversationBase.TeamId,
                Topic = conversationBase.TopicOrDefault,
                Source = conversationBase.Source,
                StartTimestamp = conversationBase.StartTimestamp.DateTime,
                EndTimestamp = conversationBase.EndTimestamp.GetValueOrDefault().DateTime,
                ResolvedBy = conversationBase.ResolvedBy,
                ResolvedReason = conversationBase.ResolvedReason,
                Type = conversationBase.Type
            };

            if (conversationBase.Type == ConversationBaseType.Conversation)
            {
                var conversation = (Conversation) conversationBase;
                transcript.Messages = conversation.Messages.Select(x => new TranscriptMessage
                {
                    Text = x.Text,
                    Language = x.Language,
                    SourceId = x.SourceId,
                    SourceSenderId = x.SourceSenderId,
                    SourceRecipientId = x.SourceRecipientId,
                    IsAutoResponse = x.IsAutoResponse,
                    Sentiment = x.Sentiment,
                    Type = x.Type
                }).ToList();
            }

            await transcriptService.CreateAsync(transcript);
        }
    }
}