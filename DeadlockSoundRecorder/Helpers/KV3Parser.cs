using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace DeadlockSoundRecorder.Helpers
{
    public enum Kv3Type
    {
        Null,
        String,
        Integer,
        Float,
        Boolean,
        Object,
        Array
    }

    public class Kv3Value
    {
        public Kv3Type Type { get; private set; }

        public object Value { get; private set; }

        public Kv3Object ObjectValue
        {
            get { return Value as Kv3Object; }
        }

        public Kv3Array ArrayValue
        {
            get { return Value as Kv3Array; }
        }

        public string StringValue
        {
            get { return Convert.ToString(Value, CultureInfo.InvariantCulture); }
        }

        public Kv3Value(Kv3Type type, object value)
        {
            Type = type;
            Value = value;
        }

        public static Kv3Value Null()
        {
            return new Kv3Value(Kv3Type.Null, null);
        }

        public static Kv3Value String(string value)
        {
            return new Kv3Value(Kv3Type.String, value);
        }

        public static Kv3Value Integer(long value)
        {
            return new Kv3Value(Kv3Type.Integer, value);
        }

        public static Kv3Value Float(double value)
        {
            return new Kv3Value(Kv3Type.Float, value);
        }

        public static Kv3Value Boolean(bool value)
        {
            return new Kv3Value(Kv3Type.Boolean, value);
        }

        public static Kv3Value Object(Kv3Object value)
        {
            return new Kv3Value(Kv3Type.Object, value);
        }

        public static Kv3Value Array(Kv3Array value)
        {
            return new Kv3Value(Kv3Type.Array, value);
        }

        public static Kv3Value From(object value)
        {
            if (value == null)
                return Null();

            if (value is Kv3Value)
                return (Kv3Value)value;

            if (value is string)
                return String((string)value);

            if (value is bool)
                return Boolean((bool)value);

            if (value is byte || value is short ||
                value is int || value is long)
                return Integer(Convert.ToInt64(value));

            if (value is float || value is double || value is decimal)
                return Float(Convert.ToDouble(value));

            if (value is Kv3Object)
                return Object((Kv3Object)value);

            if (value is Kv3Array)
                return Array((Kv3Array)value);

            throw new ArgumentException(
                "Unsupported KV3 value type: " + value.GetType()
            );
        }

        public int AsInt()
        {
            return Convert.ToInt32(Value, CultureInfo.InvariantCulture);
        }

        public float AsFloat()
        {
            return Convert.ToSingle(Value, CultureInfo.InvariantCulture);
        }

        public double AsDouble()
        {
            return Convert.ToDouble(Value, CultureInfo.InvariantCulture);
        }

        public bool AsBool()
        {
            return Convert.ToBoolean(Value, CultureInfo.InvariantCulture);
        }

        public string AsString()
        {
            return Convert.ToString(Value, CultureInfo.InvariantCulture);
        }

        public override string ToString()
        {
            return AsString();
        }
    }

    public class Kv3Object
    {
        private readonly List<KeyValuePair<string, Kv3Value>> entries =
            new List<KeyValuePair<string, Kv3Value>>();

        public int Count
        {
            get { return entries.Count; }
        }

        public Kv3Value this[string key]
        {
            get
            {
                foreach (var entry in entries)
                {
                    if (entry.Key == key)
                        return entry.Value;
                }

                return null;
            }
            set
            {
                for (int i = 0; i < entries.Count; i++)
                {
                    if (entries[i].Key == key)
                    {
                        entries[i] =
                            new KeyValuePair<string, Kv3Value>(
                                key, Kv3Value.From(value)
                            );
                        return;
                    }
                }

                entries.Add(
                    new KeyValuePair<string, Kv3Value>(
                        key, Kv3Value.From(value)
                    )
                );
            }
        }

        public bool ContainsKey(string key)
        {
            foreach (var entry in entries)
            {
                if (entry.Key == key)
                    return true;
            }

            return false;
        }

        public bool Remove(string key)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Key == key)
                {
                    entries.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public IEnumerable<KeyValuePair<string, Kv3Value>> Entries
        {
            get { return entries; }
        }
    }

    public class Kv3Array : List<Kv3Value>
    {
        public void AddValue(object value)
        {
            Add(Kv3Value.From(value));
        }
    }

    public static class KV3Parser
    {
        public const string DefaultHeader =
            "<!-- kv3 encoding:text:version{e21c7f3c-8a33-41c5-9977-a76d3a32aa0d} format:generic:version{7412167c-06e9-4698-aff2-e63eb59037e7} -->";

        public static string ParseHeader(string text)
        {
            if (text == null)
                return DefaultHeader;

            text = text.TrimStart();

            if (text.StartsWith("<!--"))
            {
                int end = text.IndexOf("-->");

                if (end >= 0)
                    return text.Substring(0, end + 3);
            }

            return DefaultHeader;
        }

        public static Kv3Object Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException("KV3 input is empty.");

            string header = ParseHeader(text);

            if (text.TrimStart().StartsWith("<!--"))
            {
                int end = text.IndexOf("-->");

                if (end >= 0)
                    text = text.Substring(end + 3);
            }

            return new Parser(text).ParseDocument();
        }

        public static Kv3Object Load(string filePath)
        {
            return Parse(File.ReadAllText(filePath));
        }

        public static void Save(
            string filePath,
            Kv3Object document,
            string header = null)
        {
            File.WriteAllText(
                filePath,
                Serialize(document, header),
                new UTF8Encoding(false)
            );
        }

        public static string Serialize(
            Kv3Object document,
            string header = null)
        {
            StringBuilder output = new StringBuilder();

            output.AppendLine(header ?? DefaultHeader);

            WriteObject(output, document, 0);

            return output.ToString();
        }

        private static void WriteObject(
            StringBuilder output,
            Kv3Object obj,
            int indent)
        {
            output.AppendLine("{");

            foreach (var entry in obj.Entries)
            {
                WriteIndent(output, indent + 1);
                output.Append(FormatKey(entry.Key));
                output.Append(" = ");

                WriteValue(output, entry.Value, indent + 1);
                output.AppendLine();
            }

            WriteIndent(output, indent);
            output.Append("}");
        }

        private static void WriteArray(
            StringBuilder output,
            Kv3Array array,
            int indent)
        {
            output.AppendLine("[");

            for (int i = 0; i < array.Count; i++)
            {
                WriteIndent(output, indent + 1);
                WriteValue(output, array[i], indent + 1);

                if (array[i].Type == Kv3Type.Object)
                    output.AppendLine(",");
                else
                    output.AppendLine();
            }

            WriteIndent(output, indent);
            output.Append("]");
        }

        private static void WriteValue(
            StringBuilder output,
            Kv3Value value,
            int indent)
        {
            switch (value.Type)
            {
                case Kv3Type.Null:
                    output.Append("null");
                    break;

                case Kv3Type.String:
                    output.Append(Quote(value.AsString()));
                    break;

                case Kv3Type.Integer:
                    output.Append(
                        Convert.ToString(
                            value.Value,
                            CultureInfo.InvariantCulture
                        )
                    );
                    break;

                case Kv3Type.Float:
                    output.Append(
                        Convert.ToString(
                            value.Value,
                            CultureInfo.InvariantCulture
                        )
                    );
                    break;

                case Kv3Type.Boolean:
                    output.Append(value.AsBool() ? "true" : "false");
                    break;

                case Kv3Type.Object:
                    output.AppendLine("{");
                    WriteObjectContents(output, value.ObjectValue, indent + 1);
                    WriteIndent(output, indent);
                    output.Append("}");
                    break;

                case Kv3Type.Array:
                    output.AppendLine("[");
                    WriteArrayContents(output, value.ArrayValue, indent + 1);
                    WriteIndent(output, indent);
                    output.Append("]");
                    break;
            }
        }

        private static void WriteObjectContents(
            StringBuilder output,
            Kv3Object obj,
            int indent)
        {
            foreach (var entry in obj.Entries)
            {
                WriteIndent(output, indent);
                output.Append(FormatKey(entry.Key));
                output.Append(" = ");
                WriteValue(output, entry.Value, indent);
                output.AppendLine();
            }
        }

        private static void WriteArrayContents(
            StringBuilder output,
            Kv3Array array,
            int indent)
        {
            for (int i = 0; i < array.Count; i++)
            {
                WriteIndent(output, indent);
                WriteValue(output, array[i], indent);

                if (array[i].Type == Kv3Type.Object)
                    output.AppendLine(",");
                else
                    output.AppendLine();
            }
        }

        private static string FormatKey(string key)
        {
            if (key.Length > 0)
            {
                bool valid = true;

                foreach (char c in key)
                {
                    if (!char.IsLetterOrDigit(c) &&
                        c != '_' && c != '-')
                    {
                        valid = false;
                        break;
                    }
                }

                if (valid)
                    return key;
            }

            return Quote(key);
        }

        private static string Quote(string value)
        {
            return "\"" +
                value.Replace("\\", "\\\\")
                     .Replace("\"", "\\\"")
                     .Replace("\n", "\\n")
                     .Replace("\r", "\\r")
                     .Replace("\t", "\\t") +
                "\"";
        }

        private static void WriteIndent(
            StringBuilder output,
            int indent)
        {
            output.Append('\t', indent);
        }

        private class Parser
        {
            private readonly List<Token> tokens;
            private int position;

            public Parser(string text)
            {
                tokens = Tokenize(text);
            }

            public Kv3Object ParseDocument()
            {
                Kv3Value root = ParseValue();

                if (root.Type != Kv3Type.Object)
                    throw Error("The KV3 root must be an object.");

                if (position < tokens.Count)
                    throw Error("Unexpected content after root object.");

                return root.ObjectValue;
            }

            private Kv3Value ParseValue()
            {
                Token token = Next();

                if (token.Text == "{")
                    return Kv3Value.Object(ParseObject());

                if (token.Text == "[")
                    return Kv3Value.Array(ParseArray());

                if (token.Type == TokenType.String)
                    return Kv3Value.String(token.Text);

                if (token.Type == TokenType.Number)
                {
                    long integer;

                    if (long.TryParse(
                        token.Text,
                        NumberStyles.Integer,
                        CultureInfo.InvariantCulture,
                        out integer))
                    {
                        return Kv3Value.Integer(integer);
                    }

                    double number;

                    if (double.TryParse(
                        token.Text,
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out number))
                    {
                        return Kv3Value.Float(number);
                    }

                    throw Error("Invalid number: " + token.Text);
                }

                if (token.Type == TokenType.Identifier)
                {
                    if (token.Text == "true")
                        return Kv3Value.Boolean(true);

                    if (token.Text == "false")
                        return Kv3Value.Boolean(false);

                    if (token.Text == "null")
                        return Kv3Value.Null();

                    return Kv3Value.String(token.Text);
                }

                throw Error("Unexpected token: " + token.Text);
            }

            private Kv3Object ParseObject()
            {
                Kv3Object obj = new Kv3Object();

                while (!Match("}"))
                {
                    Token key = Next();

                    if (key.Type != TokenType.Identifier &&
                        key.Type != TokenType.String)
                    {
                        throw Error("Expected an object key.");
                    }

                    Expect("=");

                    obj[key.Text] = ParseValue();

                    Match(",");
                }

                return obj;
            }

            private Kv3Array ParseArray()
            {
                Kv3Array array = new Kv3Array();

                while (!Match("]"))
                {
                    array.Add(ParseValue());

                    Match(",");
                }

                return array;
            }

            private bool Match(string text)
            {
                if (position < tokens.Count &&
                    tokens[position].Text == text)
                {
                    position++;
                    return true;
                }

                return false;
            }

            private void Expect(string text)
            {
                if (!Match(text))
                    throw Error("Expected '" + text + "'.");
            }

            private Token Next()
            {
                if (position >= tokens.Count)
                    throw Error("Unexpected end of file.");

                return tokens[position++];
            }

            private FormatException Error(string message)
            {
                return new FormatException(
                    message + " Token position: " + position
                );
            }

            private static List<Token> Tokenize(string text)
            {
                List<Token> result = new List<Token>();

                int i = 0;

                while (i < text.Length)
                {
                    char c = text[i];

                    if (char.IsWhiteSpace(c))
                    {
                        i++;
                        continue;
                    }

                    // Line comments.
                    if (c == '/' && i + 1 < text.Length &&
                        text[i + 1] == '/')
                    {
                        i += 2;

                        while (i < text.Length && text[i] != '\n')
                            i++;

                        continue;
                    }

                    // Block comments.
                    if (c == '/' && i + 1 < text.Length &&
                        text[i + 1] == '*')
                    {
                        i += 2;

                        while (i + 1 < text.Length &&
                            !(text[i] == '*' && text[i + 1] == '/'))
                        {
                            i++;
                        }

                        if (i + 1 >= text.Length)
                            throw new FormatException(
                                "Unterminated block comment."
                            );

                        i += 2;
                        continue;
                    }

                    // Strings.
                    if (c == '"')
                    {
                        i++;

                        StringBuilder value = new StringBuilder();

                        bool closed = false;

                        while (i < text.Length)
                        {
                            c = text[i++];

                            if (c == '"')
                            {
                                closed = true;
                                break;
                            }

                            if (c == '\\')
                            {
                                if (i >= text.Length)
                                    throw new FormatException(
                                        "Invalid string escape."
                                    );

                                char escaped = text[i++];

                                switch (escaped)
                                {
                                    case 'n': value.Append('\n'); break;
                                    case 'r': value.Append('\r'); break;
                                    case 't': value.Append('\t'); break;
                                    case '\\': value.Append('\\'); break;
                                    case '"': value.Append('"'); break;
                                    default:
                                        throw new FormatException(
                                            "Unsupported escape: \\" + escaped
                                        );
                                }
                            }
                            else
                            {
                                value.Append(c);
                            }
                        }

                        if (!closed)
                            throw new FormatException(
                                "Unterminated string."
                            );

                        result.Add(new Token(
                            TokenType.String,
                            value.ToString()
                        ));

                        continue;
                    }

                    // Structural characters.
                    if (c == '{' || c == '}' ||
                        c == '[' || c == ']' ||
                        c == '=' || c == ',')
                    {
                        result.Add(new Token(
                            TokenType.Symbol,
                            c.ToString()
                        ));

                        i++;
                        continue;
                    }

                    // Identifiers and numbers.
                    int start = i;

                    while (i < text.Length &&
                        !char.IsWhiteSpace(text[i]) &&
                        "{}[]=,\"".IndexOf(text[i]) < 0)
                    {
                        if (text[i] == '/' && i + 1 < text.Length &&
                            (text[i + 1] == '/' || text[i + 1] == '*'))
                            break;

                        i++;
                    }

                    if (start == i)
                        throw new FormatException(
                            "Unexpected character: " + text[i]
                        );

                    string word = text.Substring(start, i - start);

                    double ignored;

                    TokenType type =
                        double.TryParse(
                            word,
                            NumberStyles.Float,
                            CultureInfo.InvariantCulture,
                            out ignored)
                        ? TokenType.Number
                        : TokenType.Identifier;

                    result.Add(new Token(type, word));
                }

                return result;
            }
        }

        private enum TokenType
        {
            Identifier,
            String,
            Number,
            Symbol
        }

        private class Token
        {
            public TokenType Type;
            public string Text;

            public Token(TokenType type, string text)
            {
                Type = type;
                Text = text;
            }
        }
    }
}