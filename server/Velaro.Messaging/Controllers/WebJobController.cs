using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Accela;
using Velaro.Messaging.Integrations.AccelaCivic;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.CRM.Accela;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Controllers
{

    public class WebJobController(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        ConversationService conversationService,
        TransferService transferService,
        IAccelaCivicApi accelaApi,
        IHubContext<ClientHub> hub,
        IAccelaCivicSendEmailNotification emailService)
        : ControllerBase
    {
        private readonly IHubContext<ClientHub> _hub = hub;

        [HttpPost("WebJob/UnassignAlert/{id}")]
        public async Task<IActionResult> UnassignAlertAsync(int id)
        {
            var convo = await context.Conversations.Include(x => x.Team)
                .Include(x => x.Contact)
                .Where(x => x.Id == id).FirstOrDefaultAsync();

            if (convo == null)
            {
                return NotFound();
            }
            await clientHub.UnassignWarningAsync(convo);

            return Ok();
        }

        [HttpPost("WebJob/Unassign/{id}")]
        public async Task<IActionResult> UnassignAsync(int id)
        {
            var conversation = await context.Conversations.Include(x => x.Team)
                .Where(x => x.Id == id).FirstOrDefaultAsync();
            if (conversation == null)
            {
                return NotFound();
            }

            var assignedUser = await context.WorkspaceUsers.Where(x => x.Id == conversation.AssignedUserId).FirstOrDefaultAsync();
            if (assignedUser == null)
            {
                return NotFound();
            }
            var unassignedUserId = conversation.AssignedUserId;

            var systemMessage = new Message
            {
                SiteId = conversation.SiteId,
                Text = "Conversation has been unassigned from " + assignedUser?.DisplayName +" due to inactivity",
                Conversation = conversation,
                Type = MessageType.System,
                Color = Colors.Crimson500
            };
            conversation.UnassignWarningTimestamp = null;
            conversation.AssignedUserId = null;

            await context.Messages.AddAsync(systemMessage);
            await context.SaveChangesAsync();
            await clientHub.ReceiveMessageAsync(conversation, systemMessage);
            await clientHub.ConversationUnassignedAsync(conversation, unassignedUserId);

            return Ok();
        }

        [HttpPost("WebJob/ResolveConversation/{id}")]
        public async Task<IActionResult> ResolveConversationsAsync(int id)
        {
            try
            {
                var conversation = await context.Conversations
                    .Include(x => x.Team)
                    .Include(x => x.Contact)
                    .Include(x => x.Messages)
                    .Include(x => x.AutomationJob)
                    .Where(x => x.Id == id)
                    .FirstOrDefaultAsync();

                if (conversation == null)
                {
                    return NotFound("Conversation not found");
                }

                // Check if already resolved
                if (conversation.Status != ConversationStatus.Open)
                {
                    return Ok(new { message = "Conversation already resolved", alreadyResolved = true });
                }

                // IDEMPOTENCY: Check if auto-resolve message already exists
                var existingAutoResolveMessage = conversation.Messages
                    .Any(m => m.Type == MessageType.System &&
                             m.Text == "Conversation has been automatically resolved due to inactivity");

                if (existingAutoResolveMessage)
                {
                    return Ok(new { message = "Auto-resolve message already exists", alreadyResolved = true });
                }

                // ATOMIC: Update status FIRST (uses concurrency token)
                conversation.Status = ConversationStatus.Resolved;
                conversation.ResolvedBy = "System";
                conversation.EndTimestamp = DateTimeOffset.UtcNow;
                conversation.ResolvedReason = ResolvedReason.AutoClosed;
                conversation.ContactStatus = ContactStatus.Exited;

                // Save status change (will throw DbUpdateConcurrencyException if concurrent modification)
                await context.SaveChangesAsync();

                // NOW create system message (status is already Resolved, can't race)
                var systemMessage = new Message
                {
                    SiteId = conversation.SiteId,
                    Text = "Conversation has been automatically resolved due to inactivity",
                    Conversation = conversation,
                    Type = MessageType.System,
                    Color = Colors.Crimson500
                };

                await context.Messages.AddAsync(systemMessage);
                await context.SaveChangesAsync();

                // Notify clients (both agent workspace and visitor chat)
                await clientHub.ReceiveMessageAsync(conversation, systemMessage);
                await messengerHub.ReceiveMessageAsync(systemMessage);

                // Complete workflow (archiving, etc.) - now idempotent
                await conversationService.ResolveAsync(conversation, null, ResolvedReason.AutoClosed, conversation.TopicOrDefault);

                return Ok(new { message = "Conversation resolved successfully" });
            }
            catch (DbUpdateConcurrencyException)
            {
                // Another thread already resolved this conversation
                return Ok(new { message = "Conversation already being resolved", concurrencyConflict = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return StatusCode(500, $"Error resolving conversation: {ex.Message}");
            }
        }

        [HttpPost("WebJob/BotReassign/{id}")]
        public async Task<IActionResult> BotReassignAsync(int id)
        {
            var conversation = await context.Conversations.Include(x => x.Team)
                .Where(x => x.Id == id).FirstOrDefaultAsync();
            if (conversation == null)
            {
                return NotFound();
            }

            var transferRequest = new TransferRequest
            {
                ConversationBaseId = conversation.Id,
                SiteId = conversation.SiteId,
                TeamId = conversation.TeamId,
                OnlyToAgents = true
            };

            var systemMessage = new Message
            {
                SiteId = conversation.SiteId,
                Text = "Conversation has been transferred to an agent due to inactivity.",
                Conversation = conversation,
                Type = MessageType.System,
                Color = Colors.Crimson500
            };

            await context.Messages.AddAsync(systemMessage);
            await context.SaveChangesAsync();
            await clientHub.ReceiveMessageAsync(conversation, systemMessage);

            await transferService.TransferConversationAsync(transferRequest);


            return Ok();
        }

        [HttpPost("WebJob/AutoRefreshTokenAccela/{id}")]
        public async Task<IActionResult> AutoRefreshTokenAccelaAsync(int id)
        {
            var config = await context.AccelaCivicConfigs
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null) {
                return NotFound();
            }

            try
            {
                AccelaCivicTokenResponse newToken = null;
                try
                {
                    newToken = await accelaApi.RefreshAccessTokenAsync(config);
                }
                catch (Exception ex)
                {
                    await emailService.SendEmailAsync(
                        config.EmailAddress,
                        config.AgencyName
                    );

                    throw new Exception("Failed to refresh access token.", ex);
                }
                if (newToken == null || string.IsNullOrWhiteSpace(newToken.AccessToken))
                {
                    return BadRequest("Failed to refresh access token.");
                }

                config.AccessToken = newToken.AccessToken;
                config.RefreshToken = newToken.RefreshToken;
                config.UpdatedAt = DateTime.UtcNow;
                config.TokenExpireAt = DateTime.UtcNow.AddSeconds(newToken.ExpiresIn > 0 ? newToken.ExpiresIn : 900);
                config.RefreshTokenExpireAt = DateTime.UtcNow.AddHours(8);

                await context.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error occurred: {ex.Message}");
            }
        }
    }
}