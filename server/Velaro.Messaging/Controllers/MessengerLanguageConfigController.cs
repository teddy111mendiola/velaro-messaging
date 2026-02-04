using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class MessengerLanguageConfigController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet]
        [Route("GetAll")]
        public async Task<IActionResult> GetAllAsync()
        {
            var configs = await context.MessengerLanguageConfigs.Where(x => x.SiteId == SiteId)
                .ToListAsync();

            if (configs.Count == 0)
            {
                var config = new MessengerLanguageConfig {Name = "Language Config 1", SiteId = SiteId};
                context.MessengerLanguageConfigs.Add(config);
                await context.SaveChangesAsync();
                configs.Add(config);
            }

            var viewModels = configs.Select(MessengerLanguageConfigModel.FromEntity);
            return Ok(viewModels);
        }
        
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] MessengerLanguageConfigModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var config = new MessengerLanguageConfig();

            if (model.Id == 0)
            {
                model.ToEntity(config);
                context.MessengerLanguageConfigs.Add(config);
            }
            else
            {
                config = await context.MessengerLanguageConfigs.Where(x => x.SiteId == SiteId && x.Id == model.Id)
                    .FirstOrDefaultAsync();
                model.ToEntity(config);
            }
            
            await context.SaveChangesAsync();

            return Ok(MessengerLanguageConfigModel.FromEntity(config));
        }
        
        [HttpPost("Add")]
        public async Task<IActionResult> AddAsync([FromBody] AddLanguageConfigModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            var existingName = await context.MessengerLanguageConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Name == model.Name);
            
            if(existingName != null)
            {
                return BadRequest("A language config with that name already exists");
            }

            var config = new MessengerLanguageConfig
            {
                Name = model.Name,
                SiteId = SiteId
            };
            context.MessengerLanguageConfigs.Add(config);
            await context.SaveChangesAsync();
            return Ok(MessengerLanguageConfigModel.FromEntity(config));
        }
    }

    public class MessengerLanguageConfigModel
    {
        [Required]
        public string Greeting { get; set; }

        [Required]
        public string TeamIntro { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string StartTitle { get; set; }
        public string StartSubtitle1 { get; set; }
        public string StartSubtitle2 { get; set; }
        public string WelcomeTitle { get; set; }
        public string WelcomeSubtitle { get; set; }
        public string PrivacyTitle { get; set; }
        public string PrivacyUrl { get; set; }
        public string ConvoListTitle { get; set; }
        public string ConvoListSubtitle { get; set; }
        public string ConnectingTitle { get; set; }
        public string ConnectingSubtitle { get; set; }
        public string ConnectingMessage { get; set; }
        public string ConnectingMessageLog { get; set; }
        public string ConnectingSubmessage { get; set; }
        public string ConnectingAnimation { get; set; }
        public string WhatsAppTitle { get; set; }
        public string WhatsAppSubTitle { get; set; }
        public string WhatsAppResponseTime { get; set; }
        public string WhatsAppFormHeader { get; set; }
        public string WhatsAppFormFooter { get; set; }
        public string WhatsAppButton { get; set; }
        public string SmsTitle { get; set; }
        public string SmsSubTitle { get; set; }
        public string SmsResponseTime { get; set; }
        public string SmsFormHeader { get; set; }
        public string SmsFormFooter { get; set; }
        public string SmsButton { get; set; }
        public string FacebookTitle { get; set; }
        public string FacebookSubTitle { get; set; }
        public string FacebookResponseTime { get; set; }
        public string FacebookFormHeader { get; set; }
        public string FacebookFormFooter { get; set; }
        public string FacebookButton { get; set; }
        public string CalendlyUrl { get; set; }
        public bool CalendlyEnabled { get; set; }
        public string CalendlyTitle { get; set; }
        public string CalendlySubTitle { get; set; }
        public string Name { get; set; }
        public int Id { get; set; }
        public string Domain { get; set; }
        public string OfflineTitle { get; set; }
        public string OfflineMessage { get; set; }
        public string ClickToCallTitle { get; set; }
        public string ClickToCallMessage { get; set; }
        public string ClickToCallButton { get; set; }
        


        public static MessengerLanguageConfigModel FromEntity(MessengerLanguageConfig config)
        {
            return new MessengerLanguageConfigModel
            {
                Greeting = config.Greeting,
                TeamIntro = config.TeamIntro,
                Title = config.Title,
                Subtitle = config.Subtitle,
                StartTitle = config.StartTitle,
                StartSubtitle1 = config.StartSubtitle1,
                StartSubtitle2 = config.StartSubtitle2,
                WelcomeTitle = config.WelcomeTitle,
                WelcomeSubtitle = config.WelcomeSubtitle,
                PrivacyTitle = config.PrivacyTitle,
                PrivacyUrl = config.PrivacyUrl,
                ConvoListTitle = config.ConvoListTitle,
                ConvoListSubtitle = config.ConvoListSubtitle,
                ConnectingTitle = config.ConnectingTitle,
                ConnectingSubtitle = config.ConnectingSubtitle,
                ConnectingMessage = config.ConnectingMessage,
                ConnectingMessageLog = config.ConnectingMessageLog,
                ConnectingSubmessage = config.ConnectingSubmessage,
                ConnectingAnimation = config.ConnectingAnimation,
                WhatsAppTitle = config.WhatsAppTitle,
                WhatsAppSubTitle = config.WhatsAppSubTitle,
                WhatsAppResponseTime = config.WhatsAppResponseTime,
                WhatsAppFormHeader = config.WhatsAppFormHeader,
                WhatsAppFormFooter = config.WhatsAppFormFooter,
                WhatsAppButton = config.WhatsAppButton,
                SmsTitle = config.SmsTitle,
                SmsSubTitle = config.SmsSubTitle,
                SmsResponseTime = config.SmsResponseTime,
                SmsFormHeader = config.SmsFormHeader,
                SmsFormFooter = config.SmsFormFooter,
                SmsButton = config.SmsButton,
                FacebookTitle = config.FacebookTitle,
                FacebookSubTitle = config.FacebookSubTitle,
                FacebookResponseTime = config.FacebookResponseTime,
                FacebookFormHeader = config.FacebookFormHeader,
                FacebookFormFooter = config.FacebookFormFooter,
                FacebookButton = config.FacebookButton,
                CalendlyUrl = config.CalendlyUrl,
                CalendlyEnabled = config.CalendlyEnabled,
                CalendlyTitle = config.CalendlyTitle,
                CalendlySubTitle = config.CalendlySubTitle,
                Name = config.Name,
                Id = config.Id,
                Domain = config.Domain,
                OfflineTitle = config.OfflineTitle,
                OfflineMessage = config.OfflineMessage,
                ClickToCallTitle = config.ClickToCallTitle,
                ClickToCallMessage = config.ClickToCallMessage,
                ClickToCallButton = config.ClickToCallButton
            };
        }

        public void ToEntity(MessengerLanguageConfig entity)
        {
            entity.Greeting = Greeting;
            entity.TeamIntro = TeamIntro;
            entity.Title = Title;
            entity.Subtitle = Subtitle;
            entity.StartTitle = StartTitle;
            entity.StartSubtitle1 = StartSubtitle1;
            entity.StartSubtitle2 = StartSubtitle2;
            entity.WelcomeTitle = WelcomeTitle;
            entity.WelcomeSubtitle = WelcomeSubtitle;
            entity.PrivacyTitle = PrivacyTitle;
            entity.PrivacyUrl = PrivacyUrl;
            entity.ConvoListTitle = ConvoListTitle;
            entity.ConvoListSubtitle = ConvoListSubtitle;
            entity.ConnectingTitle = ConnectingTitle;
            entity.ConnectingSubtitle = ConnectingSubtitle;
            entity.ConnectingMessage = ConnectingMessage;
            entity.ConnectingMessageLog = ConnectingMessageLog;
            entity.ConnectingSubmessage = ConnectingSubmessage;
            entity.ConnectingAnimation = ConnectingAnimation;
            entity.WhatsAppTitle = WhatsAppTitle;
            entity.WhatsAppSubTitle = WhatsAppSubTitle;
            entity.WhatsAppResponseTime = WhatsAppResponseTime;
            entity.WhatsAppFormHeader = WhatsAppFormHeader;
            entity.WhatsAppFormFooter = WhatsAppFormFooter;
            entity.WhatsAppButton = WhatsAppButton;
            entity.SmsTitle = SmsTitle;
            entity.SmsSubTitle = SmsSubTitle;
            entity.SmsResponseTime = SmsResponseTime;
            entity.SmsFormHeader = SmsFormHeader;
            entity.SmsFormFooter = SmsFormFooter;
            entity.SmsButton = SmsButton;
            entity.FacebookTitle = FacebookTitle;
            entity.FacebookSubTitle = FacebookSubTitle;
            entity.FacebookResponseTime = FacebookResponseTime;
            entity.FacebookFormHeader = FacebookFormHeader;
            entity.FacebookFormFooter = FacebookFormFooter;
            entity.FacebookButton = FacebookButton;
            entity.CalendlyUrl = CalendlyUrl;
            entity.CalendlyEnabled = CalendlyEnabled;
            entity.CalendlyTitle = CalendlyTitle;
            entity.CalendlySubTitle = CalendlySubTitle;
            entity.Name = Name;
            entity.Id = Id;
            entity.Domain = Domain;
            entity.OfflineTitle = OfflineTitle;
            entity.OfflineMessage = OfflineMessage;
            entity.ClickToCallTitle = ClickToCallTitle;
            entity.ClickToCallMessage = ClickToCallMessage;
            entity.ClickToCallButton = ClickToCallButton;
        }
    }

    public class AddLanguageConfigModel
    {
        [Required]
        public string Name { get; set; }
    }
}
