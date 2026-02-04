using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers.Messenger
{
    [Route("[controller]")]
    public class MessengerTranscriptController(ITranscriptService transcriptService, MessagingContext context)
        : MessengerControllerBase
    {
        [HttpPost("EmailTranscript")]
        public async Task<IActionResult> EmailTranscript([FromBody] EmailTranscriptRequestModel requestModel)
        {
            var conversation =
                context.Conversations.FirstOrDefault(c => c.Id == requestModel.ConversationId && c.SiteId == SiteId);

            var messages = await context.Messages
                .Where(m => m.SiteId == SiteId && m.ConversationBaseId == requestModel.ConversationId)
                .Include(m => m.Contact)
                .Include(m => m.User)
                .OrderBy(m=> m.Timestamp)
                .ToListAsync();

                var emailMessages = messages.Select(m => new EmailTranscriptMessage
                {
                    Author = m.Type switch
                    {
                        "contact" => m.Contact?.DisplayName ?? "Unknown Contact",
                        "user" => m.User?.DisplayName ?? "Unknown User",
                        "system" => "System",
                        "bot" => "Bot",
                        _ => "Unknown"
                    },
                    Timestamp = m.Timestamp,
                    Text = m.Text
                }).ToList();
                
                var emailTranscriptModels = new List<EmailTranscriptModel>();
                emailTranscriptModels.Add(new EmailTranscriptModel
                {
                    Conversation = conversation,
                    Messages = emailMessages
                });

            await transcriptService.EmailTranscriptAsync(emailTranscriptModels, requestModel.Timezone, requestModel.Email);

            return Ok(new {message = "Transcript emailed successfully."});
        }
    }

    public class EmailTranscriptRequestModel
    {
        public long ConversationId { get; set; }
        public string Email { get; set; }
        public string Timezone { get; set; } = "GMT Standard Time";
    }
}