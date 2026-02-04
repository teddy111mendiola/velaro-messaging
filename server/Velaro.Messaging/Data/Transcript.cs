using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;

namespace Velaro.Messaging.Data
{
    public class Transcript
    {
        [BsonId] public string Id { get; set; }
        public int SiteId { get; set; }
        public int TeamId { get; set; }
        public string Topic { get; set; }
        public string Source { get; set; }
        public DateTime? StartTimestamp { get; set; }
        public DateTime? EndTimestamp { get; set; }
        public string ResolvedBy { get; set; }
        public string ResolvedReason { get; set; }
        public List<TranscriptMessage>? Messages { get; set; }
        public string Type { get; set; }
    }

    public class TranscriptMessage
    {
        public string Text { get; set; }
        public string Language { get; set; } = "en";
        public string SourceId { get; set; }
        public string SourceSenderId { get; set; }
        public string SourceRecipientId { get; set; }
        public bool IsAutoResponse { get; set; }
        public string Sentiment { get; set; }
        public string Type { get; set; }
    }
}