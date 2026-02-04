using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Services
{
    public interface IAssignmentService
    {
        Task<IActionResult> RemoveAssignmentAsync(ConversationBase conversation);

        Task<IActionResult> CreateAssignmentAsync(long conversationBaseId, int siteId, int? agentId,
            int? initiatingUser);
    }

    public class AssignmentService(
        MessagingContext context,
        ClientHubSender clientHub,
        MessengerHubSender messengerHub,
        ISmsService smsService,
        IMessageService messageService)
        : IAssignmentService
    {
        public async Task<IActionResult> CreateAssignmentAsync(long conversationBaseId, int siteId, int? agentId,
            int? initiatingUserId)
        {
            var conversationBase = await context.ConversationBases
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Id == conversationBaseId)
                .Include(x => x.AutomationJob)
                .ThenInclude(x => x.Bot)
                .Include(x => x.WorkflowJobs)
                .ThenInclude(x => x.Bot)
                .Include(x => x.AssignedUser)
                .Include(x => x.Contact)
                .Include(x => x.Team)
                .SingleOrDefaultAsync();


            var initiatingUser = await context.WorkspaceUsers
                .Where(x => x.SiteId == conversationBase.SiteId)
                .SingleOrDefaultAsync(x => x.Id == initiatingUserId);

            var workspaceUser = await context.WorkspaceUsers
                .Where(x => x.SiteId == conversationBase.SiteId)
                .SingleOrDefaultAsync(x => x.Id == agentId);

            if (workspaceUser == null)
            {
                throw new Exception("user not found");
            }

            conversationBase.AssignedUserId = workspaceUser.Id;
            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return new BadRequestObjectResult(
                    "Unable to assign the conversation. It may have already been assigned to another agent.");
            }

            await clientHub.ConversationAssignedAsync(conversationBase, initiatingUser);
            await messengerHub.ConversationAssignedAsync(conversationBase);

            if (conversationBase.Type == ConversationBaseType.Conversation)
            {
                var conversation = conversationBase as Conversation;
                var agentJoinMessage = new Message()
                {
                    Text = $"{conversationBase.AssignedUser.DisplayName} has joined the conversation",
                    Contact = conversationBase.Contact,
                    SiteId = conversationBase.SiteId,
                    Conversation = conversation,
                    Type = MessageType.System
                };
                conversationBase.LastMessageText = agentJoinMessage.Text;
                conversation.Messages.Add(agentJoinMessage);
                await context.SaveChangesAsync();

                if (!LanguageService.IsLanguageSame(conversationBase.AssignedUser.Language,
                        conversationBase.Contact.Language) &&
                    conversationBase.AssignedUser.ChatTranslationsEnabled)
                {
                    await messageService.UpdateTranslationsAsync(conversationBase.SiteId, conversationBase.Id,
                        conversationBase.AssignedUser.Language, conversationBase.Contact.Language);

                    var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversationBase.SiteId,
                        conversationBase.Id, agentJoinMessage.Id,
                        conversationBase.Contact.Language);

                    await clientHub.ReceiveMessageAsync(conversation, translatedMessage);
                }
                else
                {
                    await messengerHub.ReceiveMessageAsync(agentJoinMessage);
                    await clientHub.ReceiveMessageAsync(conversation, agentJoinMessage);
                }
            }

            // if assigning to yourself, don't send an sms notification
            if (initiatingUser != null)
            {
                if (initiatingUser.Id != conversationBase.AssignedUserId)
                {
                    await smsService.SendNotification(workspaceUser.Id, workspaceUser.Phone,
                        ("You have been assigned to a conversation with " + conversationBase.Contact.DisplayName));
                }
            }

            return new NoContentResult();
        }

        public async Task<IActionResult> RemoveAssignmentAsync(ConversationBase conversationBase)
        {
            if (conversationBase == null)
            {
                return new NotFoundResult();
            }

            var unassignedUserId = conversationBase.AssignedUserId;

            if (conversationBase.AssignedUser != null)
            {
                if (conversationBase.Type == ConversationBaseType.Conversation)
                {
                    var conversation = conversationBase as Conversation;
                    var agentLeftMessage = new Message()
                    {
                        Text = $"{conversationBase.AssignedUser.DisplayName} has left the conversation",
                        Contact = conversationBase.Contact,
                        SiteId = conversationBase.SiteId,
                        Conversation = conversation,
                        Type = MessageType.System
                    };
                    conversationBase.LastMessageText = agentLeftMessage.Text;
                    conversation.Messages.Add(agentLeftMessage);

                    if (!LanguageService.IsLanguageSame(conversationBase.AssignedUser.Language,
                            conversationBase.Contact.Language) && conversationBase.AssignedUser.ChatTranslationsEnabled)
                    {
                        await messageService.UpdateTranslationsAsync(conversationBase.SiteId, conversationBase.Id,
                            conversationBase.AssignedUser.Language, conversationBase.Contact.Language);
                        var translatedMessage = await messageService.GetCurrentTranslatedMessage(
                            conversationBase.SiteId,
                            conversationBase.Id, agentLeftMessage.Id,
                            conversationBase.AssignedUser.Language);
                        await messengerHub.ReceiveMessageAsync(agentLeftMessage);
                        await clientHub.ReceiveMessageAsync(conversation, translatedMessage);
                    }
                    else
                    {
                        await messengerHub.ReceiveMessageAsync(agentLeftMessage);
                        await clientHub.ReceiveMessageAsync(conversation, agentLeftMessage);
                    }
                }


                conversationBase.AssignedUserId = null;
                conversationBase.AssignedUser = null;

                await clientHub.ConversationUnassignedAsync(conversationBase, unassignedUserId.GetValueOrDefault());
                await messengerHub.ConversationUnassignedAsync(conversationBase);
            }

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return new BadRequestObjectResult(
                    "Unable to remove conversation assignment. It may have already been changed by another agent.");
            }

            return new NoContentResult();
        }
    }
}