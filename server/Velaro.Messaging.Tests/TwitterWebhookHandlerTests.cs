using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Velaro.Messaging.Data;
using Velaro.Messaging.Integrations.Twitter;
using Velaro.Messaging.Tests.Helpers;
using Xunit;

namespace Velaro.Messaging.Tests
{
    public class TwitterWebhookHandlerTests
    {
        private readonly Mock<ITwitterMessageReceiver> _receiver;
        private readonly TwitterWebhookHandler _handler;

        public TwitterWebhookHandlerTests()
        {
            _receiver = new Mock<ITwitterMessageReceiver>();
            _handler = new TwitterWebhookHandler(_receiver.Object);
        }

        [Fact]
        public async Task HandleDirectMessage()
        {
            var messages = new List<Message>();
            var profile = new TwitterProfile();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<TwitterProfile>(), It.IsAny<List<Message>>()))
                .Callback<TwitterProfile, List<Message>>((p, m) =>
                {
                    profile = p;
                    messages = m;
                });

            var json = await StubHelper.LoadAsync("twitter_webhook_direct_message.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));

            Assert.Single(messages);
            Assert.Equal("hi there. how are you today?", messages[0].Text);
            Assert.Equal("1376594081040699392", messages[0].SourceSenderId);
            Assert.Equal("1374431200924770308", messages[0].SourceRecipientId);
            Assert.Equal(1617041595762, messages[0].Timestamp.ToUnixTimeMilliseconds());
            Assert.Equal("1376598343728705541", messages[0].SourceId);
            Assert.Equal("ryan dev test", profile.Name);
            Assert.Equal("ryandevtest1", profile.ScreenName);
        }

        [Fact]
        public async Task HandleDirectMessageAttachment()
        {
            var messages = new List<Message>();
            var profile = new TwitterProfile();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<TwitterProfile>(), It.IsAny<List<Message>>()))
                .Callback<TwitterProfile, List<Message>>((p, m) =>
                {
                    profile = p;
                    messages = m;
                });

            var json = await StubHelper.LoadAsync("twitter_webhook_direct_message_attachment.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));

            var attachment = messages[0].Attachments.First();

            Assert.Equal("image", attachment.Type);
            Assert.Equal(
                "https://pbs.twimg.com/dm_gif_preview/1377241508076736512/GvigmGEk4Cg54Dd9GB0YYreb5BgBC9AySH84ZuH8n4b60aHmct.jpg",
                attachment.Url);
            Assert.Equal("ryan dev test", profile.Name);
            Assert.Equal("ryandevtest1", profile.ScreenName);
        }
    }
}
