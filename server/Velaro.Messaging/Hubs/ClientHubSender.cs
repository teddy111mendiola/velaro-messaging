using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.Calls;
using Velaro.Messaging.ViewModels;

namespace Velaro.Messaging.Hubs;

public class ClientHubSender(IHubContext<ClientHub> clientHub, ReadOnlyMessagingContext context, IMessageScrubberService scrubberService)
{
    private readonly IMessageScrubberService _scrubberService = scrubberService;

    public async Task ReceiveMessageAsync(Conversation conversation, Message message)
    {
        message.Text = _scrubberService.ScrubMessage(message.Text);

        var model = new ClientHubReceiveMessageModel(conversation, message);
        await clientHub.Clients.AdminGroup(conversation.SiteId)
            .SendAsync("receive-message", model);

        await clientHub.Clients.TeamGroup(conversation.TeamId)
            .SendAsync("receive-message", model);
    }

    public async Task IsTypingAsync(Conversation conversation)
    {
        await clientHub.Clients.AdminGroup(conversation.SiteId)
            .SendAsync("is-typing", conversation.Id);

        await clientHub.Clients.TeamGroup(conversation.TeamId)
            .SendAsync("is-typing", conversation.Id);
    }

    public async Task ContactLeftChatAsync(Conversation conversation)
    {
        await clientHub.Clients.AdminGroup(conversation.SiteId)
            .SendAsync("contact-exit", conversation.Id);

        await clientHub.Clients.TeamGroup(conversation.TeamId)
            .SendAsync("contact-exit", conversation.Id);
    }

