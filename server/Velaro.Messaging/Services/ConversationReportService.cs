using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Controllers;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Extensions;

namespace Velaro.Messaging.Services;

public class ConversationReportService(ReadOnlyMessagingContext context)
{
    public async Task<List<ConversationReportOverviewItem>> GetOverview(int siteId, ReportSettings settings)
    {
        var results = await Query(siteId, settings)
            .Select(x => new ConversationReportOverviewItem(x))
            .ToListAsync();

        return results;
    }

    public async Task<IEnumerable<ConversationReportBreakdownItem>> GetBreakdownAsync(int siteId,
        ReportSettings settings)
    {
        var query = Query(siteId, settings);

        query = ApplyFilters(query, settings);

        var results = await query
            .Select(x => new ConversationReportBreakdownItem(x))
            .ToListAsync();

        return results;
    }

    private IQueryable<ConversationBase> Query(int siteId, ReportSettings settings)
    {
        return context.ConversationBases
            .AsNoTracking()
            .OrderByDescending(x => x.StartTimestamp)
            .Include(x => x.Team)
            .Include(x => x.Contact)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.StartTimestamp >= settings.Start)
            .Where(x => x.StartTimestamp <= settings.End);
    }

    private IQueryable<ConversationBase> ApplyFilters(IQueryable<ConversationBase> query, ReportSettings settings)
    {
        foreach (var filter in settings.Filters)
        {
            switch (filter.Column)
            {
                case "id":
                    query = query.Where(x => x.Id == long.Parse(filter.Value));
                    break;
                case "team":
                    query = query.Where(x => x.Team.Name.Contains(filter.Value));
                    break;
                case "source":
                    query = query.Where(x => x.Source.Contains(filter.Value));
                    break;
                case "start":
                    if (DateTimeOffset.TryParse(filter.Value, out var start))
                    {
                        var result = start;
                        query = query.Where(x => x.StartTimestamp >= result);
                    }

                    break;
                case "firstResponse":
                    if (DateTimeOffset.TryParse(filter.Value, out var firstResponse))
                    {
                        query = query.Where(x => x.FirstResponseTimestamp >= firstResponse);
                    }

                    break;
                case "end":
                    if (DateTimeOffset.TryParse(filter.Value, out var end))
                    {
                        query = query.Where(x => x.EndTimestamp <= end);
                    }

                    break;
                case "duration":
                    if (TimeSpan.TryParse(filter.Value, out var duration))
                    {
                        query = query.Where(x =>
                            (x.EndTimestamp ?? DateTimeOffset.UtcNow) - x.StartTimestamp >= duration);
                    }

                    break;
                case "contactFirstName":
                    query = query.Where(x => x.Contact.FirstName.Contains(filter.Value));
                    break;
                case "contactLastName":
                    query = query.Where(x => x.Contact.LastName.Contains(filter.Value));
                    break;
                case "contactEmail":
                    query = query.Where(x => x.Contact.Email.Contains(filter.Value));
                    break;
                case "status":
                    query = query.Where(x => x.Status.Contains(filter.Value));
                    break;
            }
        }

        return query;
    }
}

public class ConversationReportOverviewItem(ConversationBase conversationBase)
{
    public string Status { get; set; } = conversationBase.Status;
    public DateTimeOffset Date { get; set; } = conversationBase.StartTimestamp;
}

public class ConversationReportBreakdownItem(ConversationBase conversationBase)
{
    public long Id { get; set; } = conversationBase.Id;
    public int SiteId { get; set; } = conversationBase.SiteId;
    public string Team { get; set; } = conversationBase.Team.Name;
    public string Source { get; set; } = conversationBase.Source;
    public DateTimeOffset Start { get; set; } = conversationBase.StartTimestamp;
    public DateTimeOffset? FirstResponse { get; set; } = conversationBase.FirstResponseTimestamp;
    public DateTimeOffset? End { get; set; } = conversationBase.EndTimestamp;

    public TimeSpan Duration { get; set; } =
        (conversationBase.EndTimestamp ?? DateTimeOffset.UtcNow) - conversationBase.StartTimestamp;

    public long ContactId { get; set; } = conversationBase.Contact.Id;
    public string ContactFirstName { get; set; } = conversationBase.Contact.FirstName;
    public string ContactLastName { get; set; } = conversationBase.Contact.LastName;
    public string ContactEmail { get; set; } = conversationBase.Contact.Email;
    public string Status { get; set; } = conversationBase.Status;
}

public class ReportSettings
{
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }

    public List<ReportFilter> Filters { get; set; } = [];
}

public class ReportFilter
{
    public string Column { get; set; }
    public string Operator { get; set; } // contains | not_contains
    public string Value { get; set; }
}