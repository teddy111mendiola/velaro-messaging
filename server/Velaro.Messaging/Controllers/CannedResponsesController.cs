using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class CannedResponsesController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("List/Site")]
        public async Task<IActionResult> GetSiteListAsync()
        {
            var responses = await context.CannedResponses
                .AsNoTracking()
                .Include(x => x.Teams)
                .Where(x => x.SiteId == SiteId)
                .ToListAsync();

            return Ok(CannedResponseViewModel.FromEntities(responses));
        }

        [HttpGet("List/User")]
        public async Task<IActionResult> GetUserListAsync()
        {
            var userTeamIds = await context.Teams
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.TeamUsers.Any(u => u.UserId == UserId))
                .Select(x => x.Id)
                .ToListAsync();

            var responses = await context.CannedResponses
                .AsNoTracking()
                .Include(x => x.Teams)
                .Where(x => x.SiteId == SiteId)
                .Where(x =>
                    x.IsGlobal ||
                    x.UserId == UserId ||
                    x.Teams.Any(t => userTeamIds.Contains(t.Id)))
                .ToListAsync();

            return Ok(CannedResponseViewModel.FromEntities(responses));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(long id)
        {
            var response = await context.CannedResponses
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            return Ok(new CannedResponseViewModel(response));
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(PostCannedResponseForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var responses = form.Responses;

            var teamIds = responses
                .SelectMany(x => x.TeamIds ?? [])
                .Distinct()
                .ToList();
            var teams = await context.Teams
                .Where(x => x.SiteId == SiteId)
                .Where(t => teamIds.Contains(t.Id))
                .ToListAsync();

            var newCannedResponses = new List<CannedResponse>();
            foreach (var response in responses)
            {
                newCannedResponses.AddRange(response.Messages
                    .Select(x => new CannedResponse
                    {
                        SiteId = SiteId,
                        UserId = response.UserId,
                        IsGlobal = response.IsGlobal,
                        Shortcut = response.Shortcut,
                        Teams = teams.Where(t => response.TeamIds.Contains(t.Id)).ToList(),
                        Message = x
                    })
                    .ToList());
            }

            await context.CannedResponses.AddRangeAsync(newCannedResponses);

            await context.SaveChangesAsync();

            return Ok(CannedResponseViewModel.FromEntities(newCannedResponses));
        }

        [HttpPut]
        public async Task<IActionResult> PutAsync(PutCannedResponseForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var formResponse = form.Response;
            var response = await context.CannedResponses
                .Include(x => x.Teams)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == formResponse.Id);

            if (response == null)
            {
                return NotFound();
            }

            var teamsToRemove = response.Teams
                .Where(t => !formResponse.TeamIds.Contains(t.Id))
                .ToList();

            foreach (var team in teamsToRemove)
            {
                response.Teams.Remove(team);
            }

            var responseTeamIds = response.Teams.Select(t => t.Id).ToList();
            var teamsToAdd = await context.Teams
                .Where(x => x.SiteId == SiteId)
                .Where(x => formResponse.TeamIds.Contains(x.Id))
                .Where(x => !responseTeamIds.Contains(x.Id))
                .ToListAsync();

            foreach (var team in teamsToAdd)
            {
                response.Teams.Add(team);
            }

            response.IsGlobal = formResponse.IsGlobal;
            response.UserId = formResponse.UserId;
            response.Shortcut = formResponse.Shortcut;
            response.Message = formResponse.Message;

            await context.SaveChangesAsync();

            return Ok(CannedResponseViewModel.FromEntities([response]));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(DeleteCannedResponseForm form)
        {
            var responses = await context.CannedResponses
                .Where(x => x.SiteId == SiteId)
                .Where(x => form.ResponseIds.Contains(x.Id)).ToListAsync();

            context.CannedResponses.RemoveRange(responses);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}