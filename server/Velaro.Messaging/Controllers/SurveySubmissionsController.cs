using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class SurveySubmissionsController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("list")]
        public async Task<IActionResult> ListAsync(long conversationBaseId)
        {
            var surveySubmissions = await context.SurveySubmissions
                .AsNoTracking()
                .Include(x => x.Answers)
                .Where(x => x.ConversationBaseId == conversationBaseId)
                .Where(x => x.Answers.Count > 0)
                .ToListAsync();

            return Ok(SurveySubmissionViewModel.ToList(surveySubmissions));
        }
    }
}