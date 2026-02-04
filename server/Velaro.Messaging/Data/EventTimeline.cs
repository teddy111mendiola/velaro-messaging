using System;

namespace Velaro.Messaging.Data;

public class EventTimeline
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public long? ContactId { get; set; }
    public string EventType { get; set; }
    public DateTimeOffset DateCreated { get; set; } = DateTimeOffset.UtcNow;
    public string CustomDataBlob { get; set; }
}

public static class EventType
{
    public const string ContactCreated = "ContactCreated";
    public const string ConversationCreated = "ConversationCreated";
    public const string ConversationResolved = "ConversationResolved";
}