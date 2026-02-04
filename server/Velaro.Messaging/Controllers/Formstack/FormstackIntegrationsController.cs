using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Services;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Controllers.Formstack{

    [Route("Formstack/Integrations")]
    public class FormstackIntegrationsController(
        MessagingContext context,
        IFormstackApi formstackApi,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub)
        : ClientControllerBase
    {
        [HttpGet("GetConfig")]
        public async Task<IActionResult> GetAsync()
        {
            var formstackConfig = await context.FormstackConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();

            if (formstackConfig != null)
            {
                var decryptedToken = EncryptionService.Decrypt(formstackConfig.Token);
                formstackConfig.Token = decryptedToken;
            }
            
            return Ok(formstackConfig);
        }

        [HttpPost("SaveConfig")]
        public async Task<IActionResult> SaveConfigAsync(FormstackCredentialsViewModel credentials)
        {
            var formstackConfig = await context.FormstackConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();

            var token = EncryptionService.Encrypt(credentials.Token);
            
            if (formstackConfig != null)
            {
                formstackConfig.DisplayName = credentials.DisplayName;
                formstackConfig.Token = token;
                formstackConfig.UpdatedAt = DateTimeOffset.UtcNow;
                formstackConfig.UpdatedBy = User.Identity?.Name;
                await context.SaveChangesAsync();
                return Ok();
            }
            
            var config = new FormstackConfig()
            {
                SiteId = SiteId,
                DisplayName = credentials.DisplayName,
                Token = token,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = User.Identity?.Name,
            };
            
            await context.FormstackConfigs.AddAsync(config);
            await context.SaveChangesAsync();
            return Ok();
        }
        
        [HttpGet("List")]
        public async Task<IActionResult> GetFormListAsync()
        {
            var formstackConfig = await context.FormstackConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();
            if (formstackConfig == null)
            {
                return BadRequest(
                    "Please configure a Formstack Configuration in the Admin Portal to use this feature.");
            }
            var formstackResponse = await formstackApi.GetFormsListAsync(formstackConfig);
            return Ok(formstackResponse);
        }

        [HttpPost("Form")]
        public async Task<IActionResult> SendFormMessageAsync(FormViewModel form)
        {
            var conversation = await context.Conversations.Include(x => x.Team)
                .Where(x => x.Id == form.ConversationBaseId).FirstOrDefaultAsync();
            if (conversation == null)
            {
                return NotFound();
            }

            var linkMessage = new Message
            {
                SiteId = conversation.SiteId,
                Text = form.FormName,
                Conversation = conversation,
                Type = MessageType.Link,
                Color = Colors.Success500,
                Link = form.Url
            };
            await context.Messages.AddAsync(linkMessage);
            await context.SaveChangesAsync();
            await clientHub.ReceiveMessageAsync(conversation, linkMessage);
            await messengerHub.ReceiveMessageAsync(linkMessage);
            return Ok();
        }

        [HttpDelete("DeleteConfig")]
        public async Task<IActionResult> DeleteFormstackConfigAsync()
        {
            var formstackConfig = await context.FormstackConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();
            
            if (formstackConfig == null)
            {
                return BadRequest("A Formstack configuration could not be found for this site id");
            }
            
            context.FormstackConfigs.RemoveRange(formstackConfig);
            await context.SaveChangesAsync();
            return Ok();
        }

        public class FormViewModel
        {
            public string Id { get; set; }
            public string FormName { get; set; }
            public int TotalSubmissions { get; set; }
            public string Url { get; set; }
            public string Deleted { get; set; }
            public int ConversationBaseId { get; set; }
        }
        
        public class FormstackCredentialsViewModel
        {
            [JsonProperty("displayname")]
            public string DisplayName { get; set; }
            [JsonProperty("token")]
            public string Token { get; set; }
        }
    }

}