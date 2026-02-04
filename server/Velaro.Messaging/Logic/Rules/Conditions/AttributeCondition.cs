using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class AttributeCondition : Condition
{
    public string Attribute { get; set; }
    public string Comparator { get; set; }
    public string Value { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var attributeValue = tools.EvaluatorModel.GetDataValue(Attribute) ?? string.Empty;
        var result = Comparer.Compare(attributeValue, Value, Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}