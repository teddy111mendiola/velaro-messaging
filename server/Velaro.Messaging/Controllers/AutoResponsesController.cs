using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("AutoResponses")]
    public class AutoResponsesController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync()
        {
            var autoResponses = await context.AutoResponses
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .Select(x => new AutoResponseViewModel(x))
                .ToListAsync();

            return Ok(autoResponses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var autoResponse = await context.AutoResponses
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            return Ok(new AutoResponseViewModel(autoResponse));
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(AutoResponseForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var autoResponse = new AutoResponse
            {
                SiteId = SiteId,
                GroupId = form.GroupId,
                Timezone = form.Timezone,
                Title = form.Title,
                EndMinutes = form.EndMinutes,
                MessageText = form.MessageText,
                SpecificDay = form.SpecificDay,
                SpecificMonth = form.SpecificMonth,
                SpecificYear = form.SpecificYear,
                StartMinutes = form.StartMinutes,
                DaysOfWeek = form.DaysOfWeek,
                IsAllDay = form.IsAllDay
            };

            await context.AutoResponses.AddAsync(autoResponse);
            await context.SaveChangesAsync();
            return Ok(new AutoResponseViewModel(autoResponse));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, AutoResponseForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var autoResponse = await context.AutoResponses
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (autoResponse == null)
            {
                return NotFound();
            }

            autoResponse.GroupId = form.GroupId;
            autoResponse.Timezone = form.Timezone;
            autoResponse.Title = form.Title;
            autoResponse.EndMinutes = form.EndMinutes;
            autoResponse.MessageText = form.MessageText;
            autoResponse.SpecificDay = form.SpecificDay;
            autoResponse.SpecificMonth = form.SpecificMonth;
            autoResponse.SpecificYear = form.SpecificYear;
            autoResponse.StartMinutes = form.StartMinutes;
            autoResponse.DaysOfWeek = form.DaysOfWeek;
            autoResponse.IsAllDay = form.IsAllDay;

            await context.SaveChangesAsync();
            return Ok(new AutoResponseViewModel(autoResponse));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var autoResponse = await context.AutoResponses
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (autoResponse != null)
            {
                context.AutoResponses.Remove(autoResponse);
                await context.SaveChangesAsync();
            }

            return NoContent();
        }
    }
}
