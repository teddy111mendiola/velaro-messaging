using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class TeamCondition : Condition
{
    public List<int> TeamIds { get; set; }
    public string Comparator { get; set; }

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (TeamIds == null || TeamIds.Count == 0)
        {
            return ConditionResult.Fail;
        }

        var teamId = await GetTeamIdAsync(tools);

        var result = Comparer.Compare(TeamIds, teamId, Comparator);
        return ConditionResultFromBool(result);
    }

    private static async Task<int> GetTeamIdAsync(EvaluatorTools tools)
    {
        //check team of conversation first
        var conversation = tools.EvaluatorModel.Conversation;
        if (conversation != null)
        {
            return conversation.TeamId;
        }

        //then check team of request source
        var deploymentService = tools.ServiceProvider.GetService<DeploymentService>();
        var team = await deploymentService.GetTeamFromRequestDataAsync();
        return team.Id;
    }
}