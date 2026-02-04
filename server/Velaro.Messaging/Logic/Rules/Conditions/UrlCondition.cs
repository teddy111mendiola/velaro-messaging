using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class UrlCondition : Condition
{
    public string Url { get; set; }
    public string Comparator { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var result = Comparer.Compare(tools.HttpRequestData.Href, Url, Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}