using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.TriggerRules;

public partial class TriggerRuleRunner(ExpressionEvaluator evaluator, RuleService ruleService)
{
    private async Task<TV> RunTriggerRuleAsync<T, TV>(int siteId, IConvertForEval evalModel)
        where T : TriggerRule, new()
        where TV : class
    {
        var triggerRule = new T();
        var rules = await ruleService.GetForTriggerAsync(siteId, triggerRule.Id);
        var passedRule = await rules.FirstOrDefaultAsync(async x => await RulePassesAsync(x, evalModel));
        return passedRule == null ? null : JsonConvert.DeserializeObject<TV>(passedRule.ValueJson);
    }

    private async Task<bool> RulePassesAsync(Rule rule, IConvertForEval evalModel)
    {
        var expression = JsonConvert.DeserializeObject<Expression>(rule.RuleJson);
        var result = await evaluator.EvaluateAsync(expression, evalModel);
        return result.Passed;
    }
}