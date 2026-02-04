namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UseUnavailableSurveyRule : TriggerRule
{
    public override string Id => "use-unavailable-survey";
}

public class UseUnavailableSurveyValue
{
    public int SurveyId { get; set; }
}