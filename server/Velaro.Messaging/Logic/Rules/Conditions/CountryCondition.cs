using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class CountryCondition : Condition
{
    public string Country { get; set; }
    public string Comparator { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (tools.EvaluatorModel.Conversation == null)
        {
            throw new ConditionException("conversation null in country condition");
        }

        var countryName = tools.EvaluatorModel.Conversation.CountryName ?? string.Empty;
        var result = Comparer.Compare(countryName.ToLower(), Country.ToLower(), Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}
