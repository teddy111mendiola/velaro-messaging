namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class ResolveChatRule : TriggerRule
{
    public override string Id => "resolve-chat";
}

public class ResolveChatRuleValue
{
    public string Minutes { get; set; }
}