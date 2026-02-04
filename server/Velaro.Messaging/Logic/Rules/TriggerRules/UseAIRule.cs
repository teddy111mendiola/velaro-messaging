namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UseAIRule : TriggerRule
{
    public override string Id => "use-ai";
}

public class UseAIRuleValue
{
    public string AiConfig { get; set; }
}