namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public class UsePostchatSurveyRule : TriggerRule
{
    public override string Id => "use-postchat-survey";
}

public class UsePostchatSurveyValue
{
    public int SurveyId { get; set; }
}