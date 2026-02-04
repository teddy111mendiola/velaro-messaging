using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class DomainCondition : Condition
{
    public string Domain { get; set; }
    public string Comparator { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var result = Comparer.Compare(tools.HttpRequestData.Domain, Domain, Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}