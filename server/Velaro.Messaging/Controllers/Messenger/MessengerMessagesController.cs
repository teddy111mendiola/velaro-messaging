using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Integrations.Web;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    public class MessengerMessagesController(
        MessagingContext context,
        IWebMessageReceiver messageReceiver,
        BlobStorageService blobStorageService,
        IVirusScanner virusScanner,
        BotProfileService botProfileService,
        AIService aiService)
        : MessengerControllerBase
    {

        //private readonly AITestHubSender _aiTestHub;

        //AITestHubSender aiTestHub)
        //_aiTestHub = aiTestHub;

        [HttpPost("Messenger/Messages")]
        public async Task<IActionResult> PostAsync([FromForm] IFormCollection data, [FromForm] IFormFile[] attachments)
        {
            if (ContactId == null)
            {
                throw new Exception("ContactId is null");
            }

            WebMessageInput input;

            if (IsJsonRequest())
            {
                using var stream = new StreamReader(Request.Body);
                var json = await stream.ReadToEndAsync();
                input = JsonConvert.DeserializeObject<WebMessageInput>(json);
            }
            else
            {
                var json = Request.Form["payload"];
                input = JsonConvert.DeserializeObject<WebMessageInput>(json);

                const int maxMegaBytes = 15;
                const int maxBytes = maxMegaBytes * 1048576;

                if (Request.Form.Files.Any(x => x.Length > maxBytes))
                {
                    return BadRequest($"Files cannot be larger than {maxMegaBytes}MB");
                }

                foreach (var file in Request.Form.Files)
                {
                    await using var stream = new MemoryStream();
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var virusScanResult = await virusScanner.ScanAsync(stream);

                    Uri uri = null;
                    string blobName = null;

                    if (virusScanResult is AntiVirusResult.Clean or AntiVirusResult.Unknown)
                    {
                        blobName = $"{SiteId}/{input.ConversationBaseId}/{Guid.NewGuid():N}/{file.FileName}";
                        uri = await blobStorageService.UploadAttachmentAsync(blobName, stream);
                    }

                    input.Attachments.Add(new WebMessageAttachment
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        BlobName = blobName,
                        Type = MessageAttachmentTypes.MapFromContentType(file.ContentType),
                        Url = uri?.ToString(),
                        VirusScanResult = virusScanResult.ToString()
                    });
                }
            }

            var conversation = context.Conversations.Include(x => x.AutomationJob.Bot)
                .SingleOrDefault(x => x.Id == input.ConversationBaseId);

            if (conversation == null)
            {
                throw new Exception("conversation is missing");
            }

            input.SiteId = SiteId;
            input.ContactId = ContactId.GetValueOrDefault();

            await messageReceiver.HandleMessageAsync(input);
            return Ok();
        }
        [HttpPost("Messenger/AIMessages")]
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
            await context.SaveChangesAsync();
            
            await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
            

            //await _messageReceiver.HandleMessageAsync(input);
            return Ok(conversation.Id);
        }

        [HttpPost("Messenger/Sentiment")]
        public async Task<IActionResult> PostMessageSentimentAsync(WebSentimentInput input)
        {
            var message = await context.Messages.Where(x => x.Id == input.MessageId).FirstOrDefaultAsync();
            message.ContactSentiment = input.SentimentType;
            await context.SaveChangesAsync();
            return Ok();
        }

        private bool IsJsonRequest()
        {
            return Request.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase);
        }
        
        public class AiTestMessageInput
        {
            //public int SiteId { get; set; }
            public string AiConfigId { get; set; }
            public int ContactId { get; set; }
            public string Text { get; set; }
        }

        public class WebSentimentInput
        {
            public long MessageId { get; set; }
            public string SentimentType { get; set; }
        }
    }
}