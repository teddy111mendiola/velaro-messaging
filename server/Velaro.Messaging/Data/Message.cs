using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Data
{
    public class Message
    {
        public Message()
        {
            Attachments = new HashSet<MessageAttachment>();
            Translations = new HashSet<MessageTranslation>();
        }

        public long Id { get; set; }
        public int SiteId { get; set; }
        [ForeignKey(nameof(Conversation))]
        public long ConversationBaseId { get; set; }
        public long? ContactId { get; set; }
        public int? UserId { get; set; }
        public int? BotId { get; set; }
        public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
        public string Text { get; set; }
        public string Language { get; set; } = "en";
        public string SourceId { get; set; }
        public string SourceSenderId { get; set; }
        public string SourceRecipientId { get; set; }
        public bool IsAutoResponse { get; set; }
        public string Sentiment { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public string Link { get; set; }
        public bool AiViolationFlag { get; set; }
        public string ContactSentiment { get; set; }

        [NotMapped]
        public string OriginalText { get; set; }

        public virtual Conversation Conversation { get; set; }
        public virtual Contact Contact { get; set; }
        public virtual WorkspaceUser User { get; set; }
        public virtual BotProfile Bot { get; set; }
        public virtual ICollection<MessageAttachment> Attachments { get; set; }
        public virtual ICollection<MessageTranslation> Translations { get; set; }
    }

    public class MessageType
    {
        public static string User { get; set; } = "user";
        public static string Bot { get; set; } = "bot";
        public static string Contact { get; set; } = "contact";
        public static string System { get; set; } = "system";
        public static string Link { get; set; } = "link";
    }

    public class ContactSentiment
    {
        public static string Positive { get; set; } = "positive";
        public static string Negative { get; set; } = "negative";
        
    }
}
