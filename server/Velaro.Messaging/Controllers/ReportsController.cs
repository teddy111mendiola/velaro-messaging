using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class ReportsController(ConversationReportService conversationReportService, SentimentReportService sentimentReportService)
    : ClientControllerBase
{
    [HttpPost("conversation-overview")]
    public async Task<IActionResult> ConversationOverviewAsync(ReportSettings settings)
    {
        var results = await conversationReportService.GetOverview(SiteId, settings);
        return Ok(results);
    }

    [HttpPost("conversation-breakdown")]
    public async Task<IActionResult> ConversationBreakdownAsync(ReportSettings settings)
    {
        var results = await conversationReportService.GetBreakdownAsync(SiteId, settings);
        return Ok(results);
    }

    [HttpPost("sentiment-overview")]
    public async Task<IActionResult> SentimentOverviewAsync(SentimentReportSettings settings)
    {
        var results = await sentimentReportService.GetOverview(SiteId, settings);
        return Ok(results);
    }

    [HttpPost("sentiment-breakdown")]
    public async Task<IActionResult> SentimentBreakdownAsync(SentimentReportSettings settings)
    {
        var results = await sentimentReportService.GetBreakdown(SiteId, settings);
        return Ok(results);
    }

    [HttpPost("conversation-sentiment-overview")]
    public async Task<IActionResult> ConversationSentimentOverviewAsync(SentimentReportSettings settings)
    {
        var results = await sentimentReportService.GetConversationSentimentOverview(SiteId, settings);
        return Ok(results);
    }

    [HttpPost("conversation-sentiment-breakdown")]
    public async Task<IActionResult> ConversationSentimentBreakdownAsync(SentimentReportSettings settings)
    {
        var results = await sentimentReportService.GetConversationSentimentBreakdown(SiteId, settings);
        return Ok(results);
    }
}