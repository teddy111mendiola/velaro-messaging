using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Shared;
using Velaro.Shared.Extensions;
using Velaro.Shared.Models.Automation;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services;

public interface IAutomationService
{
    Task StartAutomationAsync(Conversation conversation, string automationName);
    Task ContinueAutomationAsync(Conversation conversation, string utterance);
    Task StopAutomationAsync(Conversation conversation);
    Task ProcessJobUpdateAsync(Conversation conversation, JobUpdate update);
    Task<List<AutomationItem>> FetchAutomationsAsync(int siteId);
}

/// <summary>
/// This service communicates with the job api in automation 
/// </summary>
public abstract class AutomationService : IAutomationService
{
    private readonly HttpClient _httpClient;
    private readonly ClientHubSender _clientHub;
    private readonly Lazy<ConversationService> _conversationService;
    private readonly TransferService _transferService;
    private readonly MessagingContext _context;
    private readonly ILoggingService _logger = new LoggingService<AutomationService>();

    protected AutomationService(HttpClient httpClient, ClientHubSender clientHub,
        Lazy<ConversationService> conversationService, TransferService transferService, MessagingContext context)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(AppSettings.AutomationApiUrl);
        _clientHub = clientHub;
        _conversationService = conversationService;
        _transferService = transferService;
        _context = context;
        
    }

    public async Task StartAutomationAsync(Conversation conversation, string automationName)
    {
        _logger.Debug("StartAutomationAsync", new Dictionary<object, object>
        {
            { "conversationId", conversation.Id },
            { "automationName", automationName }
        });
        var blockPersonalEmails = _context.SiteSettings.Where(x => x.SiteId == conversation.SiteId)
            .Select(x => x.BlockPersonalEmails).FirstOrDefault();
        
        var response = await ExecuteRequestAsync("job/start", new StartJobPayload
        {
            AutomationName = automationName,
            WebhookUrl = $"{AppSettings.MessagingApiUrl}/AutomationWebhook",
            Data = CreateDataPayload(conversation),
            BlockPersonalEmails = blockPersonalEmails
        });
        await ProcessJobUpdateAsync(conversation, response);
    }

    public async Task ContinueAutomationAsync(Conversation conversation, string utterance)
    {
        if (conversation.AutomationJob == null)
        {
            throw new Exception("automation job is null on conversation");
        }

        var payload = new ContinueJobPayload
        {
            JobId = conversation.AutomationJob.Id,
            Data = CreateDataPayload(conversation)
        };

        var requestedData = conversation.AutomationJob.RequestedData?.FirstOrDefault();
        //if we currently have requested data, consider this utterance as that data for now
        if (requestedData != null)
        {
            payload.Data[requestedData.Name] = utterance;
        }
        else
        {
            payload.Utterance = utterance;
        }

        var response = await ExecuteRequestAsync("job/continue", payload);

        await ProcessJobUpdateAsync(conversation, response);
    }

    protected async Task HandleAutomationDoneAsync(JobUpdate update, Conversation conversation)
    {
        await _clientHub.AutomationDoneAsync(conversation);

        switch (update.StopAction)
        {
            case "end-automation":
                await _conversationService.Value.ResolveAsync(conversation, null, ResolvedReason.BotClosed,
                    conversation.TopicOrDefault);
                break;
            case "route-to-agent":
                await _transferService.TransferConversationAsync(new TransferRequest
                {
                    ConversationBaseId = conversation.Id,
                    SiteId = conversation.SiteId,
                    UserId = int.Parse(update.StopValue!),
                    OnlyToAgents = true
                });
                break;
            case "route-to-team":
                await _transferService.TransferConversationAsync(new TransferRequest
                {
                    ConversationBaseId = conversation.Id,
                    SiteId = conversation.SiteId,
                    TeamId = int.Parse(update.StopValue!),
                    OnlyToAgents = true
                });
                break;
            default:
                throw new Exception($"Unknown stop action in {nameof(IvrAutomationService)}: {update.StopAction}");
        }
    }

    public async Task StopAutomationAsync(Conversation conversation)
    {
        if (conversation.AutomationJob == null)
        {
            throw new Exception("automation job is null on conversation");
        }

        var response = await ExecuteRequestAsync("job/stop", new StopJobPayload
        {
            JobId = conversation.AutomationJob.Id
        });

        await ProcessJobUpdateAsync(conversation, response);
    }

    public abstract Task ProcessJobUpdateAsync(Conversation conversation, JobUpdate update);

    protected abstract Task ProcessMessages(Conversation conversation, JobUpdate update);

    protected abstract Task ProcessMessageAsync(Conversation conversation, Message message);

    public async Task<List<AutomationItem>> FetchAutomationsAsync(int siteId)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Basic", AppSettings.VelaroAuthKey);
        try
        {
            var response = await _httpClient.GetAsync($"Automation?siteId={siteId}");
            if (!response.IsSuccessStatusCode)
            {
                return new List<AutomationItem>();
            }

            var automations = await response.Content.ReadFromJsonAsync<List<AutomationItem>>();
            return automations;
        }
        catch (Exception e)
        {
            return new List<AutomationItem>();
        }
    }


    protected async Task<JobUpdate> ExecuteRequestAsync(string url, object payload)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(url, payload);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("automation request failed", new Exception(response.ReasonPhrase));
            }

            var jobOutput = await response.Content.ReadFromJsonAsync<JobUpdate>();
            if (jobOutput == null)
            {
                throw new Exception("response from automation is invalid");
            }

            return jobOutput;
        }
        catch (Exception e)
        {
            throw new Exception("automation request failed", e);
            //var emptyOutput = new JobUpdate();
            //return emptyOutput;
        }
    }

    protected async Task ProcessConversationAttributesAsync(Conversation conversation, List<DataFieldValue> dataFields)
    {
        if (dataFields == null || !dataFields.Any())
        {
            return;
        }

        conversation.Attributes ??= new List<ConversationAttribute>();
        foreach (var dataField in dataFields)
        {
            if (dataField.Name == "name")
            {
                conversation.Contact.SetName(dataField.Value);
            }

            if (dataField.Name == "email")
            {
                conversation.Contact.Email = dataField.Value;
            }

            var existing = conversation.Attributes.FirstOrDefault(x => x.Name == dataField.Name);
            if (existing != null)
            {
                existing.Value = dataField.Value;
                continue;
            }

            conversation.Attributes.Add(new ConversationAttribute
            {
                ConversationBase = conversation,
                Name = dataField.Name,
                Value = dataField.Value
            });
        }

        await _clientHub.ContactUpdatedAsync(conversation.Contact);
    }

    protected Dictionary<string, string> CreateDataPayload(Conversation conversation)
    {
        var dictionary = conversation.Attributes.ToDictionary(x => x.Name, x => x.Value);
        return dictionary;
    }

    private async Task HandleWhatsAppUpdate(Conversation conversation, JobUpdate update)
    {
        await update.Messages.Select(text => new Message
        {
            SiteId = conversation.SiteId,
            Text = text,
            Conversation = conversation,
            Type = MessageType.Bot,
            Bot = conversation.AutomationJob.Bot
        }).ToList().ForEachAsync(async (m) => await ProcessMessageAsync(conversation, m));
    }
}

public class AutomationItem
{
    public int Id { get; set; }
    public string Name { get; set; }
}