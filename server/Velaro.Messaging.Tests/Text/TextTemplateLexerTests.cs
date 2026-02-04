using Velaro.Messaging.Text;
using Xunit;

namespace Velaro.Messaging.Tests.Text
{
    public class TextTemplateLexerTests
    {
        [Fact]
        public void JustText()
        {
            var lexer = new TextTemplateLexer("Hello");
            var items = lexer.Lex();
            Assert.Single(items);
            Assert.Equal(ItemType.Content, items[0].Type);
            Assert.Equal("Hello", items[0].Val);
        }

        [Fact]
        public void BasicTemplate()
        {
            var lexer = new TextTemplateLexer("Hello {{ name }}");
            var items = lexer.Lex();
            Assert.Equal(4, items.Count);
            Assert.Equal(ItemType.Content, items[0].Type);
            Assert.Equal("Hello ", items[0].Val);
            Assert.Equal(ItemType.Open, items[1].Type);
            Assert.Equal(ItemType.Variable, items[2].Type);
            Assert.Equal("name", items[2].Val);
            Assert.Equal(ItemType.Close, items[3].Type);
        }

        [Fact]
        public void InvalidVariable()
        {
            var lexer = new TextTemplateLexer("Hello {{ name asdfasdfasd asdfasdf sasdf }}");
            var items = lexer.Lex();
            Assert.Equal(ItemType.Close, items[3].Type);
        }

        [Fact]
        public void TemplateWithFallback()
        {
            var lexer = new TextTemplateLexer("{{ name | fallback: \"world\" }}");
            var items = lexer.Lex();
            Assert.Equal(7, items.Count);
            Assert.Equal(ItemType.Open, items[0].Type);
            Assert.Equal(ItemType.Variable, items[1].Type);
            Assert.Equal("name", items[1].Val);
            Assert.Equal(ItemType.Pipe, items[2].Type);
            Assert.Equal(ItemType.Fallback, items[3].Type);
            Assert.Equal(ItemType.Colon, items[4].Type);
            Assert.Equal(ItemType.String, items[5].Type);
            Assert.Equal("world", items[5].Val);
            Assert.Equal(ItemType.Close, items[6].Type);
        }

        [Fact]
        public void TemplateWithInvalidFallback()
        {
            var lexer = new TextTemplateLexer("{{ name | fallback: 123 abc");
            var items = lexer.Lex();
            Assert.Equal(ItemType.Colon, items[4].Type);
        }

        [Fact]
        public void TemplateWithInvalidFallbackString()
        {
            var lexer = new TextTemplateLexer("{{ name | fallback: \"world }}");
            var items = lexer.Lex();
            Assert.Equal(ItemType.Colon, items[4].Type);
        }

        [Fact]
        public void TemplateWithInvalidFallbackStringNoClose()
        {
            var lexer = new TextTemplateLexer("{{ name | fallback: \"world");
            var items = lexer.Lex();
            Assert.Equal(ItemType.Colon, items[4].Type);
        }

        [Fact]
        public void HandleMissingOpen()
        {
            var lexer = new TextTemplateLexer("Hello name }}");
            var items = lexer.Lex();
            Assert.Single(items);
            Assert.Equal(ItemType.Content, items[0].Type);
            Assert.Equal("Hello name }}", items[0].Val);
        }

        [Fact]
        public void HandleMissingClose()
        {
            var lexer = new TextTemplateLexer("Hello {{ name");
            var items = lexer.Lex();
            Assert.Equal(2, items.Count);
            Assert.Equal(ItemType.Content, items[0].Type);
            Assert.Equal("Hello ", items[0].Val);
            Assert.Equal(ItemType.Open, items[1].Type);
        }
    }
}
