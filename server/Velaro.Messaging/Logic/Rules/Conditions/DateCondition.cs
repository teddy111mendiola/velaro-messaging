using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Logic.Rules.Conditions;

public class DateCondition : Condition
{
    public string Date { get; set; }
    public string Comparator { get; set; }
    public bool Recurring { get; set; } = false;

    public override async Task<ConditionResult> EvaluateAsync(EvaluatorTools tools)
    {
        if (string.IsNullOrWhiteSpace(Date))
            throw new ConditionException("Date is required for DateCondition");

        var siteService = tools.ServiceProvider.GetService<ISiteSettingsService>();
        var now = await siteService.ConvertToSiteTime(tools.HttpRequestData.SiteId.GetValueOrThrow(), DateTime.UtcNow);

        if (Recurring)
        {
            // Parse as month/day only (e.g., "12/25" for recurring yearly holidays)
            var parts = Date.Split('/');
            if (parts.Length != 2)
                throw new ConditionException("Recurring date must be in MM/dd format (e.g., 12/25)");

            if (!int.TryParse(parts[0], out var month) || !int.TryParse(parts[1], out var day))
                throw new ConditionException("Recurring date must contain valid numeric month and day");

            if (month < 1 || month > 12)
                throw new ConditionException("Month must be between 1 and 12");

            if (day < 1 || day > 31)
                throw new ConditionException("Day must be between 1 and 31");

            var result = Comparator switch
            {
                "equals" => now.Month == month && now.Day == day,
                "notEquals" => !(now.Month == month && now.Day == day),
                _ => throw new ConditionException("Recurring dates only support 'equals' or 'notEquals' comparators")
            };
            return ConditionResultFromBool(result);
        }
        else
        {
            // Existing behavior - full date comparison with year
            var date = DateTime.Parse(Date);
            var result = Comparer.Compare(now.Date, date.Date, Comparator);
            return ConditionResultFromBool(result);
        }
    }
}