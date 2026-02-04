namespace Velaro.Messaging.Data
{
    public class MessengerLanguageConfig
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public string Language { get; set; } = "en";
        public string Greeting { get; set; } = "Hi {{ firstName | fallback: \"there\" }}";
        public string TeamIntro { get; set; } = "Ask a question or share feedback.";
        public string Title { get; set; } = "Chat here";
        public string Subtitle { get; set; } = "";
        public string StartTitle { get; set; } = "Start a conversation";
        public string StartSubtitle1 { get; set; } = "We're online!";
        public string StartSubtitle2 { get; set; } = "Average reply time a few minutes";
        public string WelcomeTitle { get; set; } = "My conversations";
        public string WelcomeSubtitle { get; set; } = "Welcome back! Let us know how can we help you today.";
        public string PrivacyTitle { get; set; } = "Privacy Policy";
        public string PrivacyUrl { get; set; } = "https://velaro.com/privacy-policy";
        public string ConvoListTitle { get; set; } = "Past Conversations";
        public string ConvoListSubtitle { get; set; } = "Start or continue a conversation or view past ones";
        public string ConnectingTitle { get; set; } = "Our team is online";
        public string ConnectingSubtitle { get; set; } = "We typically reply in a few minutes";
        public string ConnectingMessage { get; set; } = "Thank you for waiting!";
        public string ConnectingMessageLog { get; set; } = "Message Log";
        public string ConnectingSubmessage { get; set; } = "While we connect you to one of our agents, feel free to type your question below.";
        public string ConnectingAnimation { get; set; } = "https://assets4.lottiefiles.com/packages/lf20_l3awcbpv.json";
        public string WhatsAppTitle { get; set; } = "Velaro Team";
        public string WhatsAppSubTitle { get; set; } = "Connected via WhatsApp";
        public string WhatsAppResponseTime { get; set; } = "We usually respond within 2 hours";
        public string WhatsAppFormHeader { get; set; } = "Enter your information and our team will reach out to you.";
        public string WhatsAppFormFooter { get; set; } = "By submitting, you agree to have your personal data processed as described in our Privacy Policy";
        public string WhatsAppButton { get; set; } = "Start a WhatsApp conversation";
        public string SmsTitle { get; set; } = "Velaro Team";
        public string SmsSubTitle { get; set; } = "Connected via SMS";
        public string SmsResponseTime { get; set; } = "We usually respond within 30 minutes";
        public string SmsFormHeader { get; set; } = "Enter your information and we will text you back.";
        public string SmsFormFooter { get; set; } = "By submitting, you authorize Velaro to send text messages, offers and other information to the number you provided. Message & data rates may apply.";
        public string SmsButton { get; set; } = "Move chat to text";
        public string FacebookTitle { get; set; } = "Velaro Team";
        public string FacebookSubTitle { get; set; } = "Connected via Facebook Messenger";
        public string FacebookResponseTime { get; set; } = "We usually respond within 2 hours";
        public string FacebookFormHeader { get; set; } = "Enter your information and our team will reach out to you.";
        public string FacebookFormFooter { get; set; } = "By submitting, you agree to have your personal data processed as described in our Privacy Policy";
        public string FacebookButton { get; set; } = "Start a Messenger conversation";
        public string CalendlyUrl { get; set; } = "";
        public bool CalendlyEnabled { get; set; } = false;
        public string CalendlyTitle { get; set; } = "Schedule a meeting";
        public string CalendlySubTitle { get; set; } = "Select a time that works for you";
        public string Domain { get; set; }
        public string OfflineTitle { get; set; } = "Sorry, we are offline now";
        public string OfflineMessage { get; set; }
        public string ClickToCallTitle { get; set; } = "Start a call";
        public string ClickToCallMessage { get; set; }
        public string ClickToCallButton { get; set; } = "Start call";

        public static MessengerLanguageConfig LanguageDefault(string language)
        {
            var config = new MessengerLanguageConfig();

            switch (language)
            {
                case "en":
                    config.Greeting = "Hi {{ firstName | fallback: \"there\" }}";
                    config.TeamIntro = "Ask a question or share feedback.";
                    config.Title = "Chat here";
                    break;
                case "es":
                    config.Greeting = "Hola {{ firstName | fallback: \"there\" }}";
                    config.TeamIntro = "Haga una pregunta o comparta sus comentarios.";
                    config.Title = "Chatear aqui";
                    break;
            }

            return config;
        }
    }
}
