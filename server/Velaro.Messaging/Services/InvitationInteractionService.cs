using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Invitations;

namespace Velaro.Messaging.Services;

public class InvitationInteractionService(MessagingContext messagingContext, InvitationService invitationService)
{
    public async Task AddInvitationInteractionAsync(int siteId, long invitationId, long contactId,
        string interactionType)
    {
        var invite = await invitationService.GetByIdAsync(siteId, invitationId);
        if (invite == null)
        {
            //maybe this invite was deleted 
            return;
        }

        var existingInteraction = await messagingContext.InvitationInteractions
            .FirstOrDefaultAsync(x => x.InvitationId == invitationId && x.ContactId == contactId);
        if (existingInteraction != null)
        {
            //you should never have an existing interaction with an invite. It shouldn't have been displayed to the contact
            throw new Exception($"The contact {contactId} has already interacted with invitation {invitationId}");
        }

        var expirationDate = invite.ResetFrequency switch
        {
            InvitationResetFrequency.Never => DateTimeOffset.MaxValue,
            InvitationResetFrequency.Hourly => DateTimeOffset.UtcNow.AddHours(1),
            InvitationResetFrequency.Daily => DateTimeOffset.UtcNow.AddDays(1),
            InvitationResetFrequency.Weekly => DateTimeOffset.UtcNow.AddDays(7),
            InvitationResetFrequency.Monthly => DateTimeOffset.UtcNow.AddMonths(1),
            InvitationResetFrequency.Yearly => DateTimeOffset.UtcNow.AddYears(1),
            _ => DateTime.MaxValue
        };

        var interaction = new InvitationInteraction
        {
            InvitationId = invitationId,
            InvitationName = invite.Name,
            ContactId = contactId,
            InteractionType = interactionType,
            InteractionDate = DateTime.UtcNow,
            ExpirationDate = expirationDate
        };

        try
        {
            messagingContext.InvitationInteractions.Add(interaction);
            await messagingContext.SaveChangesAsync();
        }
        catch (Exception e)
        {
            throw new Exception("Error adding invitation interaction", e);
        }
    }

    public async Task<List<InvitationInteraction>> GetInteractionsForContactAsync(long contactId)
    {
        try
        {
            var interactions = await messagingContext.InvitationInteractions
                .Where(x => x.ContactId == contactId)
                .ToListAsync();

            //remove interactions that have expired from the db
            var expiredInteractions = interactions.Where(x => x.ExpirationDate < DateTime.UtcNow).ToList();
            if (expiredInteractions.Any())
            {
                messagingContext.InvitationInteractions.RemoveRange(expiredInteractions);
                await messagingContext.SaveChangesAsync();
            }

            return interactions.Except(expiredInteractions).ToList();
        }
        catch (Exception e)
        {
            throw new Exception($"Error fetching invitation interactions for contact {contactId}", e);
        }
    }
}

public static class InvitationInteractionType
{
    public const string Click = "Click";
    public const string Close = "Close";
}