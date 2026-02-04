using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class TeamsController(
        MessagingContext context,
        TransferService transferService,
        TeamService teamService)
        : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync()
        {
            var groups = await teamService.GetTeamListAsync(SiteId);            
            return Ok(groups);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var group = await context.Teams
                .Include(x => x.TeamUsers)
                .Include(x => x.RoutingConfig)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (group == null)
            {
                return NotFound();
            }

            return Ok(new TeamViewModel(group));
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(TeamForm form)
        {
            var result = await teamService.CreateTeamAsync(form, SiteId);
    
            if (!result.IsSuccess)
            {
                return BadRequest(result.Error);
            }
    
            return Ok(result.Value);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, TeamForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingTeam = await context.Teams
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id != id)
                .Where(x => x.IsDeleted == false)
                .FirstOrDefaultAsync(x => x.Name == form.Name);

            if (existingTeam != null)
            {
                return BadRequest("A team with that name already exists.");
            }

            var team = await context.Teams
                .Include(x => x.RoutingConfig)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (team == null)
            {
                return NotFound();
            }

            team.Name = form.Name;
            team.IsDefault = form.IsDefault;
            team.EndConversationButtonEnabled = form.EndConversationButtonEnabled;
            team.TransferToAgentButtonEnabled = form.TransferToAgentButtonEnabled;
            team.RoutingConfig.RoutingAction = form.RoutingAction;
            team.RoutingConfig.UnassignAction = form.UnassignAction;
            team.RoutingConfig.RoutingType = form.RoutingType;
            team.RoutingConfig.InactiveAgentAction = form.InactiveAgentAction;
            team.RoutingConfig.UnassignWarningTime = form.UnassignWarningTime;
            team.RoutingConfig.UnassignTime = form.UnassignTime;
            team.RoutingConfig.AutoResolve = form.AutoResolve;
            team.RoutingConfig.AutoResolveTime = form.AutoResolveTime;
            team.RoutingConfig.BotAutoReassignmentTime = form.BotAutoReassignmentTime;
            team.RoutingConfig.BotAutoReassignment = form.BotAutoReassignment;

            var teamUsers = await context.TeamUsers
                .Where(x => x.Team.SiteId == SiteId)
                .Where(x => x.TeamId == id)
                .ToListAsync();

            context.TeamUsers.RemoveRange(teamUsers);

            await context.TeamUsers.AddRangeAsync(form.UserIds.Select(userId => new TeamUser
            {
                TeamId = id,
                UserId = userId
            }));

            await context.SaveChangesAsync();

            // todo: push a message to all users so they can re-load their group list.

            return Ok(new TeamViewModel(team));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var group = await context.Teams
                .Include(x => x.TeamUsers)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (group != null)
            {
                // todo: handle twitter integrations
                // todo: handle facebook integrations

                group.IsDeleted = true;
                context.TeamUsers.RemoveRange(group.TeamUsers);
                await context.SaveChangesAsync();
                // todo: push a message to all users so they can re-load their group list.
            }

            return NoContent();
        }

        [HttpPost("AssignTeam")]
        public async Task<IActionResult> AssignTeamAsync(AssignTeamModel model)
        {
            await transferService.TransferConversationAsync(new TransferRequest
            {
                ConversationBaseId = model.ConversationBaseId,
                TeamId = model.TeamId,
                SiteId = SiteId,
                InitiatingUserId = UserId,
                OnlyToAgents = true
            });
            return Ok();
        }

        public class AssignTeamModel
        {
            public long ConversationBaseId { get; set; }
            public int TeamId { get; set; }
        }
    }
}