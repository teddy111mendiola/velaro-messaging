using System.Collections.Generic;
using System.Text;

namespace Velaro.Messaging.Text
{
    public class TextTemplate(string templateStr)
    {
        private readonly List<Node> _nodes = Parse(Lex(templateStr));

        public string Render(object data)
        {
            var sb = new StringBuilder();

            foreach (var node in _nodes)
            {
                if (node is ContentNode contentNode)
                {
                    sb.Append(contentNode.Text);
                }

                if (node is VariableNode variableNode)
                {
                    sb.Append(ResolveVariable(variableNode, data));
                }
            }

            return sb.ToString();
        }

        private static string ResolveVariable(VariableNode node, object data)
        {
            var value = data.GetType()?.GetProperty(node.PropName)?.GetValue(data)?.ToString();

            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            return node.Fallback;
        }

        private static List<Item> Lex(string template)
        {
            var lexer = new TextTemplateLexer(template);
            return lexer.Lex();
        }

        private static List<Node> Parse(List<Item> items)
        {
            var parser = new TextTemplateParser(items);
            return parser.Parse();
        }
    }
}
