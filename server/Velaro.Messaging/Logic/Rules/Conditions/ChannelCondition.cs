using System.Threading.Tasks;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class ChannelCondition : Condition
{
    public string Channel { get; set; }
    public string Comparator { get; set; }

    public override Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (tools.EvaluatorModel.Conversation == null)
        {
            throw new ConditionException("conversation null in channel condition");
        }

        var result = Comparer.Compare(tools.EvaluatorModel.Conversation.Source.ToLower(), Channel.ToLower(),
            Comparator);
        return Task.FromResult(ConditionResultFromBool(result));
    }
}