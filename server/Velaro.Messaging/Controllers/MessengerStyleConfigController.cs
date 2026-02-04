
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class MessengerStyleConfigController(MessagingContext context, BlobStorageService blobStorageService)
        : ClientControllerBase
    {
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllAsync()
        {
            var configs = await context.MessengerStyleConfigs
                .Where(x => x.SiteId == SiteId)
                .ToListAsync();
            
            if(configs.Count == 0)
            {
                var config = new MessengerStyleConfig {Name = "Style Config 1", SiteId = SiteId};
                context.MessengerStyleConfigs.Add(config);
                await context.SaveChangesAsync();
                configs.Add(config);
            }
            
            var viewModels = configs.Select(x => new MessengerStyleConfigViewModel(x));
            
            return Ok(viewModels);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync( [FromBody] MessengerStyleConfigForm form)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var config = new MessengerStyleConfig();
            
            if(form.Id == 0)
            {
                form.MapTo(config);
                context.MessengerStyleConfigs.Add(config);
                
            }
            else
            {
                config = await context.MessengerStyleConfigs
                    .Where(x => x.SiteId == SiteId && x.Id == form.Id)
                    .FirstOrDefaultAsync();
                form.MapTo(config);
            }
            
            await context.SaveChangesAsync();
            return Ok(new MessengerStyleConfigViewModel(config));
        }
        
        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromBody] AddStyleConfigModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existingName = context.MessengerStyleConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefault(x => x.Name == model.Name);

            if (existingName != null)
            {
                return BadRequest("A style config with that name already exists");
            }

            var config = new MessengerStyleConfig
            {
                Name = model.Name,
                SiteId = SiteId
            };
            context.MessengerStyleConfigs.Add(config);
            await context.SaveChangesAsync();
            return Ok(new MessengerStyleConfigViewModel(config));
        }
        
        [HttpPost("UploadLogo")]
        public async Task<IActionResult> UploadLogoAsync([FromForm]UploadLogoModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var blobName = MessengerStyleConfig.GetLogoBlobName(SiteId, model.Id);
            var uri = await blobStorageService.UploadPublicAsync(blobName, model.Logo.OpenReadStream());

            var config = await context.MessengerStyleConfigs
                .Where(x => x.SiteId == SiteId && x.Id == model.Id)
                .FirstOrDefaultAsync();
            
            config.LogoUrl = $"{uri}?v={Guid.NewGuid()}";
            await context.SaveChangesAsync();
            
            return Ok(new {config.LogoUrl});
        }
    }

    public class UploadLogoModel
    {
        [Required]
        public IFormFile Logo { get; set; }
        public int Id { get; set; }
    }
    
    public class AddStyleConfigModel
    {
        [Required]
        public string Name { get; set; }
    }

    public class MessengerStyleConfigForm
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string BackgroundColor { get; set; }
        public string ActionColor { get; set; }
        public string LauncherPosition { get; set; }
        public int SideSpacing { get; set; }
        public int BottomSpacing { get; set; }
        public bool ShowAgentTyping { get; set; }
        public bool ShowAgentMessageStatus { get; set; }
        public string Domain { get; set; }

        public void MapTo(MessengerStyleConfig config)
        {
            config.Id = Id;
            config.Name = Name;
            config.BackgroundColor = BackgroundColor;
            config.ActionColor = ActionColor;
            config.LauncherPosition = LauncherPosition;
            config.SideSpacing = SideSpacing;
            config.BottomSpacing = BottomSpacing;
            config.ShowAgentTyping = ShowAgentTyping;
            config.ShowAgentMessageStatus = ShowAgentMessageStatus;
            config.Domain = Domain;
        }
    }
}
