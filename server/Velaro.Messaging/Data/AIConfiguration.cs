namespace Velaro.Messaging.Data
{
    public class AIConfiguration
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public string Prompt { get; set; }
        public string DataUrls { get; set; }
        public string DatasetId { get; set; } //apify dataset id
        public string Status { get; set; } //crawling, scraping, vectorizing, ready 
        public string Tone { get; set; }
        public string AIModel { get; set; } = AiModel.GPT4o_mini;
        public string Language { get; set; }
        public string ReplyLength { get; set; }
        public bool KnowledgeRestriction { get; set; }
        public bool FollowUp { get; set; }
        public bool RateResponse { get; set; }
        public bool ActivityCheck { get; set; }
        public int UsageLimit { get; set; }
        public string UsageLimitWarning { get; set; }
        public double Temperature { get; set; }
        public string AzureDeploymentName { get; set; }
        public string IndexName { get; set; }
        public string VectorSearchMethod { get; set; } = VectorMethod.None;
        public bool ConversationEscalation { get; set; }
        public bool SentimentDetection { get; set; }
        public string EscalationRules { get; set; }
        public string EscalationMode { get; set; }
    }
    public static class VectorMethod
    {
        public const string None = "None";
        public const string Website = "Website";
        public const string File = "File";
    }

    public static class AiModel
    {
        public const string GPT4 = "velaro-gpt-4";
        public const string GPT4o = "velaro-gpt-4o";
        public const string GPT4o_mini = "velaro-gpt-4o-mini";
        public const string GPT5 = "velaro-gpt-5";
        public const string GPT5_mini = "velaro-gpt-5-mini";
        public const string Gemini_Flash = "gemini-2.0-flash";
        public const string Gemini_Pro = "gemini-1.5-pro";
        public const string Claude_3_Haiku = "claude-3-haiku-20240307";
        public const string Claude_3_5_Haiku = "claude-3-5-haiku-20241022";
        public const string Clause_3_5_Sonnet = "claude-3-5-sonnet-20240620";
    }
    
}