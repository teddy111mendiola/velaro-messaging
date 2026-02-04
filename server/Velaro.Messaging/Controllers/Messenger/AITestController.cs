using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Velaro.Messaging.Configuration;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Integrations.Web;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    [EnableCors(CorsPolicy.Messenger)]
    public class AITestController(
        MessagingContext context,
        ConfigContext configContext,
        IWebMessageReceiver messageReceiver,
        BlobStorageService blobStorageService,
        IVirusScanner virusScanner,
        BotProfileService botProfileService)
        : ControllerBase
    {
        private readonly ConfigContext _configContext = configContext;
        private readonly IWebMessageReceiver _messageReceiver = messageReceiver;
        private readonly BlobStorageService _blobStorageService = blobStorageService;
        private readonly IVirusScanner _virusScanner = virusScanner;

        //private readonly AITestHubSender _aiTestHub;

        //AITestHubSender aiTestHub)
        //_aiTestHub = aiTestHub;

        [HttpPost("AIMessages")]
        public async Task<IActionResult> PostAiAsync([FromForm] IFormCollection data, [FromForm] IFormFile[] attachments)
        {
                AiTestMessageInput input;
            
                using var stream = new StreamReader(Request.Body);
                var json = await stream.ReadToEndAsync();
                input = JsonConvert.DeserializeObject<AiTestMessageInput>(json);


            // var conversation = _context.Conversations.Include(x => x.AutomationJob.Bot)
            //     .SingleOrDefault(x => x.Id == input.ConversationBaseId);
            //
            // if (conversation == null)
            // {
            //     throw new Exception("conversation is missing");
            // }
            //
            // input.SiteId = SiteId;
            // input.ContactId = ContactId.GetValueOrDefault();
            
            var aiConfig = context.AIConfigurations.FirstOrDefault(x =>
                x.Id == int.Parse(input.AiConfigId));
            
            if (aiConfig == null)
            {
                return BadRequest("AI Configuration not found");
            }
            
            var contact = context.Contacts.FirstOrDefault(x => x.Id == input.ContactId);
            
            if(contact == null)
                contact = new Contact
                {
                    FirstName = "AI",
                    LastName = "Test",
                };


            
            var conversation = new Conversation
            {
                Id = input.ConversationBaseId,
                Source = ConversationSource.Web,
                Contact = contact
            };
            
            var aiMessage = new Message
            {
                Conversation = conversation,
                Contact = conversation.Contact,
                Text = input.Text,
                Type = MessageType.Bot,
            };
            
            //await _aiTestHub.ReceiveMessageAsync(aiMessage);
            
            //using automation job for the bot profile for now
            conversation.AutomationJob = new AutomationJob
            {
                Id = Guid.NewGuid().ToString(),
                Bot = await botProfileService.GetRandomAsync(conversation.SiteId),
                AIConfiguration = aiConfig
            };

            // Note: Not sure what this is, but disabling just in case there is any situation where we get loops to avoid token burn
            // if (input.InitialMessage)
            // {
            //     await openAiService.CreateAIChatAsync(conversation, testChat: true);
            // }
            // else
            // {
            //     await openAiService.ChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
            // }


            

            //await _messageReceiver.HandleMessageAsync(input);
            return Ok(conversation.Id);
        }

        private bool IsJsonRequest()
        {
            return Request.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase);
        }
        
        public class AiTestMessageInput
        {
            //public int SiteId { get; set; }
            public long ConversationBaseId { get; set; }
            public string AiConfigId { get; set; }
            public int ContactId { get; set; }
            public bool InitialMessage { get; set; }
            public string Text { get; set; }
        }
    }
}