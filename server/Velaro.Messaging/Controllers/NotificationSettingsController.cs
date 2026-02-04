using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class NotificationSettingsController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            var settings = await context.NotificationSettings.SingleOrDefaultAsync(x => x.WorkspaceUserId == UserId);

            if (settings == null)
            {
                settings = new NotificationSettings();
            }

            var model = new NotificationSettingsViewModel(settings);
            return Ok(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAsync(NotificationSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var settings = await context.NotificationSettings.SingleOrDefaultAsync(x => x.WorkspaceUserId == UserId);

            if (settings == null)
            {
                settings = new NotificationSettings
                {
                    WorkspaceUserId = UserId
                };

                context.NotificationSettings.Add(settings);
            }

            settings.NewConversations = model.NewConversations;
            settings.ConversationAssigned = model.ConversationAssigned;
            settings.NewMessages = model.NewMessages;
            settings.UnassignWarning = model.UnassignWarning;
            settings.TextAlerts = model.TextAlerts;
            settings.StickyAlerts = model.StickyAlerts;
            settings.StickyDuration = model.StickyDuration;

            await context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class NotificationSettingsViewModel
    {
        public NotificationSettingsViewModel()
        {
        }

        public NotificationSettingsViewModel(NotificationSettings settings)
        {
            NewConversations = settings.NewConversations;
            ConversationAssigned = settings.ConversationAssigned;
            NewMessages = settings.NewMessages;
            TextAlerts = settings.TextAlerts;
            StickyAlerts = settings.StickyAlerts;
            StickyDuration = settings.StickyDuration;
        }

        public bool NewConversations { get; set; }
        public bool ConversationAssigned { get; set; }
        public bool NewMessages { get; set; }
        public bool UnassignWarning { get; set; } = true;
        public bool TextAlerts { get; set; }
        public bool StickyAlerts { get; set; }
        public int StickyDuration { get; set; }
    }
}
