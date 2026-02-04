using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Controllers.Messenger;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Twilio;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface ISmsService
    {
        public Task<StartConversationResult> StartConversation(SmsForm form, int siteId);
        public Task SendNotification(int UserId, string to, string body);
    }

    public class SmsService(
        MessagingContext context,
        ITwilioApi twilioApi,
        IRoutingService routingService,
        ClientHubSender clientHub,
        ContactService contactService,
        ConversationService conversationService,
        IGoogleTranslateService googleTranslateService)
        : ISmsService
    {
        private static readonly ILoggingService Logger = new LoggingService<SmsService>();

        public async Task<StartConversationResult> StartConversation(SmsForm form, int siteId)
        {
            var startConversationResult = new StartConversationResult() { success = true };

            var deployment = await context.Deployments
                .Where(x => x.DeploymentId == form.DeploymentId)
                .FirstOrDefaultAsync();

            if (deployment == null)
            {
                throw new Exception($"There are no deployments associated with the deploymentId {form.DeploymentId}");
            }

            var teamId = deployment.TeamId;

            var integration = await context.TwilioIntegrations.Include(x => x.Team)
                .ThenInclude(team => team.RoutingConfig)
                .Where(x => x.Deleted == false)
                .Where(x => x.Team.Id == teamId)
                .FirstOrDefaultAsync(x => x.SiteId == siteId);

            if (integration == null)
            {
                Logger.Error("No SMS integration found.");
                startConversationResult.success = false;
                startConversationResult.error = "There was an error starting the conversation.";
                return startConversationResult;
            }

            var stopEntry = await context.SmsStopMessages
                .Where(x => x.SiteId == integration.SiteId)
                .SingleOrDefaultAsync(x => x.PhoneNumber == form.Phone);

            if (stopEntry != null)
            {
                startConversationResult.success = false;
                startConversationResult.error =
                    "The number given has used the STOP command. Text START to resubscribe.";
                return startConversationResult;
            }

            // https://www.twilio.com/legal/messaging-policy

            // The initial message that you send to an individual needs to include the following language: "Reply STOP
            // to unsubscribe," or the equivalent using another standard opt-out keyword, such as STOPALL, UNSUBSCRIBE,
            // CANCEL, END, and QUIT.

            // This is also an opportunity to convert the user input phone number into a standardized format. 

            string normalizedPhoneNumber;

            try
            {
                var msgResource = twilioApi.SendMessage(
                    @from: integration.PhoneNumber,
                    to: form.Phone,
                    body: "An agent will be with you shortly. Reply STOP to unsubscribe.");

                normalizedPhoneNumber = msgResource.To;
            }
            catch (Twilio.Exceptions.ApiException e)
            {
                Logger.Exception(new Exception("Error sending consent sms", e));
                startConversationResult.success = false;
                startConversationResult.error = "Invalid phone number.";
                return startConversationResult;
            }

            // todo: we may want to handle blocked ip addresses here
            // todo: we may want to rate limit requests from the same ip address

            var contact = await context.Contacts
                .Where(x => x.SiteId == siteId)
                .Where(x => x.Phone == normalizedPhoneNumber)
                .FirstOrDefaultAsync();

            if (contact == null)
            {
                contact = new Contact
                {
                    SiteId = integration.SiteId,

                    Phone = normalizedPhoneNumber
                };
                contact.SetName(form.Name);
                await contactService.CreateContactAsync(contact);
            }

            var conversationCreated = false;

            var conversation = await context.Conversations
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.ContactId == contact.Id)
                .Include(x => x.Attributes)
                .Include(c => c.AutomationJob)
                .ThenInclude(automationJob => automationJob.AIConfiguration)
                .Include(c => c.Notes)
                .Include(c => c.Contact)
                .Include(c => c.AssignedUser)
                .Include(conversation => conversation.Messages)
                .Include(c => c.WorkflowJobs).Include(conversationBase => conversationBase.Team)
                .ThenInclude(team => team.RoutingConfig)
                .FirstOrDefaultAsync(x => x.EndTimestamp == null);

            // Check if existing conversation is valid before resuming thread
            // If it has errors or no workflow, auto-resolve it and start fresh
            if (conversation != null && (conversation.IVRErrorCode != null ||
                (conversation.AutomationJobId == null && conversation.WorkflowJobs?.Count == 0)))
            {
                Logger.Info($"[SMS] StartConversation - Existing SMS conversation has errors or no workflow, auto-resolving: " +
                    $"conversationId={conversation.Id}, errorCode={conversation.IVRErrorCode}, " +
                    $"automationJobId={conversation.AutomationJobId}, workflowCount={conversation.WorkflowJobs?.Count}");

                conversation.Status = ConversationStatus.Resolved;
                conversation.EndTimestamp = DateTime.UtcNow;
                conversation.ResolvedBy = "System";
                conversation.ResolvedReason = "SMSBrokenConversationAutoCleanup";
                await context.SaveChangesAsync();

                conversation = null;  // Force creation of new conversation
            }

            if (conversation == null)
            {
                conversationCreated = true;

                var messageLanguage = "";
                if (contact == null || string.IsNullOrEmpty(contact.Language))
                {
                    messageLanguage = await googleTranslateService.DetectLanguage(form.Message);
                    if (contact != null)
                    {
                        contact.Language = messageLanguage;
                    }
                }

                var model = new CreateConversationModel
                {
                    SiteId = integration.SiteId,
                    TeamId = integration.TeamId,
                    Language = messageLanguage,
                    ContactId = contact.Id,
                    Source = ConversationSource.TwilioSms
                };

                var (createdContactId, createdConvoId) = await conversationService.StartAsync(model);
            }

            var message = new Message
            {
                SiteId = siteId,
                Text = form.Message,
                Contact = contact,
                Type = MessageType.Contact
            };

            conversation.Messages.Add(message);

            if (conversationCreated)
            {
                if (conversation.Team.RoutingConfig.RoutingAction == RoutingActions.AutoRoute)
                {
                    var routingRequest = new RoutingRequest
                    {
                        SiteId = conversation.SiteId,
                        ConversationBaseId = conversation.Id
                    };
                    await routingService.RouteConversationAsync(routingRequest);
                }
            }

            await context.SaveChangesAsync();

            // push the conversation to agents.
            if (conversationCreated)
            {
                await clientHub.ConversationCreatedAsync(conversation.Id, siteId);
            }
            else
            {
                await clientHub.ReceiveMessageAsync(conversation, message);
            }

            return startConversationResult;
        }

        public async Task SendNotification(int userId, string to, string body)
        {
            var from = AppSettings.TwilioNumber;
            var settings =
                await context.NotificationSettings.SingleOrDefaultAsync(x => x.WorkspaceUserId == userId);
            var textAlertSetting = settings?.TextAlerts;
            if (textAlertSetting.GetValueOrDefault() && (to != null && to != "undefined"))
            {
                twilioApi.SendMessage(from, to, body);
            }
        }
    }

    public class StartConversationResult
    {
        public string error { get; set; }
        public bool success { get; set; }
    }
}