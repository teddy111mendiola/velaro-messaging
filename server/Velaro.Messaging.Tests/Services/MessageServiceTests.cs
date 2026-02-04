using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Services;
using Xunit;

namespace Velaro.Messaging.Tests.Services
{
    public class MessageServiceTests
    {
        private readonly MessagingContext _context;
        private readonly Mock<IGoogleTranslateService> _googleTranslateService;
        private readonly MessageService _messageService;

        public MessageServiceTests()
        {
            _context = CreateTestDbContext();
            _googleTranslateService = new Mock<IGoogleTranslateService>();
            _messageService = new MessageService(_context, _googleTranslateService.Object);
        }
        
        [Fact]
        public async Task GetTranslatedMessagesEmpty()
        {
            var messages = await _messageService.GetTranslatedMessagesAsync(
                siteId: 1,
                conversationBaseId: 1,
                language: "en"
            );

            Assert.Empty(messages);
        }

        //TODO: Fix test after Tenant refactor is complete
        // [Fact]
        // public async Task GetSingleTranslatedMessage()
        // {
        //     var tenant = new Tenant { CompanyName = "test" };
        //     var contact = new Contact { Tenant = tenant };
        //
        //     var conversation = new Conversation
        //     {
        //         Tenant = tenant,
        //         Contact = contact
        //     };
        //
        //     var message = new Message
        //     {
        //         Tenant = tenant,
        //         Conversation = conversation,
        //         Language = "en",
        //         Text = "ENGLISH",
        //         Type = "contact",
        //         Translations = new List<MessageTranslation>
        //         {
        //             new()
        //             {
        //                 Tenant = tenant,
        //                 Conversation = conversation,
        //                 Language = "es",
        //                 Text = "SPANISH"
        //             }
        //         }
        //     };
        //
        //     _context.Messages.Add(message);
        //
        //     await _context.SaveChangesAsync();
        //
        //     var messages = await _messageService.GetTranslatedMessagesAsync(
        //         siteId: 1,
        //         conversationBaseId: 1,
        //         language: "es"
        //     );
        //
        //     var translatedMessage = messages.First();
        //
        //     Assert.Equal("SPANISH", translatedMessage.Text);
        // }

        //TODO: Fix test after Tenant refactor is complete
        //[Fact]
        // public async Task AddTranslations()
        // {
        //     var tenant = new Tenant { CompanyName = "test" };
        //     var contact = new Contact { Tenant = tenant };
        //
        //     var conversation = new Conversation
        //     {
        //         Tenant = tenant,
        //         Contact = contact
        //     };
        //
        //     _googleTranslateService
        //         .Setup(x => x.TranslateAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<string>(), It.IsAny<string>()))
        //         .ReturnsAsync(new GoogleTranslateResponse
        //         {
        //             Data = new GoogleTranslateData
        //             {
        //                 Translations = new List<GoogleTranslation>
        //                 {
        //                     new() { TranslatedText = "SPANISH1" },
        //                     new() { TranslatedText = "SPANISH2" },
        //                 }
        //             }
        //         });
        //
        //     _context.Messages.AddRange(new List<Message>
        //     {
        //         new()
        //         {
        //             Tenant = tenant,
        //             Conversation = conversation,
        //             Language = "en",
        //             Text = "ENGLISH1",
        //         },
        //         new()
        //         {
        //             Tenant = tenant,
        //             Conversation = conversation,
        //             Language = "en",
        //             Text = "ENGLISH2",
        //         },
        //     });
        //
        //     await _context.SaveChangesAsync();
        //
        //     await _messageService.AddTranslationsAsync(
        //         siteId: 1,
        //         conversationBaseId: 1,
        //         language: "es"
        //     );
        //     
        //     var messages = await _messageService.GetTranslatedMessagesAsync(
        //         siteId: 1,
        //         conversationBaseId: 1,
        //         language: "es"
        //     );
        //
        //     var translatedMessages = messages.ToList();
        //
        //     Assert.Equal("SPANISH1", translatedMessages[0].Text);
        //     Assert.Equal("SPANISH2", translatedMessages[1].Text);
        // }

        private MessagingContext CreateTestDbContext()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<MessagingContext>().UseSqlite(connection).Options;
            var context = new MessagingContext(options);

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

            return context;
        }
    }
}