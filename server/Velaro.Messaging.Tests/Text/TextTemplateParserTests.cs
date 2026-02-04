using System.Collections.Generic;
using Velaro.Messaging.Text;
using Xunit;

namespace Velaro.Messaging.Tests.Text
{
    public class TextTemplateParserTests
    {
        [Fact]
        public void ParseBasicContent()
        {
            var parser = new TextTemplateParser(new List<Item>
            {
                new(ItemType.Content, "Hello")
            });

            var nodes = parser.Parse();
            var node = Assert.IsType<ContentNode>(nodes[0]);
            Assert.Equal("Hello", node.Text);
        }

        [Fact]
        public void ParseBasicVariable()
        {
            var parser = new TextTemplateParser(new List<Item>
            {
                new(ItemType.Open),
                new(ItemType.Variable, "name"),
                new(ItemType.Close),
            });

            var nodes = parser.Parse();
            var node = Assert.IsType<VariableNode>(nodes[0]);
            Assert.Equal("name", node.PropName);
        }
    }
}