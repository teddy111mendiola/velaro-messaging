using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Integrations.Twitter
{
    public interface ITwitterWebhookHandler
    {
        Task HandleAsync(dynamic json);
    }

    public class TwitterWebhookHandler(ITwitterMessageReceiver messageReceiver, IMessageScrubberService scrubberService) : ITwitterWebhookHandler
    {
        public async Task HandleAsync(dynamic json)
        {
            var directMessageEvents = json.direct_message_events;

            if (directMessageEvents == null)
            {
                // only handling direct_message_events for now.
                return;
            }

            var messages = new List<Message>();
            string forUserId = json.for_user_id;
            var senderId = "";

            foreach (var directMessageEvent in directMessageEvents)
            {
                string type = directMessageEvent.type;
                var messageCreate = directMessageEvent.message_create;
                senderId = messageCreate.sender_id;

                if (forUserId == senderId)
                {
                    // Ignore messages sent from the integrated twitter account.
                    continue;
                }

                var messageData = messageCreate.message_data;
                var attachment = messageData.attachment;

                // Scrub sensitive data before storing in database
                string messageText = messageData.text;
                var scrubbedText = scrubberService.ScrubMessage(messageText);

                var message = new Message
                {
                    Timestamp = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(directMessageEvent.created_timestamp.ToString())),
                    Text = scrubbedText,
                    SourceId = directMessageEvent.id,
                    SourceRecipientId = messageCreate.target.recipient_id,
                    SourceSenderId = senderId,
                    Type = MessageType.Contact
                };

                if (attachment != null)
                {
                    // todo: media_url_https is a still image for gifs, we'll need to do some extra work here and
                    // provide variants[0].url which is an mp4 video
                    
                    message.Attachments.Add(new MessageAttachment
                    {
                        Type = "image",
                        Url = attachment.media.media_url_https
                    });
                }
                
                messages.Add(message);
            }

            var user = json.users[senderId];

            var profile = new TwitterProfile
            {
                Id = user.id,
                Name = user.name,
                ScreenName = user.screen_name,
                ProfileImageUrl = user.profile_image_url_https
            };

            await messageReceiver.ReceiveMessagesAsync(profile, messages);
        }
    }

    public class TwitterProfile
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ScreenName { get; set; }
        public string ProfileImageUrl { get; set; }
    }
}
