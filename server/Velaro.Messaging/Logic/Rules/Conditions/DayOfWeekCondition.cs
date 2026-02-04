using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class DayOfWeekCondition : Condition
{
    public IReadOnlyList<string> DaysOfWeek { get; set; }

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        var siteService = tools.ServiceProvider.GetService<ISiteSettingsService>();
        var date = await siteService.ConvertToSiteTime(tools.HttpRequestData.SiteId.GetValueOrThrow(), DateTime.UtcNow);
        var normalizedDays = DaysOfWeek.Select(NormalizeDayOfWeek).ToList();
        var result = normalizedDays.Contains(date.DayOfWeek.ToString());
        return ConditionResultFromBool(result);
    }

    private string NormalizeDayOfWeek(string dayOfWeek)
    {
        return dayOfWeek switch
        {
            "mon" or "monday" => "Monday",
            "tues" or "tuesday" => "Tuesday",
            "wed" or "wednesday" => "Wednesday",
            "thurs" or "thursday" => "Thursday",
            "fri" or "friday" => "Friday",
            "sat" or "saturday" => "Saturday",
            "sun" or "sunday" => "Sunday",
            _ => ""
        };
    }
}