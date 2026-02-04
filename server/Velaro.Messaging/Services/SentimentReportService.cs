using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services;

public class SentimentReportService(ReadOnlyMessagingContext context)
{
    public async Task<ConversationSentimentOverviewResponse> GetConversationSentimentOverview(int siteId, SentimentReportSettings settings)
    {
        var query = GetConversationBaseQuery(siteId, settings);

        var conversations = await query
            .Select(c => new
            {
                c.Id,
                c.Sentiment,
                Date = c.StartTimestamp.Date,
                Notes = c.Notes
                    .Where(n => n.Text.StartsWith("Sentiment Score:") || n.Text.StartsWith("Customer Intent:"))
                    .Select(n => n.Text)
                    .ToList()
            })
            .ToListAsync();

        var totalConversations = conversations.Count;
        var positiveCount = conversations.Count(c => c.Sentiment == "positive");
        var negativeCount = conversations.Count(c => c.Sentiment == "negative");
        var neutralCount = conversations.Count(c => c.Sentiment == "neutral" || string.IsNullOrEmpty(c.Sentiment));

        // Calculate average sentiment score
        var scores = new List<int>();
        foreach (var conv in conversations)
        {
            var scoreNote = conv.Notes.FirstOrDefault(n => n.StartsWith("Sentiment Score:"));
            if (scoreNote != null)
            {
                var match = Regex.Match(scoreNote, @"(\d+)/10");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int score))
                {
                    scores.Add(score);
                }
            }
        }
        var avgScore = scores.Any() ? scores.Average() : 0;

        // Group by date
        var groupedData = conversations
            .GroupBy(c => c.Date)
            .Select(g => new ConversationSentimentOverviewDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Positive = g.Count(c => c.Sentiment == "positive"),
                Negative = g.Count(c => c.Sentiment == "negative"),
                Neutral = g.Count(c => c.Sentiment == "neutral" || string.IsNullOrEmpty(c.Sentiment)),
                Total = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToList();

        // Extract intent categories
        var intents = new Dictionary<string, int>();
        foreach (var conv in conversations)
        {
            var intentNote = conv.Notes.FirstOrDefault(n => n.StartsWith("Customer Intent:"));
            if (intentNote != null)
            {
                var intent = intentNote.Replace("Customer Intent:", "").Trim();
                // Take first sentence as category
                var category = intent.Split('.')[0];
                if (!string.IsNullOrEmpty(category))
                {
                    if (intents.ContainsKey(category))
                        intents[category]++;
                    else
                        intents[category] = 1;
                }
            }
        }

        var topIntents = intents
            .OrderByDescending(x => x.Value)
            .Take(10)
            .Select(x => new IntentCategory { Intent = x.Key, Count = x.Value })
            .ToList();

        var kpis = new List<SentimentKpi>
        {
            new()
            {
                Label = "Total with Ratings",
                Value = totalConversations
            },
            new()
            {
                Label = "Positive Ratings",
                Value = positiveCount,
                PercentPositive = totalConversations > 0 ? (double)positiveCount / totalConversations * 100 : 0
            },
            new()
            {
                Label = "Negative Ratings",
                Value = negativeCount,
                PercentNegative = totalConversations > 0 ? (double)negativeCount / totalConversations * 100 : 0
            },
            new()
            {
                Label = "Neutral Ratings",
                Value = neutralCount
            }
        };

        if (scores.Any())
        {
            kpis.Add(new SentimentKpi
            {
                Label = "Average Rating Score",
                Value = (int)Math.Round(avgScore),
                Change = avgScore
            });
        }

        return new ConversationSentimentOverviewResponse
        {
            Data = groupedData,
            Kpis = kpis,
            TopIntents = topIntents,
            ConversationsWithScores = scores.Count
        };
    }

    public async Task<List<ConversationSentimentBreakdownItem>> GetConversationSentimentBreakdown(int siteId, SentimentReportSettings settings)
    {
        var query = GetConversationBaseQuery(siteId, settings);

        if (!string.IsNullOrEmpty(settings.SentimentFilter))
        {
            query = query.Where(c => c.Sentiment == settings.SentimentFilter);
        }

        var conversations = await query
            .Include(c => c.Contact)
            .Include(c => c.Notes)
            .OrderByDescending(c => c.StartTimestamp)
            .Take(1000)
            .ToListAsync();

        var results = conversations.Select(c =>
        {
            var scoreNote = c.Notes
                .FirstOrDefault(n => n.Text.StartsWith("Sentiment Score:"));
            var intentNote = c.Notes
                .FirstOrDefault(n => n.Text.StartsWith("Customer Intent:"));

            int? score = null;
            if (scoreNote != null)
            {
                var match = Regex.Match(scoreNote.Text, @"(\d+)/10");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int s))
                {
                    score = s;
                }
            }

            var intent = intentNote?.Text.Replace("Customer Intent:", "").Trim();

            return new ConversationSentimentBreakdownItem
            {
                Id = c.Id.ToString(),
                ContactName = $"{c.Contact.FirstName} {c.Contact.LastName}".Trim(),
                Sentiment = c.Sentiment,
                SentimentScore = score,
                CustomerIntent = intent,
                StartTimestamp = c.StartTimestamp,
                MessageCount = c.Messages?.Count ?? 0
            };
        }).ToList();

        return results;
    }

    public async Task<SentimentOverviewResponse> GetOverview(int siteId, SentimentReportSettings settings)
    {
        var query = GetBaseQuery(siteId, settings);

        var sentimentCounts = await query
            .GroupBy(m => new { m.Sentiment, m.ContactSentiment, Date = m.Timestamp.Date })
            .Select(g => new SentimentDataPoint
            {
                Date = g.Key.Date,
                Sentiment = g.Key.Sentiment,
                ContactSentiment = g.Key.ContactSentiment,
                Count = g.Count()
            })
            .ToListAsync();

        var totalMessages = await query.CountAsync();
        var positiveCount = sentimentCounts.Where(x => 
            x.Sentiment == "positive" || x.ContactSentiment == "positive").Sum(x => x.Count);
        var negativeCount = sentimentCounts.Where(x => 
            x.Sentiment == "negative" || x.ContactSentiment == "negative").Sum(x => x.Count);
        var sentimentTotal = positiveCount + negativeCount;

        var groupedData = sentimentCounts
            .GroupBy(s => s.Date)
            .Select(g => new SentimentOverviewDataPoint
            {
                Date = g.Key.ToString("yyyy-MM-dd"),
                Positive = g.Where(x => x.Sentiment == "positive" || x.ContactSentiment == "positive").Sum(x => x.Count),
                Negative = g.Where(x => x.Sentiment == "negative" || x.ContactSentiment == "negative").Sum(x => x.Count),
                Total = g.Where(x => x.Sentiment == "positive" || x.ContactSentiment == "positive" || 
                                    x.Sentiment == "negative" || x.ContactSentiment == "negative").Sum(x => x.Count)
            })
            .OrderBy(x => x.Date)
            .ToList();

        var kpis = new List<SentimentKpi>
        {
            new()
            {
                Label = "Total Messages with Ratings",
                Value = sentimentTotal,
                PercentPositive = sentimentTotal > 0 ? (double)positiveCount / sentimentTotal * 100 : 0,
                PercentNegative = sentimentTotal > 0 ? (double)negativeCount / sentimentTotal * 100 : 0
            },
            new()
            {
                Label = "Positive Message Ratings",
                Value = positiveCount,
                PercentPositive = sentimentTotal > 0 ? (double)positiveCount / sentimentTotal * 100 : 0
            },
            new()
            {
                Label = "Negative Message Ratings",
                Value = negativeCount,
                PercentNegative = sentimentTotal > 0 ? (double)negativeCount / sentimentTotal * 100 : 0
            }
        };

        return new SentimentOverviewResponse
        {
            Data = groupedData,
            Kpis = kpis
        };
    }

    public async Task<List<SentimentBreakdownItem>> GetBreakdown(int siteId, SentimentReportSettings settings)
    {
        var query = GetBaseQuery(siteId, settings);

        if (!string.IsNullOrEmpty(settings.SentimentFilter))
        {
            query = query.Where(m => m.Sentiment == settings.SentimentFilter || 
                                     m.ContactSentiment == settings.SentimentFilter);
        }

        if (!string.IsNullOrEmpty(settings.SourceFilter))
        {
            query = settings.SourceFilter.ToLower() switch
            {
                "agent" => query.Where(m => m.User != null),
                "bot" => query.Where(m => m.Bot != null),
                "contact" => query.Where(m => m.User == null && m.Bot == null),
                _ => query
            };
        }

        var results = await query
            .Include(m => m.Conversation.Contact)
            .Include(m => m.User)
            .Include(m => m.Bot)
            .OrderByDescending(m => m.Timestamp)
            .Take(1000) // Limit for performance
            .Select(m => new SentimentBreakdownItem
            {
                Id = m.Id.ToString(),
                ConversationId = m.ConversationBaseId.ToString(),
                ContactName = m.Conversation.Contact.FirstName + " " + m.Conversation.Contact.LastName,
                AgentName = m.User != null ? m.User.FirstName + " " + m.User.LastName : null,
                BotName = m.Bot != null ? m.Bot.Name : null,
                MessageText = m.Text,
                Sentiment = m.Sentiment,
                ContactSentiment = m.ContactSentiment,
                Timestamp = m.Timestamp,
                Source = m.User != null ? "agent" : m.Bot != null ? "bot" : "contact"
            })
            .ToListAsync();

        return results;
    }

    private IQueryable<Data.Message> GetBaseQuery(int siteId, SentimentReportSettings settings)
    {
        var query = context.Messages
            .AsNoTracking()
            .Include(m => m.Conversation)
            .Where(m => m.Conversation.SiteId == siteId)
            .Where(m => m.Timestamp >= settings.Start)
            .Where(m => m.Timestamp <= settings.End);

        // Only include messages that have sentiment data
        query = query.Where(m => !string.IsNullOrEmpty(m.Sentiment) || !string.IsNullOrEmpty(m.ContactSentiment));

        return query;
    }

    private IQueryable<Data.Conversations.Conversation> GetConversationBaseQuery(int siteId, SentimentReportSettings settings)
    {
        var query = context.Conversations
            .AsNoTracking()
            .Include(c => c.Notes)
            .Include(c => c.Messages)
            .Where(c => c.SiteId == siteId)
            .Where(c => c.StartTimestamp >= settings.Start)
            .Where(c => c.StartTimestamp <= settings.End);

        // Only include conversations that have sentiment data
        query = query.Where(c => !string.IsNullOrEmpty(c.Sentiment));

        return query;
    }
}

