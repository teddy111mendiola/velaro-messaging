using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Integrations.Facebook
{
    public interface IFacebookWebhookHandler
    {
        Task HandleAsync(dynamic json);
    }

    public class FacebookWebhookHandler(IFacebookMessageReceiver messageReceiver, IMessageScrubberService scrubberService) : IFacebookWebhookHandler
    {

        private static readonly ILoggingService Logger = new LoggingService<FacebookWebhookHandler>();

        public async Task HandleAsync(dynamic json)
        {
            var messages = new List<Message>();
            Logger.Info($"Recieved the following json from Facebook: {json}");

            foreach (var entry in json.entry)
            {
                foreach (var messaging in entry.messaging)
                {
                    // Scrub sensitive data before storing in database
                    string messageText = messaging.message.text;
                    var scrubbedText = scrubberService.ScrubMessage(messageText);

                    var message = new Message
                    {
                        Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(Convert.ToInt64(messaging.timestamp)),
                        Text = scrubbedText,
                        SourceId = messaging.message.mid,
                        SourceSenderId = messaging.sender.id,
                        SourceRecipientId = messaging.recipient.id,
                        Type = MessageType.Contact
                    };

                    var attachments = messaging.message.attachments;

                    if (attachments != null)
                    {
                        foreach (var attachment in attachments)
                        {
                            message.Attachments.Add(new MessageAttachment
                            {
                                Type = attachment.type,
                                Url = attachment.payload.url
                            });
                        }
                    }

                    messages.Add(message);
                }
            }

            await messageReceiver.ReceiveMessagesAsync(messages);
        }
    }
}
