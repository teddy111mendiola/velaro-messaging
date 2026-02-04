using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Driver;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Services.Mandrill;
using Velaro.Messaging.Utilities;
using Velaro.Shared;

namespace Velaro.Messaging.Services
{
    public interface ITranscriptService
    {
        Task<List<Transcript>> GetAsync();
        Task<Transcript?> GetAsync(string id);
        Task CreateAsync(Transcript transcript);
        Task UpdateAsync(string id, Transcript transcript);
        Task RemoveAsync(string id);
        Task EmailTranscriptAsync(List<EmailTranscriptModel> emailTranscripts, string timezone, string recipientEmail);
    }

    public class TranscriptService : ITranscriptService
    {
        private readonly IMongoCollection<Transcript> _transcriptCollection;

        public TranscriptService()
        {
            var mongoClient = new MongoClient(
                AppSettings.MongoConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                "workspace");

            _transcriptCollection = mongoDatabase.GetCollection<Transcript>(
                "transcripts");
        }

        public async Task<List<Transcript>> GetAsync() =>
            await _transcriptCollection.Find(_ => true).ToListAsync();

        public async Task<Transcript> GetAsync(string id) =>
            await _transcriptCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task CreateAsync(Transcript transcript)
        {
            var existingTranscript = await GetAsync(transcript.Id);
            if (existingTranscript != null)
            {
                throw new Exception($"Transcript already exists for {transcript.Id}");
            }

            await _transcriptCollection.InsertOneAsync(transcript);
        }

        public async Task UpdateAsync(string id, Transcript transcript) =>
            await _transcriptCollection.ReplaceOneAsync(x => x.Id == id, transcript);

        public async Task RemoveAsync(string id) =>
            await _transcriptCollection.DeleteOneAsync(x => x.Id == id);

        public async Task EmailTranscriptAsync(List<EmailTranscriptModel> emailTranscripts, string timezone, string recipientEmail)
        {
                var emailBuilder = EmailBuilder.Create()
                    .WithRecipient(recipientEmail)
                    .WithSubject("Your chat with Velaro")
                    .WithFromEmail("noreply@velaro.com")
                    .WithFromName("Velaro Chat")
                    .WithHtml(BuildTranscriptEmailHtml(emailTranscripts, timezone));

                await emailBuilder.SendMessageAsync();
        }

        private string BuildTranscriptEmailHtml(List<EmailTranscriptModel> emailTranscripts, string timezone)
        {
            var siteTimeZone = TimeZoneInfo.Utc;
            try
            {
               siteTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timezone);
            }
            catch (TimeZoneNotFoundException)
            {
                siteTimeZone = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");
            }
            
            var timezoneAbbreviation = new TimezoneHelper().GetTimezoneAbbreviation(timezone);
            var timezoneText = string.IsNullOrEmpty(timezoneAbbreviation) ? siteTimeZone.DisplayName : timezoneAbbreviation;
            
            var conversationSections = string.Join("<br/><br/>", emailTranscripts.Select(model => $@"
        <div style='margin-bottom:40px;'>
            <h3 style='color:#fff;'>{model.Conversation.TopicOrDefault}</h3>
            <p style='color:#ccc;'>Started: {TimeZoneInfo.ConvertTime(model.Conversation.StartTimestamp, siteTimeZone):MMMM d, yyyy h:mm tt} {timezoneText}</p>
            <hr style='border-color:#444;' />
            <div>
                {string.Join("<br/><br/>", model.Messages.Select(m =>
                    $@"<div>
                        <span style='color:#ccc'>{TimeZoneInfo.ConvertTime(m.Timestamp, siteTimeZone):MM/dd hh:mm tt}</span><br/>
                        <strong>{m.Author}</strong> {m.Text}
                    </div>"
                ))}
            </div>
        </div>"
            ));

            return $@"
    <html>
    <body style='background:#1a1a1a;color:#fff;font-family:sans-serif;padding:20px;'>
        <img src='https://galleryuseastprod.blob.core.windows.net/logos/1032/Velaro_Logo_Full_Color.png' alt='Velaro Logo' style='width:200px;margin-bottom:20px;' />
        <h2>Your chat transcript with Velaro</h2>
        {conversationSections}
        <hr style='border-color:#444;' />
        <p style='font-size:0.75em;color:#aaa;'>Note: this e-mail was sent from a notification-only e-mail address that cannot accept incoming e-mail. Please do not reply to this message.</p>
    </body>
    </html>";
        }
    }

    public class EmailTranscriptModel
    {
        public ConversationBase Conversation { get; set; }
        public List<EmailTranscriptMessage> Messages { get; set; }
        public string Timezone { get; set; } = "Eastern Standard Time";

    }

    public class EmailTranscriptMessage
    {
        public DateTimeOffset Timestamp { get; set; }
        public string Author { get; set; } = "";
        public string Text { get; set; } = "";
    }
    

}