public class ConversationSentimentOverviewResponse
{
    public List<ConversationSentimentOverviewDataPoint> Data { get; set; } = new();
    public List<SentimentKpi> Kpis { get; set; } = new();
    public List<IntentCategory> TopIntents { get; set; } = new();
    public int ConversationsWithScores { get; set; }
}

public class ConversationSentimentOverviewDataPoint
{
    public string Date { get; set; }
    public int Positive { get; set; }
    public int Negative { get; set; }
    public int Neutral { get; set; }
    public int Total { get; set; }
}

public class ConversationSentimentBreakdownItem
{
    public string Id { get; set; }
    public string ContactName { get; set; }
    public string Sentiment { get; set; }
    public int? SentimentScore { get; set; }
    public string CustomerIntent { get; set; }
    public DateTimeOffset StartTimestamp { get; set; }
    public int MessageCount { get; set; }
}

public class IntentCategory
{
    public string Intent { get; set; }
    public int Count { get; set; }
}

public class SentimentReportSettings
{
    public DateTimeOffset Start { get; set; }
    public DateTimeOffset End { get; set; }
    public string GroupBy { get; set; } = "day";
    public string SentimentFilter { get; set; }
    public string SourceFilter { get; set; }
}

public class SentimentOverviewResponse
{
    public List<SentimentOverviewDataPoint> Data { get; set; } = new();
    public List<SentimentKpi> Kpis { get; set; } = new();
}

public class SentimentOverviewDataPoint
{
    public string Date { get; set; }
    public int Positive { get; set; }
    public int Negative { get; set; }
    public int Total { get; set; }
}

public class SentimentKpi
{
    public string Label { get; set; }
    public int Value { get; set; }
    public double? Change { get; set; }
    public double? PercentPositive { get; set; }
    public double? PercentNegative { get; set; }
}

public class SentimentBreakdownItem
{
    public string Id { get; set; }
    public string ConversationId { get; set; }
    public string ContactName { get; set; }
    public string AgentName { get; set; }
    public string BotName { get; set; }
    public string MessageText { get; set; }
    public string Sentiment { get; set; }
    public string ContactSentiment { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string Source { get; set; }
}

public class SentimentDataPoint
{
    public DateTime Date { get; set; }
    public string Sentiment { get; set; }
    public string ContactSentiment { get; set; }
    public int Count { get; set; }
}