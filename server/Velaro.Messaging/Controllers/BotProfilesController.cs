using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class BotProfilesController(MessagingContext context, BlobStorageService blobStorageService, BotProfileService botProfileService)
        : ClientControllerBase
    {
        private LoggingService<BotProfilesController> _logger = new();

        [HttpGet("list")]
        public async Task<IActionResult> ListAsync()
        {
            var botProfiles = await context.BotProfiles
                .AsNoTracking()
                .Where(x => x.SiteId == SiteId)
                .ToListAsync();

            return Ok(BotProfileViewModel.FromEntities(botProfiles));
        }

        [HttpPost]
        public async Task<IActionResult> UpsertAsync([FromForm] AddBotProfileForm form)
        {
            if (form == null)
            {
                return BadRequest();
            }

            var profile = new BotProfile
            {
                Id = form.Id,
                SiteId = SiteId,
                Name = form.Name
            };

            await botProfileService.UpsertAsync(profile);
            
            if (form.Picture != null)
            {
                var content = form.Picture.OpenReadStream();
                var imageUri =
                    await blobStorageService.UploadPublicAsync($"tenant/{SiteId}/bots/{profile.Id}/picture",
                        content);
                profile.Picture = $"{imageUri}?v={Guid.NewGuid()}";
                await botProfileService.UpsertAsync(profile);
            }

            return Ok(new BotProfileViewModel(profile));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync(DeleteBotProfileForm form)
        {
            if (form == null)
            {
                return BadRequest();
            }

            try
            {
                var botProfile = await context.BotProfiles
                    .AsNoTracking()
                    .Where(x => x.SiteId == SiteId)
                    .Where(x => x.Id == form.Id)
                    .FirstOrDefaultAsync();

                if (botProfile != null)
                {
                    context.Remove(botProfile);
                    await context.SaveChangesAsync();
                }
            }
            catch (DbUpdateException e)
            {
                _logger.Exception(new Exception("Failed to remove bot profile", e));
                return StatusCode(500, "There was a problem removing the bot profile. It may be in use.");
            }
            catch (Exception e)
            {
                _logger.Exception(new Exception("Failed to remove bot profile", e));
                return StatusCode(500, "There was a problem removing the bot profile.");
            }

            return StatusCode(204);
        }
    }

    public class AddBotProfileForm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public IFormFile Picture { get; set; }
    }


    public class DeleteBotProfileForm
    {
        public int Id { get; set; }
    }
}