using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Models.Automation;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Hubs;

public class MessengerHubSender(IHubContext<MessengerHub> messengerHub, ReadOnlyMessagingContext context, IMessageScrubberService scrubberService)
{
    private readonly IMessageScrubberService _scrubberService = scrubberService;
    public async Task ReceiveMessageAsync(Message message, string tempId = null)
    {
        var contactId = message.Conversation.ContactId;

        message.Text = _scrubberService.ScrubMessage(message.Text);

        await messengerHub.Clients.ContactGroup(contactId)
            .SendAsync("receive-message", new
            {
                message = new MessageViewModel(message),
                tempId
            });
    }

    public async Task IsTypingAsync(Conversation conversation)
    {
        await messengerHub.Clients.ContactGroup(conversation.ContactId)
            .SendAsync("is-typing", conversation.Id);
    }

    public async Task ConversationAssignedAsync(ConversationBase conversationBase)
    {
        await messengerHub.Clients.ContactGroup(conversationBase.ContactId).SendAsync("conversation-assigned", new
        {
            conversation = conversationBase.ToContactViewModel(),
        });
    }

    public async Task ConversationUnassignedAsync(ConversationBase conversationBase)
    {
        await messengerHub.Clients.ContactGroup(conversationBase.ContactId).SendAsync("conversation-unassigned", new
        {
            conversation = new { conversationBaseId = conversationBase.Id },
        });
    }

    public async Task ConversationMissedAsync(ConversationBase conversationBase)
    {
        await messengerHub.Clients.ContactGroup(conversationBase.ContactId).SendAsync("conversation-missed", new
        {
            conversation = new { conversationBaseId = conversationBase.Id },
        });
    }

    public async Task ConversationResolvedAsync(ConversationBase conversationBase)
    {
        await messengerHub.Clients.ContactGroup(conversationBase.ContactId).SendAsync("conversation-resolved", new
        {
            id = conversationBase.Id,
            resolvedReason = conversationBase.ResolvedReason
        });
    }

    public async Task ConversationReopenedAsync(Conversation conversation)
    {
        await messengerHub.Clients.ContactGroup(conversation.ContactId).SendAsync("conversation-reopened", new
        {
            conversation.Id
        });
    }

    public async Task ReceiveQuickRepliesAsync(long contactId, List<string> quickReplies)
    {
        await messengerHub.Clients.ContactGroup(contactId)
            .SendAsync("receive-quick-replies", new
            {
                quickReplies
            });
    }

    public async Task AutomationDoneAsync(long contactId)
    {
        await messengerHub.Clients.ContactGroup(contactId)
            .SendAsync("automation-done");
    }

    public async Task ReceiveRequestedDataAsync(long contactId, List<DataField> requestedData)
    {
        await messengerHub.Clients.ContactGroup(contactId)
            .SendAsync("receive-requested-data", new
            {
                requestedData
            });
    }

    public async Task CallStateUpdatedAsync(Call call)
    {
        var model = new
        {
            callId = call.Id,
            callState = call.CallState
        };

        await messengerHub.Clients.ContactGroup(call.ContactId).SendAsync("call-state-updated", model);
    }

    public async Task CobrowseRequestAsync(long conversationId, string sessionId, string rootUrl)
    {
        // Get the conversation to find the contact ID
        var conversation = await context.ConversationBases
            .Where(x => x.Id == conversationId)
            .FirstOrDefaultAsync();
        
        if (conversation == null) return;

        var model = new
        {
            conversationId,
            sessionId,
            rootUrl
        };

        // Send cobrowse request to the specific contact
        await messengerHub.Clients.ContactGroup(conversation.ContactId).SendAsync("cobrowse-request", model);
    }

    public async Task StopCobrowseAsync(long conversationId)
    {
        // Get the conversation to find the contact ID
        var conversation = await context.ConversationBases
            .Where(x => x.Id == conversationId)
            .FirstOrDefaultAsync();

        if (conversation == null) return;

        var model = new
        {
            conversationId
        };

        // Send stop cobrowse to the specific contact
        await messengerHub.Clients.ContactGroup(conversation.ContactId).SendAsync("stop-cobrowse", model);
    }

    public async Task LanguageChangedAsync(long contactId, string language)
    {
        await messengerHub.Clients.ContactGroup(contactId).SendAsync("language-changed", new
        {
            language
        });
    }
}