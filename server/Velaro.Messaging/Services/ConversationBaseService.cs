using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Controllers.Messenger;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public abstract class ConversationBaseService(
        MessagingContext context,
        IRoutingService routingService,
        ClientHubSender clientHub,
        ContactService contactService)
    {
        private readonly LoggingService<ConversationBaseService> _logger = new();

        public async Task<(long ContactId, long ConversationBaseId)> StartAsync(CreateConversationModel model)
        {
            var team = await context.Teams.FirstOrDefaultAsync(x => x.SiteId == model.SiteId && x.Id == model.TeamId);

            if (team == null)
            {
                throw new Exception($"There are no teams associated with the teamId {model.TeamId}");
            }

            var conversationBase = Instantiate();
            conversationBase.SiteId = model.SiteId;
            conversationBase.Team = team;

            var contact = await AddContactToConversationBaseAsync(model);
            conversationBase.Contact = contact;

            AddSurveyInfoToConversationBase(model.Survey, conversationBase);

            //not applicable until we allow intro messages
            // conversation.Messages.Add(new Message
            // {
            //     SiteId = siteId,
            //     Text = model.Message,
            //     Contact = contact,
            //     Type = "contact",
            //     Team = team,
            // });

            AddConversationBaseToEventTimeline(contact.Id);

            BeforeRoute(conversationBase, model);

            await context.ConversationBases.AddAsync(conversationBase);
            //save now to get id
            await context.SaveChangesAsync();

            var routingRequest = new RoutingRequest
            {
                SiteId = model.SiteId,
                ConversationBaseId = conversationBase.Id
            };
            await routingService.RouteConversationAsync(routingRequest);

            await AfterRouteConversationAsync(conversationBase);
            //save again after route
            await context.SaveChangesAsync();
            if (conversationBase.Status == ConversationStatus.Open)
            {
                await clientHub.ConversationCreatedAsync(conversationBase.Id, conversationBase.SiteId);
            }

            return (ContactId: contact.Id, ConversationBaseId: conversationBase.Id);
        }

        private void AddConversationBaseToEventTimeline(long contactId)
        {
            var eventTimeline = new EventTimeline
            {
                ContactId = contactId,
                EventType = EventType.ConversationCreated
            };

            context.EventTimelines.Add(eventTimeline);
        }

        public void AddSurveyInfoToConversationBase(SurveySubmissionForm form,
            ConversationBase conversationBase)
        {
            if (form == null)
            {
                return;
            }

            var name = form.Type switch
            {
                "prechat" => $"Pre-Chat Survey - {conversationBase.Team.Name}",
                "postchat" => $"Post-Chat Survey - {conversationBase.Team.Name}",
                "unavailable" => $"Unavailable Survey - {conversationBase.Team.Name}",
                _ => ""
            };

            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            //store survey submission
            var surveySubmission = new SurveySubmission
            {
                Name = name,
                Contact = conversationBase.Contact,
                Type = form.Type,
                Answers = form.Answers
                    .Select(x => new SurveyAnswer
                    {
                        Answer = x.Answer,
                        Question = x.Question
                    }).ToList()
            };
            conversationBase.SurveySubmissions.Add(surveySubmission);

            //store extracted data from survey
            var extractedData = form.ExtractedData;
            if (extractedData != null)
            {
                conversationBase.Attributes = extractedData
                    .Where(x => !string.IsNullOrWhiteSpace(x.Value))
                    .Select(x => new ConversationAttribute
                    {
                        Name = x.Key,
                        Value = x.Value
                    }).ToList();

                foreach (var data in extractedData)
                {
                    contactService.UpdateContact(conversationBase.Contact, data.Key, data.Value, false);
                }
            }
        }

        private async Task<Contact> AddContactToConversationBaseAsync(CreateConversationModel model)
        {
            var contact = await context.Contacts
                .Where(x => x.SiteId == model.SiteId)
                .SingleOrDefaultAsync(x => x.Id == model.ContactId);

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = model.SiteId,
                };

                await contactService.CreateContactAsync(contact);
            }

            if (!string.IsNullOrEmpty(model.PhoneNumber))
            {
                contact.Phone = model.PhoneNumber;
            }

            contact.Language = !string.IsNullOrEmpty(model.Language) ? model.Language : "en";

            return contact;
        }

        // public async Task ReopenConversationAsync(int siteId, long conversationBaseId)
        // {
        //     var conversationBase = await GetConversationBaseAsync(siteId, conversationBaseId);
        //
        //     if (conversationBase == null)
        //     {
        //         throw new Exception("conversation to reopen was not found");
        //     }
        //
        //     await ReopenConversationAsync(conversationBase);
        // }
        //
        // public async Task ReopenConversationAsync(ConversationBase conversation)
        // {
        //     conversation.Status = ConversationStatus.Open;
        //     conversation.EndTimestamp = null;
        //
        //     await context.SaveChangesAsync();
        //
        //     await clientHub.ConversationReopenedAsync(conversation);
        //     await messengerHub.ConversationReopenedAsync(conversation);
        // }

        protected abstract void BeforeRoute(ConversationBase conversationBase, CreateConversationModel model);
        protected abstract Task AfterRouteConversationAsync(ConversationBase conversationBase);
        protected abstract ConversationBase Instantiate();

        public abstract Task ResolveAsync(int siteId, long conversationBaseId, WorkspaceUser workspaceUser,
            string resolvedReason, string topic);

        public abstract Task ResolveAsync(ConversationBase conversation, WorkspaceUser workspaceUser,
            string resolvedReason,
            string topic);

        protected abstract Task<ConversationBase> GetAsync(int siteId, long conversationBaseId);

        public abstract Task ProcessNewAssignedAgentAsync(ConversationBase conversationBase,
            WorkspaceUser? assigningUser = null,
            bool isAutoRouted = false);

        /*public async Task TransferToTeamAsync(Conversation conversation, int teamId, bool aiFunctionCall)
        {
            var team = await _context.Teams.FirstOrDefaultAsync(x => x.Id == teamId);
            if (team == null)
            {
                throw new Exception($"Team not found for transfer: {teamId}");
            }

            conversation.TeamId = teamId;
            var transferMessage = new Message()
            {
                Text = $"Transferring conversation to an available agent",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.Messages.Add(transferMessage);
            await _context.SaveChangesAsync();

            await _messengerHub.ReceiveMessageAsync(transferMessage);
            await _clientHub.ReceiveMessageAsync(conversation, transferMessage);

            if (conversation.Team.RoutingType == null || !conversation.Team.AutoRoute || conversation.Status == "Resolved" && aiFunctionCall == false)
            {
                var assigningUser = new WorkspaceUser()
                {
                    Id = 0,
                    DisplayName = "bot"
                };
                await _clientHub.TeamAssignmentAsync(conversation, team.Id, assigningUser);
            }

            var routingRequest = new RoutingRequest{InitiatingUser = null, AssignmentType = "Team", AIFunctionCall = aiFunctionCall};
            await _routingService.RouteConversationAsync(conversation, routingRequest);


            await _autoResponder.HandleAutoResponse(conversation);

            conversation.AutomationJob = null;
            await _context.SaveChangesAsync();

            if (conversation.AssignedUser == null)
            {
                await _clientHub.ConversationCreatedAsync(conversation);
            }
        }*/

        /*public async Task TransferToAgentAsync(Conversation conversation, long userId)
        {
            var user = await _context.WorkspaceUsers.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                throw new Exception($"User not found for transfer: {userId}");
            }

            var transferMessage = new Message()
            {
                Text = $"Transferring conversation to {user.DisplayName}",
                Contact = conversation.Contact,
                SiteId = conversation.SiteId,
                Conversation = conversation,
                Type = MessageType.System
            };
            conversation.AssignedUser = user;
            conversation.Messages.Add(transferMessage);
            await _context.SaveChangesAsync();

            await _messengerHub.ReceiveMessageAsync(transferMessage);
            await _clientHub.ReceiveMessageAsync(conversation, transferMessage);
            await ProcessNewAssignedAgentAsync(conversation);
        }*/
    }

    public class CreateConversationModel
    {
        public int SiteId { get; set; }
        public int TeamId { get; set; }
        public long? ContactId { get; set; }

        public SurveySubmissionForm? Survey { get; set; }
        public string Language { get; set; } = "en";
        public Message? InitialMessage { get; set; }
        public string Source { get; set; }
        public string PhoneNumber { get; set; }
        public string GeoCountryCode { get; set; }
        // Geo location details
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string IpAddress { get; set; }
    }
}