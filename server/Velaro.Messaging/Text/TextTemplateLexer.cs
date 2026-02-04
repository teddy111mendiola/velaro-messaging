using System.Collections.Generic;
using System.Text;

namespace Velaro.Messaging.Text
{
    public enum ItemType
    {
        // {{
        Open,

        // }}
        Close,

        // any text content outside the bounds of {{ }}
        Content,

        // content inside the bounds of {{ }}
        Variable,

        // |
        Pipe,

        // fallback
        Fallback,

        // :
        Colon,

        // content within ""
        String
    }

    public class Item(ItemType type, string val = null)
    {
        public ItemType Type { get; set; } = type;
        public string Val { get; set; } = val;
    }

    public class TextTemplateLexer(string template)
    {
        private const string Open = "{{";
        private const string Close = "}}";
        private const string Pipe = "|";
        private const string Space = " ";
        private const string Fallback = "fallback";
        private const string Colon = ":";
        private const string DoubleQuote = "\"";

        private int _pos;
        private readonly List<Item> _items = new();

        private delegate State State();


        public List<Item> Lex()
        {
            State state = LexText;

            while (state != null)
            {
                state = state();
            }

            return _items;
        }

        private State LexText()
        {
            var val = new StringBuilder();

            while (_pos < template.Length)
            {
                if (Peek(Open))
                {
                    AddContentItem(val.ToString());
                    _items.Add(new Item(ItemType.Open));
                    _pos += 2;
                    return LexVariable;
                }
                else
                {
                    val.Append(template[_pos]);
                    _pos++;
                }
            }

            if (val.Length > 0)
            {
                AddContentItem(val.ToString());
            }

            return null;
        }

        private State LexVariable()
        {
            var val = new StringBuilder();

            while (_pos < template.Length)
            {
                if (Peek(Space))
                {
                    _pos++;
                    continue;
                }

                if (Peek(Close))
                {
                    AddVariableItem(val.ToString());
                    _items.Add(new Item(ItemType.Close));
                    _pos += 2;
                    return LexText;
                }

                if (Peek(Pipe))
                {
                    AddVariableItem(val.ToString());
                    _items.Add(new Item(ItemType.Pipe));
                    _pos++;
                }
                else if (Peek(Fallback))
                {
                    _items.Add(new Item(ItemType.Fallback));
                    _pos += Fallback.Length;
                    return LexFallback;
                }
                else
                {
                    val.Append(template[_pos]);
                    _pos++;
                }
            }

            return null;
        }

        private State LexFallback()
        {
            while (_pos < template.Length)
            {
                if (Peek(Space))
                {
                    _pos++;
                    continue;
                }

                if (Peek(Colon))
                {
                    _items.Add(new Item(ItemType.Colon));
                    _pos++;
                }
                else if (Peek(DoubleQuote))
                {
                    _pos++;
                    return LexString;
                }
                else
                {
                    _pos++;
                }
            }

            return null;
        }

        private State LexString()
        {
            var str = new StringBuilder();

            while (_pos < template.Length)
            {
                if (Peek(DoubleQuote))
                {
                    _items.Add(new Item(ItemType.String, str.ToString()));
                    _pos++;
                    return LexVariable;
                }
                else
                {
                    str.Append(template[_pos]);
                    _pos++;
                }
            }

            return null;
        }

        private void AddVariableItem(string str)
        {
            var s = RemoveSpaces(str);

            if (s.Length > 0)
            {
                _items.Add(new Item(ItemType.Variable, s));
            }
        }

        private void AddContentItem(string str)
        {
            if (str.Length > 0)
            {
                _items.Add(new Item(ItemType.Content, str));
            }
        }

        private static string RemoveSpaces(string variable)
        {
            return variable.Replace(" ", "");
        }

        private bool Peek(string str)
        {
            return template[_pos..].StartsWith(str);
        }
    }
}
