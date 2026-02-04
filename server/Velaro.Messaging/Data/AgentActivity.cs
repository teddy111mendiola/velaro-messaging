using System;

namespace Velaro.Messaging.Data
{
    public class AgentActivity
    {
        public int Id { get; set; }
        public int AgentId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public DateTimeOffset? Timestamp { get; set; } = DateTimeOffset.UtcNow;
        public virtual WorkspaceUser Agent { get; set; }
    }
}