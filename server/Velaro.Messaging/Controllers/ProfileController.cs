using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Shared;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class ProfileController(MessagingContext context, BlobStorageService blobStorageService)
        : ClientControllerBase
    {
        [HttpGet("Me")]
        public async Task<IActionResult> GetMeAsync()
        {
            var user = await context.WorkspaceUsers
                .AsNoTracking()
                .Include(x => x.TeamUsers)
                .Include(x => x.SkillUser)
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Email == User.Identity.Name);

            if (user == null)
            {
                return NotFound();
            }

            return Ok(new ProfileViewModel(user));
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromForm]UpdateProfileForm form)
        {
            var soundEnabled = form.SoundEnabled == "true";
            var workspaceUser = await context.WorkspaceUsers.Include(x => x.TeamUsers).SingleOrDefaultAsync(x => x.Id == UserId);

            if (form.Picture != null)
            {
                var content = form.Picture.OpenReadStream();
                var imageUri = await blobStorageService.UploadPublicAsync($"tenant/{SiteId}/user/{UserId}/picture", content);
                workspaceUser.Picture = $"{imageUri.ToString()}?v={Guid.NewGuid()}";
            }

            workspaceUser.DisplayName = form.DisplayName;
            workspaceUser.FirstName = form.FirstName;
            workspaceUser.LastName = form.LastName;
            workspaceUser.Phone = form.Phone;
            workspaceUser.Language = form.Language;
            workspaceUser.Timezone = form.Timezone;
            workspaceUser.Country = form.Country;
            workspaceUser.SoundEnabled = soundEnabled;
            workspaceUser.NewConversationSound = form.NewConversationSound;
            workspaceUser.NewMessageSound = form.NewMessageSound;
            workspaceUser.ChatTranslationsEnabled = form.ChatTranslationsEnabled;
            workspaceUser.RepeatAlertsEnabled = form.RepeatAlertsEnabled;
            await context.SaveChangesAsync();

            return Ok(new ProfileViewModel(workspaceUser));
        }
        
        [HttpPost("UpdateProfilePicture")]
        public async Task<IActionResult> UpdateProfilePictureAsync([FromForm] UpdateProfilePictureForm form)
        {
            var workspaceUser = await context.WorkspaceUsers.Include(x => x.TeamUsers).SingleOrDefaultAsync(x => x.Id == UserId);

            if (form.Picture != null)
            {
                var content = form.Picture.OpenReadStream();
                var imageUri = await blobStorageService.UploadPublicAsync($"tenant/{SiteId}/user/{UserId}/picture", content);
                workspaceUser.Picture = $"{imageUri.ToString()}?v={Guid.NewGuid()}";
            }

            await context.SaveChangesAsync();

            return Ok(workspaceUser.Picture);
        }
        
        [HttpPost("ResetProfilePicture")]
        public async Task<IActionResult> ResetProfilePictureAsync()
        {
            var workspaceUser = await context.WorkspaceUsers.Include(x => x.TeamUsers).SingleOrDefaultAsync(x => x.Id == UserId);

            workspaceUser.Picture = AppSettings.DefaultHeadshotUrl;

            await context.SaveChangesAsync();

            return Ok(workspaceUser.Picture);
        }
    }

    public class UpdateProfileForm
    {
        [Required(ErrorMessage = "Display name is required.")]
        public string DisplayName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Language { get; set; }
        public string Phone { get; set; }
        public string Timezone { get; set; }
        public string Country { get; set; }
        public string SoundEnabled { get; set; }
        public string NewConversationSound { get; set; }
        public string NewMessageSound { get; set; }
        public bool ChatTranslationsEnabled { get; set; }
        public bool RepeatAlertsEnabled { get; set; }
        public IFormFile Picture { get; set; }
    }
    
    public class UpdateProfilePictureForm
    {
        public IFormFile Picture { get; set; }
    }
}
