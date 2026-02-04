using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers;

[Route("[controller]")]
public class ExportReportController(
    ConversationReportService conversationReportService,
    CsvExportService csvExportService)
    : ClientControllerBase
{
    [HttpPost]
    public async Task<IActionResult> ExportBreakdown(ReportSettings settings)
    {
        var breakdownData = await conversationReportService.GetBreakdownAsync(SiteId, settings);
        var fileName = $"ConversationBreakdown_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
        var stream = csvExportService.ToCsvStream(SiteId, breakdownData, fileName);
        return File(stream, "text/csv", fileName);
    }
}