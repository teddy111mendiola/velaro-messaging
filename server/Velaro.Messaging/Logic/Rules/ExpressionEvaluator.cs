using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Logic.Rules;

public class ExpressionEvaluator(IServiceProvider serviceProvider, HttpRequestData httpRequestDataFromDI)
{
    public async Task<ExpressionResult> EvaluateAsync(Expression expression, IConvertForEval evalModel,
        HttpRequestData httpRequestData = null)
    {
        if (expression.Count == 0)
        {
            return new ExpressionResult
            {
                Passed = true
            };
        }

        var tools = new EvaluatorTools
        {
            ServiceProvider = serviceProvider,
            HttpRequestData = httpRequestData ?? httpRequestDataFromDI,
            EvaluatorModel = evalModel?.ConvertForEval() ?? new EvaluatorModel()
        };

        foreach (var group in expression)
        {
            var groupResult = await EvaluateConditionGroup(group, tools);
            if (groupResult.Passed)
            {
                return groupResult;
            }
        }

        return new ExpressionResult
        {
            Passed = false
        };
    }

    //Evaluate a group of conditions. They all have to pass
    private static async Task<GroupResult> EvaluateConditionGroup(List<SerializedCondition> group,
        EvaluatorTools tools)
    {
        var deferredConditions = new List<SerializedCondition>();

        foreach (var condition in group)
        {
            var result = await condition.EvaluateAsync(tools);
            switch (result)
            {
                case ConditionResult.Fail:
                    return new GroupResult
                    {
                        Passed = false
                    };
                case ConditionResult.Deferred:
                    deferredConditions.Add(condition);
                    break;
                case ConditionResult.Pass:
                    break;
            }
        }

        return new GroupResult
        {
            Passed = true,
            DeferredConditions = deferredConditions
        };
    }
}

public class Expression : List<List<SerializedCondition>>
{
}

public class EvaluatorTools
{
    public IServiceProvider ServiceProvider { get; init; }
    public HttpRequestData HttpRequestData { get; init; }
    public EvaluatorModel EvaluatorModel { get; init; }
}

public class ExpressionResult
{
    public bool Passed { get; set; }

    //if you have deferred conditions, it means the evaluator skipped these. you must evaluate them elsewhere
    public List<SerializedCondition> DeferredConditions { get; set; } = [];
}

public class GroupResult : ExpressionResult
{
}