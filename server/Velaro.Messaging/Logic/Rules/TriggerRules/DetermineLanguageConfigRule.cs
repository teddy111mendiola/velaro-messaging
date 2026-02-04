namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class DetermineLanguageConfigRule : TriggerRule
{
    public override string Id => "determine-language-config";
}

public class DetermineLanguageConfigRuleValue
{
    public string LanguageConfig { get; set; }
}