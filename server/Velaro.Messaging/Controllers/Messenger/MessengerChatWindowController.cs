using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Utilities.Models;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerChatWindowController(
        MessagingContext context,
        HttpRequestData httpRequestData,
        TriggerRuleRunner triggerRuleRunner)
        : MessengerControllerBase
    {
        private readonly HttpRequestData _httpRequestData = httpRequestData;
        private static readonly ILoggingService Logger = new LoggingService<MessengerLanguageConfigController>();

        [HttpGet("Messenger/ChatWindow")]
        public async Task<IActionResult> GetAsync()
        {
            var contact = await context.Contacts
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == ContactId)
                .FirstOrDefaultAsync();

            var result = await triggerRuleRunner.RunDetermineChatWindowRuleAsync(SiteId, contact);

            ChatWindow config;

            if (result == null)
            {
                config = new ChatWindow
                {
                    LanguageConfig = new MessengerLanguageConfig(),
                    StyleConfig = new MessengerStyleConfig()
                };
            }
            else
            {
                config = await context.ChatWindows
                    .Where(x => x.SiteId == SiteId && x.Name == result.ChatWindow)
                    .FirstOrDefaultAsync() ?? new ChatWindow
                {
                    LanguageConfig = new MessengerLanguageConfig(),
                    StyleConfig = new MessengerStyleConfig()
                };
            }

            var chatWindow = new MessengerChatWindowModel(config);
            return Ok(chatWindow);
        }
    }
    
    public class MessengerChatWindowModel(ChatWindow chatWindow)
    {
        public MessengerStyleConfigViewModel StyleConfig { get; set; } = new (chatWindow.StyleConfig);
        public MessengerLanguageConfigModel LanguageConfig { get; set; } = MessengerLanguageConfigModel.FromEntity(chatWindow.LanguageConfig);
    }
}