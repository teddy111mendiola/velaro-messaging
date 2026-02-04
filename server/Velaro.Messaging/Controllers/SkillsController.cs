using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class SkillsController(
        MessagingContext context,
        IHubContext<ClientHub> hubContext,
        IMessageService messageService,
        MessengerHubSender messengerHub,
        ClientHubSender clientHub,
        IRoutingService routingService,
        IAssignmentService assignmentService,
        TransferService transferService)
        : ClientControllerBase
    {
        private readonly IHubContext<ClientHub> _hubContext = hubContext;
        private readonly IMessageService _messageService = messageService;
        private readonly MessengerHubSender _messengerHub = messengerHub;
        private readonly ClientHubSender _clientHub = clientHub;
        private readonly IRoutingService _routingService = routingService;
        private readonly IAssignmentService _assignmentService = assignmentService;

        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync()
        {
            var skills = await context.Skills
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    Id = x.Id,
                    x.Name,
                    x.IsDeleted,
                    x.AutoRoute,
                    x.AutoReassign,
                    x.RoutingType,
                    x.AutoUnassign,
                    x.UnassignTime
                })
                .ToListAsync();

            return Ok(skills);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var group = await context.Skills
                .Include(x => x.SkillUser)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (group == null)
            {
                return NotFound();
            }

            return Ok(new SkillViewModel(group));
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(SkillForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingSkill = await context.Skills
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Name == form.Name);

            if (existingSkill != null)
            {
                return BadRequest("A skill with that name already exists.");
            }

            // Make sure userIds that don't belong to this tenant can't be added to a group.

            var safeUserIds = await context.WorkspaceUsers
                .Where(x => x.SiteId == SiteId)
                .Where(x => form.UserIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            var skill = new Skill
            {
                SiteId = SiteId,
                Name = form.Name,
                SkillUser = safeUserIds.Select(userId => new SkillUser { UserId = userId }).ToList(),
                AutoRoute = form.AutoRoute,
                AutoReassign = form.AutoReassign,
                RoutingType = form.RoutingType,
                AutoUnassign = form.AutoUnassign,
                UnassignTime = form.UnassignTime
            };

            await context.Skills.AddAsync(skill);
            await context.SaveChangesAsync();

            // todo: push a message to all users so they can re-load their group list.

            return Ok(new SkillViewModel(skill));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, SkillForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingSkill = await context.Skills
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id != id)
                .FirstOrDefaultAsync(x => x.Name == form.Name);

            if (existingSkill != null)
            {
                return BadRequest("A skill with that name already exists.");
            }

            var group = await context.Skills
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (group == null)
            {
                return NotFound();
            }

            group.Name = form.Name;
            group.AutoRoute = form.AutoRoute;
            group.AutoReassign = form.AutoReassign;
            group.RoutingType = form.RoutingType;
            group.AutoUnassign = form.AutoUnassign;
            group.UnassignTime = form.UnassignTime;

            var groupUsers = await context.SkillUsers
                .Where(x => x.Skill.SiteId == SiteId)
                .Where(x => x.SkillId == id)
                .ToListAsync();

            context.SkillUsers.RemoveRange(groupUsers);

            await context.SkillUsers.AddRangeAsync(form.UserIds.Select(userId => new SkillUser
            {
                SkillId = id,
                UserId = userId
            }));

            await context.SaveChangesAsync();

            // todo: push a message to all users so they can re-load their group list.

            return Ok(new SkillViewModel(group));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var group = await context.Skills
                .Include(x => x.SkillUser)
                .Where(x => x.SiteId == SiteId)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (group != null)
            {
                // todo: handle twitter integrations
                // todo: handle facebook integrations

                group.IsDeleted = true;
                context.SkillUsers.RemoveRange(group.SkillUser);
                await context.SaveChangesAsync();
                // todo: push a message to all users so they can re-load their group list.
            }

            return NoContent();
        }

        [HttpPost("AssignSkill")]
        public async Task<IActionResult> AssignSkillAsync(AssignSkillModel model)
        {
            await transferService.TransferConversationAsync(new TransferRequest
            {
                ConversationBaseId = model.ConversationBaseId,
                SkillId = model.SkillId,
                SiteId = SiteId,
                InitiatingUserId = UserId,
                OnlyToAgents = true
            });

            return Ok();
        }

        public class AssignSkillModel
        {
            public long ConversationBaseId { get; set; }
            public int SkillId { get; set; }
        }
    }
}