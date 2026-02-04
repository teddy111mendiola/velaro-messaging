namespace Velaro.Messaging.Data
{
    public class SiteSettings
    {
        public int SiteId { get; set; }
        public string Timezone { get; set; } = "GMT Standard Time";
        public string TimezoneOrDefault => string.IsNullOrWhiteSpace(Timezone) ? "GMT Standard Time" : Timezone;
        public bool BlockPersonalEmails { get; set; } = false;
        public bool EnableContactSentimentBots { get; set; } = false;
        public bool EnableContactSentimentAgents { get; set; } = false;
    }
}