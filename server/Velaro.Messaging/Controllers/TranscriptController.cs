using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class TranscriptController(ITranscriptService transcriptService, MessagingContext context) : ClientControllerBase
    {
        
        [HttpPost("EmailTranscript")]
public async Task<IActionResult> EmailTranscript([FromBody] EmailTranscriptRequestModel requestModel)
{
    List<Conversation> conversations;
    List<long> conversationIds;
    if (requestModel.SendAllConversations)
    {
        conversations = await context.Conversations
            .Include(c => c.Contact)
            .Where(c => c.SiteId == SiteId && c.Contact.Id == requestModel.ContactId).OrderBy(c => c.StartTimestamp)
            .ToListAsync();
        conversationIds = conversations.Select(c => c.Id).ToList();
    }
    else
    {
        conversationIds = requestModel.SelectedConversationIds;
        // Fetch all conversations in one query
        conversations = await context.Conversations
            .Include(c => c.Contact)
            .Where(c => c.SiteId == SiteId && conversationIds.Contains(c.Id))
            .ToListAsync();

        var foundConversationIds = conversations.Select(c => c.Id).ToHashSet();
        var missingIds = conversationIds.Where(id => !foundConversationIds.Contains(id)).ToList();

        if (missingIds.Any())
        {
            return NotFound(new { message = $"The following conversation IDs were not found: {string.Join(", ", missingIds)}" });
        }
    }
    
    // Fetch all messages for those conversations
    var messages = await context.Messages
        .Where(m => m.SiteId == SiteId && conversationIds.Contains(m.ConversationBaseId))
        .Include(m => m.Contact)
        .Include(m => m.User)
        .OrderBy(m => m.Timestamp)
        .ToListAsync();

    // Group messages by conversation
    var messageGroups = messages.GroupBy(m => m.ConversationBaseId)
                                .ToDictionary(g => g.Key, g => g.ToList());

    var emailTranscriptModels = conversations.Select(conversation =>
    {
        var convoMessages = messageGroups.TryGetValue(conversation.Id, out var msgs) ? msgs : new List<Message>();

        var emailMessages = convoMessages.Select(m => new EmailTranscriptMessage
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
        

        return new EmailTranscriptModel
        {
            Conversation = conversation,
            Messages = emailMessages,
            
        };
    }).ToList();
    
    var user = context.WorkspaceUsers.First(x => x.Id == UserId);
    
    await transcriptService.EmailTranscriptAsync(emailTranscriptModels, user.Timezone, user.Email);

    return Ok(new { message = "Transcript emailed successfully." });
}

    }
    
    public class EmailTranscriptRequestModel
    {
        public List<long> SelectedConversationIds { get; set; }
        public bool SendAllConversations { get; set; }
        public long ContactId { get; set; }
    }  
}