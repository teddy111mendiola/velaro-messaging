using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class TimeOfDayCondition : Condition
{
    public string From { get; set; }
    public string To { get; set; }

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (string.IsNullOrWhiteSpace(From) || string.IsNullOrWhiteSpace(To))
            throw new ConditionException("From and To are required for TimeOfDayCondition");

        var siteService = tools.ServiceProvider.GetService<ISiteSettingsService>();
        var now = await siteService.ConvertToSiteTime(tools.HttpRequestData.SiteId.GetValueOrThrow(), DateTime.UtcNow);
        var from = DateTime.Parse(From);
        var to = DateTime.Parse(To);
        var result = now.TimeOfDay >= from.TimeOfDay && now.TimeOfDay <= to.TimeOfDay;
        return ConditionResultFromBool(result);
    }
}