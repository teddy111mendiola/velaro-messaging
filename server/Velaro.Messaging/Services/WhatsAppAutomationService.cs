using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.WhatsApp;
using Velaro.Shared;
using Velaro.Shared.Extensions;
using Velaro.Shared.Models.Automation;

namespace Velaro.Messaging.Services;

/// <summary>
/// This service communicates with the job api in automation 
/// </summary>
public class WhatsAppAutomationService : AutomationService
{
    private readonly MessagingContext _context;
    private readonly HttpClient _httpClient;
    private readonly MessengerHubSender _messengerHub;
    private readonly ClientHubSender _clientHub;
    private readonly BotProfileService _botProfileService;
    private readonly IWhatsAppApi _whatsAppApi;
    private readonly IWhatsAppMessageSender _whatsAppMessageSender;

    public WhatsAppAutomationService(MessagingContext context, HttpClient httpClient,
        MessengerHubSender messengerHub, ClientHubSender clientHub,
        BotProfileService botProfileService,
        Lazy<ConversationService> conversationService,
        IWhatsAppApi whatsAppApi,
        IWhatsAppMessageSender whatsAppMessageSender,
        TransferService transferService) : base(httpClient, clientHub,
        conversationService, transferService, context)
    {
        _context = context;
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(AppSettings.AutomationApiUrl);
        _messengerHub = messengerHub;
        _clientHub = clientHub;
        _botProfileService = botProfileService;
        _whatsAppApi = whatsAppApi;
        _whatsAppMessageSender = whatsAppMessageSender;
    }

    public override async Task ProcessJobUpdateAsync(Conversation conversation, JobUpdate update)
    {
        var job = conversation.AutomationJob ??= new AutomationJob();
        job.Id ??= update.JobId;
        job.BotId ??= (await _botProfileService.GetRandomAsync(conversation.SiteId)).Id;
        job.AutomationStatus = update.Status;
        job.QuickRepliesBlob = JsonConvert.SerializeObject(update.QuickReplies);
        job.RequestedDataBlob = JsonConvert.SerializeObject(update.RequestedData);

        update.Messages ??= new List<string>();
        await ProcessConversationAttributesAsync(conversation, update.Data);

        if (!(update.QuickReplies != null && update.QuickReplies.Count != 0))
        {
            await ProcessMessages(conversation, update);
        }

        if (update.QuickReplies != null && update.QuickReplies.Count != 0)
        {
            await ProcessInteractives(conversation, update);
            List<WhatAppFormSection> sections = new List<WhatAppFormSection>();
            foreach (var (reply, i) in update.QuickReplies.Select((value, i) => (value, i)))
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

            var formBody = update.Messages.LastOrDefault();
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
            await _whatsAppApi.SendFormMessage(conversation.SiteId, conversation.TeamId,
                conversation.Contact.Phone, formContent);

            await _messengerHub.ReceiveQuickRepliesAsync(conversation.ContactId, update.QuickReplies);
        }

        if (update.RequestedData != null && update.RequestedData.Any())
        {
            await _messengerHub.ReceiveRequestedDataAsync(conversation.ContactId, update.RequestedData);
        }

        if (update.Status == AutomationStatus.Done)
        {
            await HandleAutomationDoneAsync(update, conversation);
        }
    }

    protected override async Task ProcessMessages(Conversation conversation, JobUpdate update)
    {
        if (update.Messages == null)
        {
            return;
        }

        await update.Messages.Select(text => new Message
        {
            SiteId = conversation.SiteId,
            Text = text,
            Conversation = conversation,
            Type = MessageType.Bot,
            Bot = conversation.AutomationJob.Bot
        }).ToList().ForEachAsync(async (m) => await ProcessMessageAsync(conversation, m));
    }


    protected override async Task ProcessMessageAsync(Conversation conversation, Message message)
    {
        conversation.LastMessageText = message.Text;
        conversation.LastMessageTimestamp = message.Timestamp;
        conversation.Messages.Add(message);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw new Exception("Failed to save message in automation service", e);
        }

        await _whatsAppMessageSender.SendBotMessageAsync(message);

        await _clientHub.ReceiveMessageAsync(conversation, message);
    }

    protected async Task ProcessInteractives(Conversation conversation, JobUpdate update)
    {
        await update.Messages.Select(text => new Message
        {
            SiteId = conversation.SiteId,
            Text = text,
            Conversation = conversation,
            Type = MessageType.Bot,
            Bot = conversation.AutomationJob.Bot
        }).ToList().ForEachAsync(async (m) => await ProcessInteractiveAsync(conversation, m));
    }

    protected async Task ProcessInteractiveAsync(Conversation conversation, Message message)
    {
        conversation.LastMessageText = message.Text;
        conversation.LastMessageTimestamp = message.Timestamp;
        conversation.Messages.Add(message);
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw new Exception("Failed to save message in automation service", e);
        }

        await _clientHub.ReceiveMessageAsync(conversation, message);
    }
}