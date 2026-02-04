namespace Velaro.Messaging.Data
{
    public class NotificationSettings
    {
        public int Id { get; set; }
        public int WorkspaceUserId { get; set; }

        public bool NewConversations { get; set; } = true;
        public bool ConversationAssigned { get; set; } = true;
        public bool NewMessages { get; set; } = true;
        public bool UnassignWarning { get; set; } = true;
        public bool TextAlerts { get; set; } = true;
        public bool StickyAlerts { get; set; } = true;
        public int StickyDuration { get; set; } = 5000;
        public virtual WorkspaceUser WorkspaceUser { get; set; }
    }
}
