namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UsePrechatSurveyRule : TriggerRule
{
    public override string Id => "use-prechat-survey";
}

public class UsePrechatSurveyValue
{
    public int SurveyId { get; set; }
}