using Velaro.Messaging.Text;
using Xunit;

namespace Velaro.Messaging.Tests.Text
{
    public class TextTemplateTests
    {
        [Fact]
        public void PlainContent()
        {
            var template = new TextTemplate("Hello World");
            var result = template.Render(new { });
            Assert.Equal("Hello World", result);
        }

        [Fact]
        public void PlainContentWithVariable()
        {
            var template = new TextTemplate("Hi {{ firstName }} {{ lastName }}, how are you?");
            var result = template.Render(new { firstName = "Ron", lastName = "Burgundy" });
            Assert.Equal("Hi Ron Burgundy, how are you?", result);
        }

        [Fact]
        public void PlainContentWithFallback()
        {
            var template = new TextTemplate("Hi {{ firstName | fallback: \"there\" }}, how are you?");
            var result = template.Render(new { firstName = "" });
            Assert.Equal("Hi there, how are you?", result);
        }

        [Fact]
        public void PlainContentWithFallbackNoSpaces()
        {
            var template = new TextTemplate("Hi {{firstName|fallback:\"there\"}}, how are you?");
            var result = template.Render(new { firstName = "" });
            Assert.Equal("Hi there, how are you?", result);
        }

        [Fact]
        public void PlainContentWithFallbackTooManySpaces()
        {
            var template = new TextTemplate("Hi {{  firstName   |    fallback:       \"there\"   }}, how are you?");
            var result = template.Render(new { firstName = "" });
            Assert.Equal("Hi there, how are you?", result);
        }
    }
}
