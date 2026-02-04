using System;
using System.Collections.Generic;

namespace Velaro.Messaging.Text
{
    public class Node
    {
    }

    public class ContentNode : Node
    {
        public string Text { get; set; }
    }

    public class VariableNode : Node
    {
        public string PropName { get; set; }
        public string Fallback { get; set; }
    }

    public class TextTemplateParser(List<Item> items)
    {
        private int _pos = -1;

        public List<Node> Parse()
        {
            var nodes = new List<Node>();

            while (_pos < items.Count)
            {
                var item = GetNext();

                if (item == null)
                {
                    break;
                }

                if (item.Type == ItemType.Content)
                {
                    nodes.Add(new ContentNode {Text = item.Val});
                }

                if (item.Type == ItemType.Open)
                {
                    nodes.Add(ParseVariable());
                }
            }

            return nodes;
        }

        private Item GetNext()
        {
            _pos++;
            return _pos >= items.Count ? null : items[_pos];
        }

        private Node ParseVariable()
        {
            var variable = GetNext();

            if (variable.Type != ItemType.Variable)
            {
                throw new Exception("Expected variable");
            }

            var node = new VariableNode
            {
                PropName = variable.Val
            };

            // pipe
            var pipe = SafeGet(_pos + 1, ItemType.Pipe);

            // if we found a pipe, parse out the fallback value.

            if (pipe == null)
            {
                return node;
            }

            // fallback
            var fallback = SafeGet(_pos + 2, ItemType.Fallback);

            if (fallback == null)
            {
                throw new Exception("Expected fallback");
            }

            // colon
            var colon = SafeGet(_pos + 3, ItemType.Colon);

            if (colon == null)
            {
                throw new Exception("Expected colon after fallback");
            }

            // string
            var str = SafeGet(_pos + 4, ItemType.String);

            if (str == null)
            {
                throw new Exception("Expected string after fallback:");
            }

            node.Fallback = str.Val;

            return node;
        }

        private Item SafeGet(int index, ItemType type)
        {
            if (index >= items.Count)
            {
                return null;
            }

            var item = items[index];

            if (item.Type != type)
            {
                return null;
            }

            return item;
        }
    }
}
