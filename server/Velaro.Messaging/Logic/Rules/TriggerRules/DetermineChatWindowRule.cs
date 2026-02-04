namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class DetermineChatWindowRule : TriggerRule
{
    public override string Id => "determine-chat-window";
}

public class DetermineChatWindowRuleValue
{
    public string ChatWindow { get; set; }
}