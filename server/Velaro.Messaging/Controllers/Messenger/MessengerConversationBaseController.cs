using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger;

[Route("Messenger/ConversationBase")]
public class MessengerConversationBaseController(
    ConversationBaseServiceFactory conversationBaseServiceFactory,
    MessagingContext context) : MessengerControllerBase
{
    [HttpGet("{id:long}")]
    public async Task<IActionResult> GetAsync(long id)
    {
        var conversationBase = await context.ConversationBases
            .Where(x => x.SiteId == SiteId)
            .Include(x => x.Team)
            .Include(x => x.Contact)
            .Include(x => x.SurveySubmissions)
            .Include(x => x.AssignedUser)
            .Include(x => x.AutomationJob.Bot)
            .Include(x => x.WorkflowJobs)
            .ThenInclude(x => x.Bot)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (conversationBase == null)
        {
            return NotFound();
        }

        return Ok(conversationBase.ToContactViewModel());
    }

    [HttpPost("SubmitSurvey")]
    public async Task<IActionResult> SubmitSurveyAsync([FromBody] SubmitSurveyForm form)
    {
        if (form == null)
        {
            return BadRequest("model missing");
        }

        var conversationBase = await context.ConversationBases
            .Where(x => x.SiteId == SiteId)
            .FirstOrDefaultAsync(x => x.Id == form.ConversationBaseId);

        if (conversationBase == null)
        {
            return NotFound();
        }

        conversationBaseServiceFactory.GetService(conversationBase.Type)
            .AddSurveyInfoToConversationBase(form.Survey, conversationBase);
        await context.SaveChangesAsync();

        return Ok();
    }
}

public class SubmitSurveyForm
{
    public long ConversationBaseId { get; set; }
    public SurveySubmissionForm Survey { get; set; }
}