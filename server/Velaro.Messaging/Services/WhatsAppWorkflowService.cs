using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Messaging.Services.Workflows;
using Velaro.Shared.Extensions;

namespace Velaro.Messaging.Services;

/// <summary>
/// This service communicates with the job api in automation 
/// </summary>
public class WhatsAppWorkflowService(
    MessagingContext context,
    MessengerHubSender messengerHub,
    ClientHubSender clientHub,
    IWhatsAppApi whatsAppApi,
    IWhatsAppMessageSender whatsAppMessageSender,
    TransferService transferService,
    ConversationService conversationService,
    AIService aiService,
    BotProfileService botProfileService)
{
    public async Task ProcessJobUpdateAsync(Conversation conversation, WorkflowRunOutput output)
    {
        if (!(output.QuickReplies != null && output.QuickReplies.Any()))
        {
            await ProcessMessages(conversation, output.BotMessages);
        }

        if (output.QuickReplies != null && output.QuickReplies.Any())
        {
            if (output.BotMessages != null && output.BotMessages.Count > 1)
            {
                var botMessages = output.BotMessages.ToList();
                botMessages.RemoveAt(botMessages.Count - 1);
                await ProcessMessages(conversation, botMessages);
            }
            await ProcessInteractives(conversation, output);
            List<WhatAppFormSection> sections = new List<WhatAppFormSection>();
            foreach (var (reply, i) in output.QuickReplies.Select((value, i) => (value, i)))
            {
                sections.Add(
                    new WhatAppFormSection
                    {
                        id = i.ToString(),
                        title = reply,
                        //description = reply
                    }
                );
            }

            var formBody = output.BotMessages.LastOrDefault();
            if (formBody == null)
            {
                formBody = "Please select one of the following options";
            }

            var formContent = new WhatsAppFormContent
            {
                //todo make this dynamic with some automation nodes
                //FormHeader = "Please select one of the following options",
                //FormBody = "Por favor seleccione una de las siguientes opciones",
                FormBody = formBody,
                ButtonLabel = "Opciones",
                Rows = sections
            };
            await whatsAppApi.SendFormMessage(conversation.SiteId, conversation.TeamId,
                conversation.Contact.Phone, formContent);

            await messengerHub.ReceiveQuickRepliesAsync(conversation.ContactId, output.QuickReplies);
        }
        
        //allow manipulating the state of the conversation if this is not a background job
        if (output.CloseConversation)
        {
            await conversationService.ResolveAsync(conversation, null, ResolvedReason.BotClosed,
                conversation.TopicOrDefault);
        }
        
        //transfer to ai
        if (output.AIConfigId.HasValue)
        {
            var config = await context.AIConfigurations.FirstOrDefaultAsync(x =>
                x.SiteId == conversation.SiteId && x.Id == output.AIConfigId.Value);

            if (config == null)
            {
                throw new Exception("AI Configuration not found");
            }

            conversation.AutomationJob = new AutomationJob
            {
                Id = Guid.NewGuid().ToString(),
                Bot = await botProfileService.GetRandomAsync(conversation.SiteId),
                AIConfiguration = config
            };
            await aiService.CreateAiChatAsync(conversation);
            await context.SaveChangesAsync();
        }
        
        //transfer to agent
        if (output.TeamId.HasValue)
        {
            await transferService.TransferConversationAsync(new TransferRequest
            {
                ConversationBaseId = conversation.Id,
                SiteId = conversation.SiteId,
                TeamId = output.TeamId.Value,
                UserId = output.AgentId,
                OnlyToAgents = true
            });
        }
        
    }

    protected async Task ProcessMessages(Conversation conversation, List<string> messages)
    {
        foreach (var message in messages.Select(botMessage => new SendMessageInput
                 {
                     ConversationBaseId = conversation.Id,
                     SiteId = conversation.SiteId,
                     Text = botMessage,
                     IsAutoResponse = false
                 }))
        {
            await whatsAppMessageSender.SendAsync(message, conversation);
        }
    }


    protected async Task ProcessMessageAsync(Conversation conversation, Message message)
    {
        conversation.LastMessageText = message.Text;
        conversation.LastMessageTimestamp = message.Timestamp;

        await context.Messages.AddRangeAsync(message);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw new Exception("Failed to save message in automation service", e);
        }

        await whatsAppMessageSender.SendBotMessageAsync(message);

        await clientHub.ReceiveMessageAsync(conversation, message);
    }

    protected async Task ProcessInteractives(Conversation conversation, WorkflowRunOutput output)
    {
        await output.QuickReplies.Select(text => new Message
        {
            SiteId = conversation.SiteId,
            Text = text,
            Conversation = conversation,
            Type = MessageType.Bot,
            Bot = conversation.WorkflowJob.Bot
        }).ToList().ForEachAsync(async (m) => await ProcessInteractiveAsync(conversation, m));
    }

    protected async Task ProcessInteractiveAsync(Conversation conversation, Message message)
    {
        conversation.LastMessageText = message.Text;
        conversation.LastMessageTimestamp = message.Timestamp;

        await context.Messages.AddRangeAsync(message);
        try
        {
            await context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw new Exception("Failed to save message in automation service", e);
        }

        await clientHub.ReceiveMessageAsync(conversation, message);
    }
}