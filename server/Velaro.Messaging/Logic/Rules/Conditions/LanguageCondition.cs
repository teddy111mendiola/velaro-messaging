using System.Threading.Tasks;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class LanguageCondition : Condition
{
    public string Language { get; set; }
    public string Comparator { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (tools.EvaluatorModel.Contact == null)
        {
            throw new ConditionException("contact null in language condition");
        }

        var contactLanguageCode = tools.EvaluatorModel.Contact.Language ?? string.Empty;

        var conditionLanguageCode = LanguageService.GetLanguageCode(Language) ?? Language;

        var result = Comparer.Compare(contactLanguageCode.ToLower(), conditionLanguageCode.ToLower(), Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}
