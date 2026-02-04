using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimeZoneConverter;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("Dashboard")]
    public class DashboardController(ReadOnlyMessagingContext readOnlyContext) : ClientControllerBase
    {
        [HttpPost("Kpi")]
        public async Task<IActionResult> GetDataAsync([FromBody] KpiFilterModel filter)
        {
            var timeZoneInfo = filter.GetTimeZoneInfo();
            var (from, to) = ParseDateRange(filter.DateRange, timeZoneInfo);

            var query = readOnlyContext.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.StartTimestamp >= from && x.StartTimestamp <= to);

            var resolvedConversationCount = await query
                .CountAsync(x => x.Status == ConversationStatus.Resolved);

            var unresolvedConversationCount = await query
                .CountAsync(x => x.Status == ConversationStatus.Open);

            var unassignedConversationCount = await query
                .CountAsync(x => x.AssignedUserId == null);

            var waitTimes = await query
                .Where(x => x.StartTimestamp != null)
                .Where(x => x.FirstResponseTimestamp != null)
                .Select(x => (x.FirstResponseTimestamp - x.StartTimestamp).Value.Milliseconds)
                .ToListAsync();

            int? longestWaitTime = null;
            double? averageWaitTime = null;

            if (waitTimes.Any())
            {
                longestWaitTime = waitTimes.Max();
                averageWaitTime = waitTimes.Average();
            }

            return Ok(new
            {
                resolvedConversationCount,
                unresolvedConversationCount,
                totalConversationCount = resolvedConversationCount + unresolvedConversationCount,
                unassignedConversationCount,
                longestWaitTime,
                averageWaitTime
            });
        }

        [HttpPost("Conversations")]
        public async Task<IActionResult> GetConversationsAsync([FromBody] ConversationsFilter filter)
        {
            var timeZoneInfo = filter.GetTimeZoneInfo();
            var (from, to) = ParseDateRange(filter.DateRange, timeZoneInfo);

            var query = readOnlyContext.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.StartTimestamp >= from && x.StartTimestamp <= to)
                .Where(x => x.Status == ConversationStatus.Resolved);

            var totalRecords = query.Count();

            var conversations = await query
                .OrderBy(x => x.StartTimestamp)
                .Select(x => new
                {
                    x.Id,
                    x.Source,
                    x.StartTimestamp,
                    x.FirstResponseTimestamp,
                    x.EndTimestamp,
                    Contact = new
                    {
                        x.Contact.Id,
                        x.Contact.Name,
                        x.Contact.DisplayName,
                        x.Contact.Picture,
                    },
                    AssignedUser = new
                    {
                        Name = x.AssignedUser.DisplayName
                    }
                })
                .Skip((filter.CurrentPage - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return Ok(new
            {
                conversations,
                totalRecords
            });
        }

        [HttpPost("Chart")]
        public async Task<IActionResult> GetChartAsync([FromBody] ChartFilter filter)
        {
            var data = filter.DateRange switch
            {
                "Today" => await GetChartDataByHourAsync(filter),
                "Yesterday" => await GetChartDataByHourAsync(filter),
                "ThisWeek" => await GetChartDataByDayOfWeekAsync(filter),
                "LastWeek" => await GetChartDataByDayOfWeekAsync(filter),
                "ThisMonth" => await GetChartDataByDayAsync(filter),
                "LastMonth" => await GetChartDataByDayAsync(filter),
                "Last30Days" => await GetChartDataByDayAsync(filter),
                "Last60Days" => await GetChartDataByDayAsync(filter),
                "Last90Days" => await GetChartDataByDayAsync(filter),
                _ => throw new Exception($"date range {filter.DateRange} unsupported")
            };

            return Ok(data);
        }

        private async Task<IEnumerable<object>> GetChartDataByHourAsync(ChartFilter filter)
        {
            var timeZoneInfo = filter.GetTimeZoneInfo();

            var (from, to) = ParseDateRange(filter.DateRange, timeZoneInfo);

            var query = readOnlyContext.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.StartTimestamp >= from && x.StartTimestamp <= to);

            var items = await query
                .Where(x => x.FirstResponseTimestamp != null)
                .Select(x => new { x.StartTimestamp, x.FirstResponseTimestamp })
                .ToListAsync();

            var grouping = items
                .GroupBy(x => GetHour(x.StartTimestamp, timeZoneInfo))
                .ToDictionary(x => x.Key, x => x.AsEnumerable());

            var hours = new List<int>();

            for (var i = 0; i < 24; i++)
            {
                hours.Add(i);
            }

            var data = hours.Select(hour =>
            {
                var name = hour < 10 ? $"0{hour}:00" : $"{hour}:00";

                if (!grouping.ContainsKey(hour))
                {
                    return new { name, max = (double)0, avg = (double)0 };
                }

                var values = grouping[hour].ToList();

                return new
                {
                    name,
                    max = values.Max(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds),
                    avg = values.Average(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds)
                };
            });

            return data;
        }

        private async Task<IEnumerable<object>> GetChartDataByDayAsync(ChartFilter filter)
        {
            var timeZoneInfo = filter.GetTimeZoneInfo();

            var (from, to) = ParseDateRange(filter.DateRange, timeZoneInfo);

            var query = readOnlyContext.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.StartTimestamp >= from && x.StartTimestamp <= to);

            var items = await query
                .Where(x => x.FirstResponseTimestamp != null)
                .Select(x => new { x.StartTimestamp, x.FirstResponseTimestamp })
                .ToListAsync();

            var grouping = items
                .GroupBy(x => GetDayStart(x.StartTimestamp, timeZoneInfo))
                .ToDictionary(x => x.Key, x => x.AsEnumerable());

            var startDay = GetDayStart(from, timeZoneInfo);
            var endDay = GetDayStart(to, timeZoneInfo);

            var dates = new List<DateTime>();

            for (var i = startDay; i < endDay; i += TimeSpan.FromDays(1))
            {
                dates.Add(i);
            }

            var data = dates.Select(date =>
            {
                var name = date.ToString("d");

                if (!grouping.ContainsKey(date))
                {
                    return new { name, max = (double)0, avg = (double)0 };
                }

                var values = grouping[date].ToList();

                return new
                {
                    name,
                    max = values.Max(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds),
                    avg = values.Average(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds)
                };
            });

            return data;
        }

        private async Task<IEnumerable<object>> GetChartDataByDayOfWeekAsync(ChartFilter filter)
        {
            var timeZoneInfo = filter.GetTimeZoneInfo();

            var (from, to) = ParseDateRange(filter.DateRange, timeZoneInfo);

            var query = readOnlyContext.Conversations
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.StartTimestamp >= from && x.StartTimestamp <= to);

            var items = await query
                .Where(x => x.StartTimestamp != null && x.FirstResponseTimestamp != null)
                .Select(x => new { x.StartTimestamp, x.FirstResponseTimestamp })
                .ToListAsync();

            var grouping = items
                .GroupBy(x => GetDayOfWeek(x.StartTimestamp, timeZoneInfo))
                .ToDictionary(x => x.Key, x => x.AsEnumerable());

            var days = new List<DayOfWeek>
            {
                DayOfWeek.Sunday,
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday
            };

            var data = days.Select(day =>
            {
                var name = day.ToString();

                if (!grouping.ContainsKey(day))
                {
                    return new { name, max = (double)0, avg = (double)0 };
                }

                var values = grouping[day].ToList();

                return new
                {
                    name,
                    max = values.Max(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds),
                    avg = values.Average(x =>
                        (x.FirstResponseTimestamp.GetValueOrDefault() - x.StartTimestamp)
                        .TotalMilliseconds)
                };
            });

            return data;
        }

        private DayOfWeek GetDayOfWeek(DateTimeOffset dateTimeOffset, TimeZoneInfo timeZoneInfo)
        {
            var localTime = TimeZoneInfo.ConvertTime(dateTimeOffset, timeZoneInfo);
            return localTime.DayOfWeek;
        }

        private int GetHour(DateTimeOffset dateTimeOffset, TimeZoneInfo timeZoneInfo)
        {
            var localTime = TimeZoneInfo.ConvertTime(dateTimeOffset, timeZoneInfo);
            return localTime.Hour;
        }

        private DateTime GetDayStart(DateTimeOffset dateTimeOffset, TimeZoneInfo timeZoneInfo)
        {
            var localTime = TimeZoneInfo.ConvertTime(dateTimeOffset, timeZoneInfo);
            return localTime.Date;
        }

        private static (DateTimeOffset, DateTimeOffset) ParseDateRange(string dateRange, TimeZoneInfo timeZoneInfo)
        {
            var dateRangeGenerator = new DateRangeGenerator(timeZoneInfo: timeZoneInfo);

            var (from, to) = dateRange switch
            {
                "Today" => dateRangeGenerator.Today(),
                "Yesterday" => dateRangeGenerator.Yesterday(),
                "ThisWeek" => dateRangeGenerator.ThisWeek(),
                "LastWeek" => dateRangeGenerator.LastWeek(),
                "ThisMonth" => dateRangeGenerator.ThisMonth(),
                "LastMonth" => dateRangeGenerator.LastMonth(),
                "Last30Days" => dateRangeGenerator.LastDays(30),
                "Last60Days" => dateRangeGenerator.LastDays(60),
                "Last90Days" => dateRangeGenerator.LastDays(90),
                _ => throw new Exception($"date range {dateRange} unsupported")
            };

            return (new DateTimeOffset(from), new DateTimeOffset(to));
        }
    }

    public class ConversationsFilter : IDashboardFilter
    {
        public string DateRange { get; set; }
        public string TimeZone { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }

    public class KpiFilterModel : IDashboardFilter
    {
        public string DateRange { get; set; }
        public string TimeZone { get; set; }
    }

    public class ChartFilter : IDashboardFilter
    {
        public string DateRange { get; set; }
        public string TimeZone { get; set; }
    }

    public interface IDashboardFilter
    {
        public string TimeZone { get; set; }
    }

    public static class DashboardFilterExtensions
    {
        private static readonly ILoggingService LoggingService = new LoggingService<DashboardController>();

        public static TimeZoneInfo GetTimeZoneInfo(this IDashboardFilter filter)
        {
            if (filter.TimeZone == null)
            {
                return TimeZoneInfo.Utc;
            }

            try
            {
                return TZConvert.GetTimeZoneInfo(filter.TimeZone);
            }
            catch (Exception)
            {
                LoggingService.Error($"Failed to convert {filter.TimeZone}");
                return TimeZoneInfo.Utc;
            }
        }
    }
}