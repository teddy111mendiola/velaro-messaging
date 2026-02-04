using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Hubs;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;
using Velaro.Messaging.Services.CRM.NetSuite;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.WhatsApp
{
    public interface IWhatsAppMessageReceiver
    {
        Task HandleMessageAsync(ReceiveWhatsAppInput input);

        Task ReceiveMessagesAsync(List<ReceiveWhatsAppInput> messages);
    }

    public class WhatsAppMessageReceiver(
        MessagingContext context,
        IWhatsAppApi whatsAppApi,
        INetSuiteApi netSuiteApi,
        ConversationService conversationService,
        IMessageService messageService,
        IGoogleTranslateService googleTranslateService,
        ClientHubSender clientHub,
        WorkflowJobProcessor workflowJobProcessor,
        IAutomationService automationService,
        AIService aiService,
        HttpRequestData httpRequestData,
        IMessageScrubberService scrubberService)
        : IWhatsAppMessageReceiver
    {
        private static readonly ILoggingService Logger = new LoggingService<WhatsAppMessageReceiver>();
        private readonly IntegrationLogger _integrationLogger = new(context);
        private readonly string _integrationType = "NetSuite";

        public async Task ReceiveMessagesAsync(List<ReceiveWhatsAppInput> messages)
        {
            foreach (var message in messages)
            {
                if (message == null) continue;
                await HandleMessageAsync(message);
            }

            await context.SaveChangesAsync();
        }

        public async Task HandleMessageAsync(ReceiveWhatsAppInput input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            // find the integration for this phone number

            var integration = await context.WhatsAppIntegrations.Include(x => x.Team)
                .FirstOrDefaultAsync(x => x.BusinessId == input.BusinessId);

            // var integration = await _context.WhatsAppIntegrations.Include(x => x.Team)
            //     .FirstOrDefaultAsync(x => x.PageId == input.PageId);

            if (integration == null)
            {
                throw new Exception($"integration does not exist for WhatsApp number: {input.To}");
            }

            if (integration.Deleted)
            {
                throw new Exception($"integration has been deleted for WhatsApp number: {input.To}");
            }

            // handle STOP, UNSUBSCRIBE, etc.

            if (input.IsStopMessage())
            {
                Logger.Info($"received STOP message from {input.From}");

                await HandleStopMessageAsync(
                    siteId: integration.SiteId,
                    teamId: integration.TeamId,
                    tenantPhoneNumber: integration.PageId,
                    contactPhoneNumber: input.From
                );

                return;
            }

            var contact = await context.Contacts
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.Phone == input.From)
                .FirstOrDefaultAsync();


            Conversation conversation = null;
            var contactId = 0L;
            if (contact != null)
            {
                contactId = contact.Id;
                conversation = await context.Conversations
                    .Where(x => x.SiteId == integration.SiteId)
                    .Where(x => x.ContactId == contactId)
                    .Include(x => x.Attributes)
                    .Include(c => c.AutomationJob)
                    .ThenInclude(automationJob => automationJob.AIConfiguration)
                    .Include(c => c.Notes)
                    .Include(c => c.Contact)
                    .Include(c => c.AssignedUser)
                    .Include(conversation => conversation.Messages)
                    .Include(c => c.WorkflowJobs)
                    .FirstOrDefaultAsync(x => x.EndTimestamp == null);
            }

            // Scrub sensitive data before storing in database
            var scrubbedText = scrubberService.ScrubMessage(input.Body);

            var message = new Message
            {
                Text = scrubbedText,
                Contact = contact,
                SiteId = integration.SiteId,
                Conversation = conversation,
                Language = conversation?.Contact.Language,
                Type = MessageType.Contact,
            };

            foreach (var mediaObject in input.MediaObjects)
            {
                Logger.Info($"attaching {mediaObject}");

                message.Attachments.Add(new MessageAttachment
                {
                    Type = MessageAttachmentTypes.MapFromContentType(mediaObject.ContentType),
                    Url = mediaObject.Url
                });
            }

            // create a new conversation if they're not in one.
            var newConvo = false;
            if (conversation == null)
            {
                var messageLanguage = "";
                if (contact == null || string.IsNullOrEmpty(contact.Language))
                {
                    messageLanguage = await googleTranslateService.DetectLanguage(input.Body);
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
                    InitialMessage = message,
                    ContactId = contactId,
                    Source = ConversationSource.WhatsApp
                };

                var (createdContactId, createdConvoId) = await conversationService.StartAsync(model);

                conversation = await context.Conversations
                    .Where(x => x.SiteId == integration.SiteId)
                    .Where(x => x.Id == createdConvoId)
                    .Include(x => x.Attributes)
                    .Include(c => c.AutomationJob)
                    .ThenInclude(automationJob => automationJob.AIConfiguration)
                    .Include(c => c.Notes)
                    .Include(c => c.Contact)
                    .Include(c => c.AssignedUser)
                    .Include(conversation => conversation.Messages)
                    .Include(c => c.WorkflowJobs)
                    .FirstOrDefaultAsync(x => x.EndTimestamp == null);

                if (conversation == null)
                {
                    throw new Exception("conversation not found");
                }

                conversation.Contact.Phone = input.From;
                newConvo = true;
            }

            //conversation.Phone = input.From;

            if (input.Referral != null)
            {
                var referralData = conversation.Attributes.FirstOrDefault(x => x.Name == "facebook_referral")?.Value;
                if (referralData == null)
                    await AddReferralNoteAsync(input, conversation);
            }

            //Grab the last message before we add a new one
            var lastMessage = conversation.Messages.OrderByDescending(x => x.Timestamp).FirstOrDefault();


            if (message.Text != null)
            {
                conversation.LastMessageText = message.Text;
                conversation.LastMessageTimestamp = message.Timestamp;
            }

            if (!newConvo)
                await context.Messages.AddAsync(message);

            await context.SaveChangesAsync();
            await clientHub.ContactUpdatedAsync(conversation.Contact);

            if (conversation.AssignedUser != null && !LanguageService.IsLanguageSame(conversation.AssignedUser.Language,
                    conversation.Contact.Language))
            {
                if (conversation.AssignedUser.ChatTranslationsEnabled)
                {
                    await messageService.UpdateTranslationsAsync(conversation.SiteId, conversation.Id,
                        conversation.AssignedUser.Language, conversation.Contact.Language);
                    var translatedMessage = await messageService.GetCurrentTranslatedMessage(conversation.SiteId,
                        conversation.Id, message.Id,
                        conversation.AssignedUser.Language);
                    await clientHub.ReceiveMessageAsync(conversation, translatedMessage);
                }
                else
                {
                    await clientHub.ReceiveMessageAsync(conversation, message);
                }
            }
            else
            {
                await clientHub.ReceiveMessageAsync(conversation, message);
            }

            if (!string.IsNullOrEmpty(conversation.AutomationJob?.Id) && !newConvo && lastMessage?.Type != MessageType.Contact)
            {
                if (conversation.AutomationJob?.AIConfiguration != null)
                {
                    await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
                }
                else
                {
                    await automationService.ContinueAutomationAsync(conversation, message.Text);
                }
            }

            if (!string.IsNullOrEmpty(conversation.WorkflowJob?.Id) && !newConvo && lastMessage?.Type != MessageType.Contact)
            {
                if (conversation.AutomationJob?.AIConfiguration != null)
                {
                    await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
                }
                else
                {
                    BackgroundJob.Enqueue(() =>
                        workflowJobProcessor.ContinueJobAsync(conversation.WorkflowJob.Id, message.Text, httpRequestData));
                }
            }

            if (!string.IsNullOrEmpty(conversation.WorkflowJob?.Id) && !newConvo &&
                conversation.AutomationJob?.AIConfiguration != null)
            {
                await aiService.HandleChatCompletionAsync(conversation, conversation.AutomationJob.AIConfiguration);
            }

            // await _hub.Clients.TeamGroup(integration.TeamId)
            //     .SendAsync("receive-message", new ClientHubReceiveMessageModel(conversation, message));
            // if(!newConvo)
            //     await _workflowJobProcessor.ContinueJobAsync(conversation.WorkflowJobId, message.Text);
        }

        private async Task HandleStopMessageAsync(int siteId, int teamId, string tenantPhoneNumber,
            string contactPhoneNumber)
        {
            var existing = await context.SmsStopMessages
                .Where(x => x.SiteId == siteId)
                .SingleOrDefaultAsync(x => x.PhoneNumber == contactPhoneNumber);

            if (existing != null)
            {
                Logger.Info($"stop message already exists for {contactPhoneNumber}");
                return;
            }

            await context.SmsStopMessages.AddAsync(new SmsStopMessage
            {
                SiteId = siteId,
                PhoneNumber = contactPhoneNumber
            });

            Logger.Info($"creating stop message record for {contactPhoneNumber}");

            await context.SaveChangesAsync();

            // send one last sms back to the user to let them know they've unsubscribed.

            Logger.Info($"sending stop message confirmation to {contactPhoneNumber}");


            await whatsAppApi.SendTextMessage(
                siteId: siteId,
                teamId: teamId,
                recipientPhone: contactPhoneNumber,
                message: "OK, you will no longer receive messages from this number."
            );

            // send sms unsubscribe message to agents
        }

        private async Task HandleNetSuiteRecordCreation(WhatsAppIntegration integration, ReceiveWhatsAppInput input)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == integration.SiteId)
                .Where(x => x.Team == integration.Team)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            // NetSuite requires a subsidiary on creation - we'll use the default from the config
            var subsidiary = await context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.NetSuiteField == "subsidiary")
                .Select(x => x.DefaultValue)
                .FirstOrDefaultAsync();

            if (subsidiary == null)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType,
                    "NetSuite subsidiary missing - create a row for subsidiary in the NetSuite lead and provide a default value");
                throw new Exception(
                    "NetSuite subsidiary missing - create a row for subsidiary in the NetSuite lead and provide a default value");
            }

            //Check to see if a lead already exists for this phone number
            dynamic searchResult = await netSuiteApi.ExecuteQueryAsync<object>(config,
                $"SELECT * FROM customer WHERE phone like '{input.From}'", limit: 1);

            if (searchResult.items.Count == 0) //If not make one
            {
                dynamic lead = await CreateNetSuiteLead(config, input, subsidiary);
                //And then create an opportunity using that lead
                await CreateNetSuiteOpportunity(config, input, subsidiary, lead.ToString());
            }
            else //If yes, make an opportunity
            {
                await CreateNetSuiteOpportunity(config, input, subsidiary, searchResult.items[0].id.ToString());
            }
        }

        private async Task<object> CreateNetSuiteLead(NetSuiteConfig config, ReceiveWhatsAppInput input,
            string subsidiary)
        {
            var fields = new List<Object>();
            if (input.ContactName == null)
            {
                fields.Add(new { name = "firstname", value = input.From });
                fields.Add(new { name = "lastname", value = input.From });
            }
            else if (input.ContactName.Contains(' '))
            {
                var name = input.ContactName.Split(" ");
                fields.Add(new { name = "firstname", value = name[0] });
                fields.Add(new { name = "lastname", value = name[1] });
            }
            else
            {
                fields.Add(new { name = "firstname", value = input.ContactName });
                fields.Add(new { name = "lastname", value = input.From });
            }

            fields.Add(new { name = "isperson", value = "T" });
            fields.Add(new { name = "phone", value = input.From });
            fields.Add(new { name = "subsidiary", value = subsidiary });

            try
            {
                var searchResult =
                    await netSuiteApi.RelayAsync(config, "create", new List<string> { "Lead" }, fields);
                return searchResult;
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Lead {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
                return e;
            }
        }

        private async Task CreateNetSuiteOpportunity(NetSuiteConfig config, ReceiveWhatsAppInput input,
            string subsidiary, string entityId)
        {
            // It seems for opportunity creation NetSuite requires a "customform" to be defined, so we'll use the default from the config
            var customForm = await context.NetSuiteMappings
                .Where(x => x.NetSuiteConfigId == config.Id)
                .Where(x => x.NetSuiteField == "customform")
                .Select(x => x.DefaultValue)
                .FirstOrDefaultAsync();

            if (customForm == null)
            {
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType,
                    "NetSuite customForm missing - create a row for customForm in the NetSuite lead and provide a default value");
                throw new Exception(
                    "NetSuite customForm missing - create a row for customForm in the NetSuite lead and provide a default value");
            }

            var fields = new List<Object>();
            fields.Add(new { name = "entity", value = entityId });
            fields.Add(new { name = "customform", value = customForm });
            fields.Add(new { name = "subsidiary", value = subsidiary });
            fields.Add(new { name = "tranid", value = input.From });
            fields.Add(new { name = "memo", value = input.Body });

            try
            {
                var searchResult =
                    await netSuiteApi.RelayAsync(config, "create", new List<string> { "Opportunity" }, fields);
            }
            catch (Exception e)
            {
                Logger.Error($"Error creating NetSuite Opportunity {e}");
                await _integrationLogger.LogExecutionMessageAsync(config.SiteId, _integrationType, e.ToString());
            }
        }

        private async Task AddReferralNoteAsync(ReceiveWhatsAppInput input, Conversation conversation)
        {
            var noteText = "Referral Headline: " + input.Referral.headline + "\n" +
                           "Referral Body: " + input.Referral.body + "\n" +
                           "Referral URL: " + input.Referral.source_url + "\n" +
                           "Referral Type: " + input.Referral.source_type + "\n" +
                           "Referral Id: " + input.Referral.source_id + "\n";

            var referralNote = new ConversationNote
            {
                Text = noteText,
                ConversationBase = conversation,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await context.ConversationNotes.AddAsync(referralNote);
            conversation.Attributes.Add(new ConversationAttribute
            {
                ConversationBase = conversation,
                Name = "facebook_referral",
                Value = JsonConvert.SerializeObject(input.Referral)
            });
        }
    }


    public class ReceiveWhatsAppInput
    {
        public string Body { get; set; }
        public string To { get; set; }
        public string ContactName { get; set; }
        public string From { get; set; }
        public string PageId { get; set; }
        public int SiteId { get; set; }
        public List<MediaObject> MediaObjects { get; set; } = new();
        public WhatsAppWebhookResponse.Referral Referral { get; set; }
        public string BusinessId { get; set; }

        public bool IsStopMessage()
        {
            if (Body == null)
            {
                return false;
            }

            var normalized = Body.Trim().ToLowerInvariant();

            return normalized == "stop" ||
                   normalized == "stopall" ||
                   normalized == "unsubscribe" ||
                   normalized == "cancel" ||
                   normalized == "end" ||
                   normalized == "quit";
        }
    }

    public class MediaObject
    {
        public string Url { get; set; }
        public string ContentType { get; set; }
    }
}