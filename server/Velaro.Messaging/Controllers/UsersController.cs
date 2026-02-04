using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.ViewModels;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class UsersController(MessagingContext context, HttpClient httpClient, ConfigContext configContext)
        : ClientControllerBase
    {
        [HttpGet("List")]
        public async Task<IActionResult> GetListAsync()
        {
            var workspaceUser = await context.WorkspaceUsers.Include(x => x.TeamUsers)
                .SingleAsync(x => x.Id == UserId);
            var users = new List<WorkspaceUser>();

            if (workspaceUser.Roles.Contains("Administrator"))
            {
                users = await context.WorkspaceUsers.Include(x => x.TeamUsers)
                    .Include(x => x.SkillUser)
                    .Where(x => x.SiteId == SiteId)
                    .Where(x => x.IsDeleted == false)
                    .ToListAsync();
            }
            else
            {
                foreach (var teamId in workspaceUser.TeamUsers)
                {
                    var teamUsers = await context.WorkspaceUsers.Include(x => x.TeamUsers)
                        .Where(x => x.SiteId == SiteId)
                        .Where(x => x.TeamUsers.Any(y => y.TeamId == teamId.TeamId))
                        .Where(x => x.IsDeleted == false)
                        .ToListAsync();
                    users.AddRange(teamUsers);
                }
            }

            var distinctUsers = users.Distinct().ToList();

            return Ok(UserViewModel.FromEntities(distinctUsers));
        }

        [HttpGet("List/{id:int}")]
        public async Task<IActionResult> GetListAsync(int id)
        {
            var teamUsers = await context.WorkspaceUsers.Include(x => x.TeamUsers)
                .Include(x => x.SkillUser)
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.TeamUsers.Any(y => y.TeamId == id))
                .Where(x => x.IsDeleted == false)
                .ToListAsync();

            return Ok(UserViewModel.FromEntities(teamUsers));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            var user = await context.WorkspaceUsers
                .Include(x => x.TeamUsers)
                .Include(x => x.SkillUser)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            return Ok(new UserViewModel(user));
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync(UserForm form)
        {
            var user = await context.WorkspaceUsers.Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Email == form.Email);

            if (user != null)
            {
                return BadRequest("A user with this email address already exists.");
            }

            var v10User = await configContext.ApplicationUsers
                .Where(x => x.UserName == form.Email)
                .FirstOrDefaultAsync();

            user = new WorkspaceUser();
            await context.WorkspaceUsers.AddAsync(user);

            // Make sure the user can only be added to groups that belong to this tenant.

            var safeTeamIds = await context.Teams
                .Where(x => x.SiteId == SiteId)
                .Where(x => form.TeamIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            var numberOfUsers = context.WorkspaceUsers.Count();

            user.Email = form.Email;
            user.DisplayName = form.FirstName + " " + form.LastName;
            user.FirstName = form.FirstName;
            user.LastName = form.LastName;
            //user.Picture = AppSettings.DefaultHeadshotUrl;
            user.IsDeleted = false;
            user.TeamUsers = safeTeamIds.Select(teamId => new TeamUser { TeamId = teamId }).ToList();
            user.SiteId = SiteId;
            user.LicenseStatus = UserLicenseStatus.Invited;
            user.Roles = form.Roles;
            user.MaxChats = form.MaxChats;

            if (v10User != null)
            {
                user.VelaroUserId = v10User.UserId;
                user.LicenseStatus = UserLicenseStatus.Active;
            }

            await context.SaveChangesAsync();

            if (v10User != null) return Ok(new UserViewModel(user));

            var isAdmin = form.Roles.Contains("Administrator");

            var isManager = !isAdmin;

            var json = JsonConvert.SerializeObject(new
            {
                emailAddress = form.Email,
                workspaceUserId = user.Id,
                isAdmin = isAdmin,
                isManager = isManager,
            });

            var url = $"{AppSettings.V10MainApiUrl}/v1/{SiteId}/Messaging/createnewuserrequest";

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", AppSettings.VelaroAuthKey);

            var resp = await httpClient.SendAsync(request);
            var respContent = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                throw new Exception(respContent);
            }

            return Ok(new UserViewModel(user));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync(int id, UserForm form)
        {
            var user = await context.WorkspaceUsers
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return NotFound();
            }

            if (IsRemovingLastAdmin(user.Id, form.Roles))
            {
                return BadRequest("The operation has failed. The site must always have at least one admin.");
            }

            user.DisplayName = form.DisplayName;
            user.FirstName = form.FirstName;
            user.LastName = form.LastName;
            var groupUsers = await context.TeamUsers
                .Where(x => x.Team.SiteId == SiteId)
                .Where(x => x.UserId == id)
                .ToListAsync();

            context.TeamUsers.RemoveRange(groupUsers);

            await context.TeamUsers.AddRangeAsync(form.TeamIds.Select(groupId => new TeamUser
            {
                TeamId = groupId,
                UserId = id
            }));

            var skillUsers = await context.SkillUsers
                .Where(x => x.Skill.SiteId == SiteId)
                .Where(x => x.UserId == id)
                .ToListAsync();

            context.SkillUsers.RemoveRange(skillUsers);

            await context.SkillUsers.AddRangeAsync(form.SkillIds.Select(groupId => new SkillUser
            {
                SkillId = groupId,
                UserId = id
            }));
            user.Roles = form.Roles;
            user.MaxChats = form.MaxChats;

            await context.SaveChangesAsync();

            // todo: push a message to this user so they can re-load their group list.

            return Ok(new UserViewModel(user));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var user = await context.WorkspaceUsers
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (user == null) return NoContent();

            var teamUsersToDelete = await context.TeamUsers
                .Where(x => x.Team.SiteId == SiteId)
                .Where(x => x.UserId == id)
                .ToListAsync();

            context.TeamUsers.RemoveRange(teamUsersToDelete);

            user.IsDeleted = true;
            await context.SaveChangesAsync();

            // todo: push a message to this user to log them out.

            return NoContent();
        }

        [HttpPost("Bulk")]
        public async Task<IActionResult> BulkPostAsync(BulkUserForm form)
        {
            if (form?.UserIds == null)
            {
                return BadRequest("Missing UserIds");
            }

            var users = await context.WorkspaceUsers
                .Where(x => x.SiteId == SiteId)
                .Where(x => form.UserIds.Contains(x.Id))
                .ToListAsync();

            foreach (var user in users)
            {
                user.MaxChats = form.MaxChats;
            }

            await context.SaveChangesAsync();

            return Ok();
        }

        public bool IsRemovingLastAdmin(int userId, List<string> roles)
        {
            if (roles.Contains("Administrator")) return false;

            var workspaceUsers = context.WorkspaceUsers
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.IsDeleted == false)
                .Where(x => x.Id != userId)
                .ToList();

            return !workspaceUsers.Any(x => x.Roles.Contains("Administrator"));
        }
    }

    public class UserForm
    {
        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "A valid email is required.")]
        public string Email { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Required(ErrorMessage = "Please enter a display name.")]
        public string DisplayName { get; set; }

        [Required(ErrorMessage = "Please select at least one team.")]
        public IEnumerable<int> TeamIds { get; set; }

        [Required(ErrorMessage = "Please select at least one role.")]
        public List<string> Roles { get; set; }

        public IEnumerable<int> SkillIds { get; set; }

        [Range(1, 16)] public int MaxChats { get; set; }
    }

    public class BulkUserForm
    {
        [Required(ErrorMessage = "Please select at least one user.")]
        public IEnumerable<int> UserIds { get; set; }

        [Range(1, 16)] public int MaxChats { get; set; }
    }
}