namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UseAutomationRule : TriggerRule
{
    public override string Id => "use-automation";
}

public class UseAutomationRuleValue
{
    public string Automation { get; set; }
}