    public async Task ConversationAssignedAsync(ConversationBase conversationBase,
        WorkspaceUser initiatingUser)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);
        var initiatingUserViewModel = GetInitiatingUser(conversationBase, initiatingUser);
        var userViewModel = new
        {
            id = conversationBase.AssignedUser.Id,
            email = conversationBase.AssignedUser.Email,
            name = conversationBase.AssignedUser.DisplayName,
            picture = conversationBase.AssignedUser.Picture
        };
        var model = new
        {
            conversation = conversationViewModel,
            user = userViewModel,
            assigningUser = initiatingUserViewModel
        };
        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-assigned", model);
        await clientHub.Clients.TeamGroup(conversationBase.Team.Id).SendAsync("conversation-assigned", model);
    }

    public async Task ConversationUnassignedAsync(ConversationBase conversationBase, int? unassignedUserId)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);

        var model = new
        {
            unassignedUserId,
            conversation = conversationViewModel
        };

        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-unassigned", model);
        await clientHub.Clients.TeamGroup(conversationBase.Team.Id).SendAsync("conversation-unassigned", model);
    }

    public async Task UnassignWarningAsync(ConversationBase conversationBase)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);

        var assignedUserId = conversationBase.AssignedUserId.GetValueOrDefault();
        if (assignedUserId == 0)
        {
            throw new Exception("Conversation is not assigned to a user in order to send unassign warning.");
        }

        await clientHub.Clients.UserGroup(assignedUserId).SendAsync("unassign-warning", new
        {
            conversation = conversationViewModel
        });
    }

    public async Task ContactUpdatedAsync(Contact contact)
    {
        await clientHub.Clients.TenantGroup(contact.SiteId).SendAsync("contact-update", new ContactViewModel(contact));
    }

    public async Task ConversationCreatedAsync(long conversationBaseId, int siteId)
    {
        var conversationBaseViewModel = await GetConversationBaseAsync(siteId, conversationBaseId);

        var model = new
        {
            conversationBase = conversationBaseViewModel
        };

        await clientHub.Clients.AdminGroup(siteId).SendAsync("conversation-created", model);
        await clientHub.Clients.TeamGroup(conversationBaseViewModel.TeamId).SendAsync("conversation-created", model);
    }

    public async Task ConversationResolvedAsync(ConversationBase conversationBase)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);

        var model = new
        {
            conversation = conversationViewModel,
            resolvedReason = conversationBase.ResolvedReason
        };
        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-resolved", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("conversation-resolved", model);
    }

    public async Task ConversationReopenedAsync(ConversationBase conversationBase)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);

        var model = new
        {
            conversation = conversationViewModel
        };

        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-reopened", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("conversation-reopened", model);
    }

    public async Task AutomationDoneAsync(ConversationBase conversationBase)
    {
        var conversationViewModel = new InboxViewModel(conversationBase);

        var model = new
        {
            conversation = conversationViewModel
        };
        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("automation-done", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("automation-done", model);
    }

    public async Task SkillAssignmentAsync(ConversationBase conversationBase, int? skillId,
        WorkspaceUser initiatingUser)
    {
        if (conversationBase.Type != ConversationBaseType.Conversation)
        {
            return;
        }

        var conversationViewModel = new InboxViewModel(conversationBase);
        var initiatingUserViewModel = GetInitiatingUser(conversationBase, initiatingUser);
        var model = new
        {
            conversation = conversationViewModel,
            skillId,
            assigningUser = initiatingUserViewModel
        };
        await clientHub.Clients.TenantGroup(conversationBase.SiteId).SendAsync("skill-assigned", model);
    }

    public async Task TeamAssignmentAsync(ConversationBase conversationBase, int? teamId, WorkspaceUser initiatingUser)
    {
        if (conversationBase.Type != ConversationBaseType.Conversation)
        {
            return;
        }

        var conversationViewModel = new InboxViewModel(conversationBase);
        var initiatingUserViewModel = GetInitiatingUser(conversationBase, initiatingUser);
        var model = new
        {
            conversation = conversationViewModel,
            teamId,
            assigningUser = initiatingUserViewModel
        };
        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("team-assigned", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("team-assigned", model);
        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("automation-done", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("automation-done", model);
    }

    public async Task ConversationTagsUpdatedAsync(ConversationBase conversationBase, ConversationTag[] allTags,
        ConversationTag[] selectedTags)
    {
        var model = new
        {
            conversationBaseId = conversationBase.Id,
            allTags,
            selectedTags
        };

        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-tags-updated", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("conversation-tags-updated", model);
    }

    public async Task ContactTagsUpdatedAsync(int siteId, long contactId, ContactTag[] allTags,
        ContactTag[] selectedTags)
    {
        var model = new
        {
            contactId,
            allTags,
            selectedTags
        };

        await clientHub.Clients.TenantGroup(siteId).SendAsync("contact-tags-updated", model);
    }

    public async Task ConversationNoteAddedAsync(ConversationBase conversationBase, ConversationNote note)
    {
        var model = new
        {
            conversationBaseId = note.ConversationBaseId,
            note = new
            {
                id = note.Id,
                user = note.WorkspaceUser.DisplayName,
                date = note.CreatedAt,
                text = note.Text
            }
        };

        await clientHub.Clients.AdminGroup(conversationBase.SiteId).SendAsync("conversation-note-added", model);
        await clientHub.Clients.TeamGroup(conversationBase.TeamId).SendAsync("conversation-note-added", model);
    }

    public async Task CallUpdatedAsync(Call call)
    {
        var callViewModel = new CallViewModel(call);
        var model = new
        {
            call = callViewModel
        };

        await clientHub.Clients.AdminGroup(call.SiteId).SendAsync("call-updated", model);
        await clientHub.Clients.TeamGroup(call.TeamId).SendAsync("call-updated", model);
    }
    
    public async Task UserStatusUpdatedAsync(WorkspaceUser user)
    {
        var model = new
        {
            user = new
            {
                id = user.Id,
                status = user.Status,
            }
        };

        await clientHub.Clients.TenantGroup(user.SiteId).SendAsync("user-status-updated", model);
    }

    private object GetInitiatingUser(ConversationBase conversation, WorkspaceUser initiatingUser)
    {
        const int defaultId = 0;
        var assigningUserViewModel = new
        {
            id = defaultId,
            name = "default"
        };

        if (initiatingUser != null)
        {
            assigningUserViewModel = new
            {
                id = initiatingUser.Id,
                name = initiatingUser.DisplayName
            };
        }
        else
        {
            if (conversation.WorkflowJob?.Id != null)
                assigningUserViewModel = new
                {
                    id = defaultId,
                    name = conversation.WorkflowJob.Bot?.Name
                };
            if (conversation.AutomationJobId != null)
            {
                assigningUserViewModel = new
                {
                    id = defaultId,
                    name = conversation.AutomationJob?.Bot?.Name ?? "System"
                };
            }
        }

        return assigningUserViewModel;
    }

    private async Task<InboxViewModel> GetConversationBaseAsync(int siteId, long conversationBaseId)
    {
        var conversationBase = await context.ConversationBases
            .Include(x => x.Contact)
            .Include(x => x.Team)
            .Include(x => x.AutomationJob)
            .Include(x => x.WorkflowJobs)
            .Where(x => x.SiteId == siteId)
            .Where(x => x.Id == conversationBaseId)
            .FirstOrDefaultAsync();

        return new InboxViewModel(conversationBase);
    }

    public async Task CobrowseStateUpdatedAsync(int siteId, long conversationId, string state, string sessionId)
    {
        var model = new
        {
            conversationId,
            cobrowseState = state,
            cobrowseSessionId = sessionId
        };

        await clientHub.Clients.AdminGroup(siteId).SendAsync("cobrowse-state-updated", model);
        
        // Also notify the specific conversation's team
        var conversation = await context.ConversationBases
            .Where(x => x.Id == conversationId && x.SiteId == siteId)
            .FirstOrDefaultAsync();
        
        if (conversation != null)
        {
            await clientHub.Clients.TeamGroup(conversation.TeamId).SendAsync("cobrowse-state-updated", model);
        }
    }
}