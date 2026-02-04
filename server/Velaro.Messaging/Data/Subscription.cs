namespace Velaro.Messaging.Data;

public class Subscription
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    
    // Features
    public bool EnableWeb { get; set; }
    public bool EnableSms { get; set; }
    public bool EnableEmail { get; set; }
    public bool EnableWhatsapp { get; set; }
    public bool EnableIvr { get; set; }
    public bool EnableFacebook { get; set; }
    public bool EnableNetsuite { get; set; }
    public bool EnableAutomation { get; set; }
    public bool EnableAI { get; set; }
    public bool EnableWorkflowRules { get; set; }
    public bool EnableFormstack { get; set; }
    public bool EnableContactManager { get; set; }
    public bool EnableKnowledgeBase { get; set; }
    public bool EnableInvitations { get; set; }
    public bool EnableTicketing { get; set; }
    public bool EnableClickToCall { get; set; }
    public bool EnableSemanticSearch { get; set; }
    public int MaxIndexCount { get; set; } = 1;
    public int InboxRetentionDays { get; set; } = 30;
    public bool EnableAdvancedAIFeatures { get; set; }
    public bool EnableAccela { get; set; }
    public bool EnableCoBrowse { get; set; }
    public bool EnableShopify { get; set; }
}

public static class Feature
{
    public const string Web = "Web";
    public const string Sms = "Sms";
    public const string Email = "Email";
    public const string Whatsapp = "Whatsapp";
    public const string Ivr = "IVR";
    public const string Facebook = "Facebook";
    public const string Netsuite = "Netsuite";
    public const string Automation = "Automation";
    public const string AI = "AI";
    public const string WorkflowRules = "WorkflowRules";
    public const string Formstack = "Formstack";
    public const string ContactManager = "ContactManager";
    public const string KnowledgeBase = "KnowledgeBase";
    public const string Invitations = "Invitations";
    public const string Ticketing = "Ticketing";
    public const string ClickToCall = "ClickToCall";
    public const string EnableSemanticSearch = "EnableSemanticSearch";
    public const string MaxIndexCount = "MaxIndexCount";
    public const string EnableAdvancedAIFeatures = "EnableAdvancedAIFeatures";
    public const string EnableCoBrowse = "EnableCoBrowse";
}

