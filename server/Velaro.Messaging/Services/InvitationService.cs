using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Invitations;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Logic.Rules.Conditions;
using Velaro.Messaging.ViewModels.Invitations.MessengerInvitations;

namespace Velaro.Messaging.Services
{
    public class InvitationService(
        Lazy<InvitationInteractionService> invitationInteractionService,
        MessagingContext context,
        Lazy<ExpressionEvaluator> expressionEvaluator)
    {
        public async Task<List<Invitation>> GetForSiteAsync(int siteId)
        {
            try
            {
                return await context.Invitations
                    .Where(x => x.SiteId == siteId)
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception e)
            {
                throw new Exception($"Error fetching invitations for site {siteId}", e);
            }
        }

        public async Task<Invitation> UpsertAsync(Invitation invitation)
        {
            ArgumentNullException.ThrowIfNull(invitation);

            try
            {
                if (invitation.Id == 0)
                {
                    await context.Invitations.AddAsync(invitation);
                }
                else
                {
                    context.Entry(invitation).State = EntityState.Modified;
                }

                await context.SaveChangesAsync();
                return invitation;
            }
            catch (Exception e)
            {
                throw new Exception("Unexpected error while upserting invitation", e);
            }
        }

        public async Task<Invitation> GetByIdAsync(int siteId, long id)
        {
            try
            {
                return await context.Invitations
                           .AsNoTracking()
                           .Where(x => x.SiteId == siteId)
                           .FirstOrDefaultAsync(x => x.Id == id)
                       ?? throw new KeyNotFoundException($"Invitation with ID {id} not found.");
            }
            catch (Exception e)
            {
                throw new Exception("Unexpected error while fetching invitation", e);
            }
        }

        public async Task DeleteAsync(int siteId, int id)
        {
            try
            {
                var invitation = await GetByIdAsync(siteId, id);
                context.Remove(invitation);
                await context.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new Exception("Unexpected error while deleting invitation", e);
            }
        }

        public async Task<MessengerInvitation> GetPassedInvitationAsync(int siteId, Contact contact)
        {
            var invitations = await GetForSiteAsync(siteId);

            //ignore invites that the contact has already interacted with
            var existingInteractions = await invitationInteractionService.Value.GetInteractionsForContactAsync(contact.Id);
            var invitationIdsToSkip = existingInteractions.Select(x => x.InvitationId);

            foreach (var invitation in invitations.Where(x => !invitationIdsToSkip.Contains(x.Id)))
            {
                var (passed, timeOnPageSeconds) = await ExpressionPassesAsync(invitation, contact);
                if (!passed) continue;

                var messengerInvitation = invitation.ToMessengerInvitation();
                messengerInvitation.TimeOnPageSeconds = timeOnPageSeconds;
                return messengerInvitation;
            }

            return null;
        }

        private async Task<(bool, int?)> ExpressionPassesAsync(Invitation invitation, IConvertForEval model)
        {
            var expression = JsonConvert.DeserializeObject<Expression>(invitation.TriggerExpressionBlob);
            var result = await expressionEvaluator.Value.EvaluateAsync(expression, model);

            if (result.DeferredConditions.Count == 0)
            {
                return (result.Passed, null);
            }

            if (result.DeferredConditions.Any(c => c.Type != ConditionTypes.TimeOnPage))
            {
                throw new Exception(
                    "Expression evaluator returned deferred conditions that Invitation rules cannot handle.");
            }

            if (result.DeferredConditions.Count > 1)
            {
                throw new Exception(
                    "Invitation rules should not have more than one timeOnPage condition in the same group.");
            }

            var serializedCondition = result.DeferredConditions.First();

            var timeOnPageSeconds = JsonConvert
                .DeserializeObject<TimeOnPageCondition>(serializedCondition.Data).Seconds;
            return (result.Passed, timeOnPageSeconds);
        }
    }
}