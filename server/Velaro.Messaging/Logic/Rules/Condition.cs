using System;
using System.Threading.Tasks;
using Velaro.Messaging.Logic.Rules.Conditions;

namespace Velaro.Messaging.Logic.Rules;

public abstract class Condition
{
    public abstract Task<ConditionResult> EvaluateAsync(EvaluatorTools tools);

    protected ConditionResult ConditionResultFromBool(bool input)
    {
        return input ? ConditionResult.Pass : ConditionResult.Fail;
    }
}

public class SerializedCondition : Condition
{
    public string Type { get; set; } //ConditionTypes
    public string Data { get; set; }

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var condition = ConditionDeserializer.Deserialize(Type, Data);
        return await condition.EvaluateAsync(tools);
    }
}

public enum ConditionResult
{
    Fail,
    Pass,

    //deferred conditions can't be evaluated here. Someone else has to handle it
    //ex: time on page conditions are evaluated on the client side 
    Deferred
}

public class ConditionException(string message) : Exception(message);