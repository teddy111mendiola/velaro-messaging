using System.Threading.Tasks;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class TeamAvailabilityCondition : Condition
{
    public string Status { get; set; }
    public string Comparator { get; set; }

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var conversation = tools.EvaluatorModel.Conversation;
        if (tools.ServiceProvider.GetService(typeof(TeamAvailabilityService)) is not TeamAvailabilityService
            teamAvailabilityService)
        {
            throw new ConditionException("TeamAvailabilityService is not available.");
        }

        var availabilityResult =
            await teamAvailabilityService.GetTeamAvailabilityAsync(conversation.SiteId, conversation.TeamId);
        var result = Comparer.Compare(availabilityResult.TeamStatus, Status, Comparator);
        return ConditionResultFromBool(result);
    }
}