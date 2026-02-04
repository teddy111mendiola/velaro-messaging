namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class DetermineStyleConfigRule : TriggerRule
{
    public override string Id => "determine-style-config";
}

public class DetermineStyleConfigRuleValue
{
    public string StyleConfig { get; set; }
}