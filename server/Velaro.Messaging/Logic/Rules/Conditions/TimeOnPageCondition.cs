using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class TimeOnPageCondition : Condition
{
    public int Seconds { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        //this condition can only be evaluated on the client side
        //the server will always consider it as passed
        return Task.FromResult(ConditionResult.Deferred);
    }
}