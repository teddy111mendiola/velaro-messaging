using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.ViewModels;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.WhatsApp
{
    public interface IWhatsAppWebhookHandler
    {
        Task HandleAsync(dynamic json);
    }

    public class WhatsAppWebhookHandler(IWhatsAppMessageReceiver messageReceiver) : IWhatsAppWebhookHandler
    {
        private static readonly ILoggingService Logger = new LoggingService<WhatsAppWebhookHandler>();

        public async Task HandleAsync(dynamic json)
        {
            var result = new List<ReceiveWhatsAppInput>();
            Logger.Info($"Recieved the following json from WhatsApp: {json}");

            //Throw out the "object" property from the json, it just causes deserialization issues
            JObject jObject = JObject.Parse(json.ToString());
            jObject.Property("object")?.Remove();

            //Deserialize the json
            var myDeserializedClass = JsonConvert.DeserializeObject<WhatsAppWebhookResponse.Root>(jObject.ToString());

            foreach (var entry in myDeserializedClass.entry)
            {
                //Get the contacts on the conversation
                var contactsList = new List<WhatsAppWebhookResponse.Contact>();
                entry.changes.ForEach(change =>
                    contactsList.AddRange(
                        change.value.contacts?.ToList() ?? new List<WhatsAppWebhookResponse.Contact>()));

                //Handle messages
                entry.changes?.ForEach(change =>
                {
                    // Skip this iteration if there are no messages
                    if (change.value?.messages == null) return;

                    var metadata = change.value.metadata;

                    // Process each message
                    change.value.messages.ForEach(message =>
                    {
                        if (metadata?.phone_number_id != null)
                        {
                            result.Add(HandleMessage(message, metadata.phone_number_id, contactsList, entry.id));
                        }
                    });
                });
            }

            await messageReceiver.ReceiveMessagesAsync(result);
        }

        private static ReceiveWhatsAppInput HandleMessage(WhatsAppWebhookResponse.Message message, string phoneNumberId,
            List<WhatsAppWebhookResponse.Contact> contactsList, string businessId)
        {
            if (message.type == "audio" || message.type == "image" || message.type == "video")
            {
                Logger.Warn(
                    $"We recieved an audio, image, or video message from WhatsApp, we dont currently support these.");
                return null;
            }

            ReceiveWhatsAppInput result;
            try
            {
                result = new ReceiveWhatsAppInput
                {
                    From = message.from,
                    PageId = phoneNumberId,
                    Body = message.type == "interactive"
                        ? (message.interactive.type == "button_reply"
                            ? message.interactive.button_reply.title
                            : message.interactive.list_reply.title)
                        : message.text.body,
                    Referral = message.referral,
                    BusinessId = businessId
                };
            }
            catch (NullReferenceException ex)
            {
                Logger.Error($"Failed to parse WhatsApp message: {ex}", customData: new Dictionary<object, object>
                {
                    { "message", message }
                });
                throw;
            }

            if (contactsList == null) return result;
            if (contactsList?.Count <= 0) return result; //no contacts - return what we have
            //for now - lets just assume a conversation between 2 people (group chats out of scope)
            var contact = contactsList.FirstOrDefault();
            if (contact != null)
            {
                result.ContactName = contact.profile?.name;
            }

            return result;
        }
    }
}