using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Velaro.Messaging.Services;
using Xunit;

namespace Velaro.Messaging.Tests.Services
{
    public class GoogleTranslateServiceTests
    {
        [Fact]
        public async Task Translate()
        {
            var httpClient = new HttpClient();
            var service = new GoogleTranslateService(httpClient);
            var response = await service.TranslateAsync("hello world", "en", "es");
            var translations = response.Data.Translations.ToList();

            Assert.Equal("Hola Mundo", translations[0].TranslatedText);
        }

        [Fact]
        public async Task TranslateMultiple()
        {
            var httpClient = new HttpClient();
            var service = new GoogleTranslateService(httpClient);

            var q = new[]
            {
                "Hello World",
                "Another Message"
            };

            var response = await service.TranslateAsync(q, "en", "es");
            var translations = response.Data.Translations.ToList();

            Assert.Equal("hola mundo", translations[0].TranslatedText.ToLower());
            Assert.Equal("otro mensaje", translations[1].TranslatedText.ToLower());
        }
    }
}
