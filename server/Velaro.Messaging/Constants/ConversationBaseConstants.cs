namespace Velaro.Messaging.Constants
{
    public static class AssignmentStatus
    {
        public const string Assigned = "Assigned";
        public const string Incoming = "Incoming";
        public const string BotChat = "BotChat";
    }

    public static class ConversationStatus
    {
        public const string Open = "Open";
        public const string Abandoned = "Abandoned"; // contact prevented chat
        public const string Missed = "Missed"; //agent prevented chat
        public const string Resolved = "Resolved";
    }
    
    public static class ContactStatus
    {
        public const string Joined = "Joined";
        public const string Exited = "Exited";
    }

    public static class ConversationSource
    {
        public const string Facebook = "Facebook";
        public const string Twitter = "Twitter";
        public const string Web = "Web";
        public const string TwilioSms = "TwilioSms";
        public const string Email = "Email";
        public const string WhatsApp = "WhatsApp";
        public const string TwilioIvr = "TwilioIvr";
        public const string Call = "Call"; //we don't want this
    }

    public static class AssignmentSource
    {
        public const string Facebook = "Facebook";
        public const string Twitter = "Twitter";
        public const string Web = "Web";
        public const string TwilioSms = "TwilioSms";
        public const string Email = "Email";
        public const string WhatsApp = "WhatsApp";
    }

    public static class ResolvedReason
    {
        public const string AgentClosed = "Agent-Closed";
        public const string AutoClosed = "Auto-Closed";
        public const string BotClosed = "Bot-Closed";
    }

    public static class ConversationBaseType
    {
        public const string Conversation = "Conversation";
        public const string Call = "Call";
    }

    public static class CallState
    {
        public const string Created = "Created";
        public const string ConnectingContact = "ConnectingContact";
        public const string ContactConnected = "ContactConnected";
        public const string ConnectingAgent = "ConnectingAgent";
        public const string AgentConnected = "AgentConnected";
        public const string InProgress = "InProgress";
        public const string AgentMissed = "AgentMissed";
        public const string ContactMissed = "ContactMissed";
        public const string Completed = "Completed";
    }

    public static class AssignmentType
    {
        public const string Agent = "Agent";
        public const string Automation = "Automation";
        public const string Workflow = "Workflow";
        public const string AI = "AI";
    }

    public static class AvailabilityStatus
    {
        public const string Available = "Available";
        public const string Unavailable = "Unavailable";
        public const string Busy = "Busy";
        public const string OutOfSchedule = "OutOfSchedule";
    }
    
    public static class MissedReason
    {
        public const string AgentsNotAvailable = "AgentsNotAvailable";
        public const string AgentsBusy = "AgentsBusy";
        public const string OutOfSchedule = "OutOfSchedule";
    }

    /// <summary>
    /// Priority levels for conversation routing - TEST PR REVIEW
    /// </summary>
    public static class ConversationPriority
    {
        public const int Low = 1;
        public const int Medium = 2;
        public const int High = 3;
        public const int Critical = 4;

        // TODO: Add VIP priority level later
        public const int MaxPriority = 100; // hardcoded magic number

        public static string GetPriorityName(int priority)
        {
            // This method has no null check and could be improved
            switch (priority)
            {
                case 1: return "Low";
                case 2: return "Medium";
                case 3: return "High";
                case 4: return "Critical";
                default: return "Unknown";
            }
        }
    }
}