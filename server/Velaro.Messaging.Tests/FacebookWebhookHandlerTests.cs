using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Integrations.Facebook;
using Velaro.Messaging.Tests.Helpers;
using Xunit;

namespace Velaro.Messaging.Tests
{
    public class FacebookWebhookHandlerTests
    {
        private readonly Mock<IFacebookMessageReceiver> _receiver;
        private readonly FacebookWebhookHandler _handler;

        public FacebookWebhookHandlerTests()
        {
            _receiver = new Mock<IFacebookMessageReceiver>();
            _handler = new FacebookWebhookHandler(_receiver.Object);
        }

        [Fact]
        public async Task HandleTextOnly()
        {
            var messages = new List<Message>();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<List<Message>>()))
                .Callback<List<Message>>(x => messages = x);

            var json = await StubHelper.LoadAsync("facebook_webhook_message_text_only.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));

            Assert.Single(messages);
            Assert.Equal("test", messages[0].Text);
            Assert.Equal("2855384821235961", messages[0].SourceSenderId);
            Assert.Equal("101748628196639", messages[0].SourceRecipientId);
            Assert.Equal(1617196499110, messages[0].Timestamp.ToUnixTimeMilliseconds());
            Assert.Equal("m_1UaARev4rSkv4O4W5G1ZQ-rYLoE1yBbVn2tWcBYuWH1TukwrLeGpRicffHzH8M_DkaVnJ7sP2K6VDfFPB5Kb-g", messages[0].SourceId);
        }

        [Fact]
        public async Task HandleTextWithAttachments()
        {
            var messages = new List<Message>();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<List<Message>>()))
                .Callback<List<Message>>(x => messages = x);
            
            var json = await StubHelper.LoadAsync("facebook_webhook_message_text_with_attachments.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));
            
            Assert.Single(messages);
            Assert.Equal("with text", messages[0].Text);

            var attachments = messages[0].Attachments.ToList();
            
            Assert.Equal(2, attachments.Count);
            Assert.Equal("image", attachments[0].Type);
            Assert.Equal("image", attachments[1].Type);
            Assert.Equal("https://scontent.xx.fbcdn.net/v/t1.15752-9/167048147_271304854573047_1898242262340206840_n.jpg?_nc_cat=110&ccb=1-3&_nc_sid=58c789&_nc_ohc=Xrvd7yh8YNAAX8-njsy&_nc_ad=z-m&_nc_cid=0&_nc_ht=scontent.xx&oh=89621fbba97037cf7192eea926a63a4c&oe=608BB31D", attachments[0].Url);
            Assert.Equal("https://scontent.xx.fbcdn.net/v/t1.15752-9/167048147_271304854573047_1898242262340206840_n.jpg?_nc_cat=110&ccb=1-3&_nc_sid=58c789&_nc_ohc=Xrvd7yh8YNAAX8-njsy&_nc_ad=z-m&_nc_cid=0&_nc_ht=scontent.xx&oh=89621fbba97037cf7192eea926a63a4c&oe=608BB31D", attachments[1].Url);
        }

        [Fact]
        public async Task HandleAttachmentsOnly()
        {
            var messages = new List<Message>();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<List<Message>>()))
                .Callback<List<Message>>(x => messages = x);
            
            var json = await StubHelper.LoadAsync("facebook_webhook_message_attachments.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));
            
            Assert.Single(messages);
            Assert.Null(messages[0].Text);

            var attachments = messages[0].Attachments.ToList();
            
            Assert.Equal(3, attachments.Count);
        }

        [Fact]
        public async Task HandleFileAttachment()
        {
            var messages = new List<Message>();

            _receiver.Setup(x => x.ReceiveMessagesAsync(It.IsAny<List<Message>>()))
                .Callback<List<Message>>(x => messages = x);
            
            var json = await StubHelper.LoadAsync("facebook_webhook_message_file_attachment.json");
            await _handler.HandleAsync(JsonConvert.DeserializeObject<dynamic>(json));
            var attachments = messages[0].Attachments.ToList();
            
            Assert.Equal("file", attachments[0].Type);
        }
    }
}
