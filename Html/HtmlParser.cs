using System;
using System.Text;

namespace SharpReports.Html
{
    /// <summary>
    /// Parses HTML into a HtmlDocument.
    /// Version 1 supports report-oriented HTML.
    /// </summary>
    public sealed class HtmlParser
    {
        public HtmlDocument Parse(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                throw new ArgumentNullException(nameof(html));

            HtmlDocument document = new HtmlDocument();

            HtmlNode root = new HtmlNode();
            root.Name = "#document";

            document.Root = root;

            HtmlNode current = root;

            int index = 0;

            while (index < html.Length)
            {
                if (html[index] == '<')
                {
                    // Closing tag
                    if (index + 1 < html.Length &&
                        html[index + 1] == '/')
                    {
                        index += 2;

                        ReadName(html, ref index);

                        SkipUntil(html, ref index, '>');

                        if (current.Parent != null)
                            current = current.Parent;

                        index++;

                        continue;
                    }

                    // Opening tag
                    index++;

                    string tag = ReadName(html, ref index);

                    HtmlNode node = new HtmlNode();
                    node.Name = tag;

                    SkipWhiteSpace(html, ref index);

                    while (index < html.Length &&
                           html[index] != '>' &&
                           html[index] != '/')
                    {
                        string name;
                        string value;

                        ReadAttribute(html,
                                      ref index,
                                      out name,
                                      out value);

                        if (!string.IsNullOrEmpty(name))
                        {
                            node.SetAttribute(name, value);
                        }

                        SkipWhiteSpace(html, ref index);
                    }

                    bool selfClosing = false;

                    if (index < html.Length &&
                        html[index] == '/')
                    {
                        selfClosing = true;
                        index++;
                    }

                    if (index < html.Length &&
                        html[index] == '>')
                    {
                        index++;
                    }

                    current.AddChild(node);

                    if (!selfClosing &&
                        !IsSelfClosing(tag))
                    {
                        current = node;
                    }

                    continue;
                }

                // Text
                StringBuilder sb = new StringBuilder();

                while (index < html.Length &&
                       html[index] != '<')
                {
                    sb.Append(html[index]);
                    index++;
                }

                string text = sb.ToString().Trim();

                if (text.Length > 0)
                {
                    HtmlNode textNode = new HtmlNode();

                    textNode.Name = "#text";
                    textNode.InnerText = text;

                    current.AddChild(textNode);
                }
            }

            return document;
        }

        private static void ReadAttribute(
            string html,
            ref int index,
            out string name,
            out string value)
        {
            name = "";
            value = "";

            SkipWhiteSpace(html, ref index);

            StringBuilder sb = new StringBuilder();

            while (index < html.Length)
            {
                char c = html[index];

                if (c == '=' ||
                    c == '>' ||
                    c == '/' ||
                    char.IsWhiteSpace(c))
                    break;

                sb.Append(c);

                index++;
            }

            name = sb.ToString();

            SkipWhiteSpace(html, ref index);

            if (index >= html.Length ||
                html[index] != '=')
                return;

            index++;

            SkipWhiteSpace(html, ref index);

            if (index >= html.Length)
                return;

            char quote = html[index];

            if (quote == '"' || quote == '\'')
            {
                index++;

                sb.Clear();

                while (index < html.Length &&
                       html[index] != quote)
                {
                    sb.Append(html[index]);
                    index++;
                }

                if (index < html.Length)
                    index++;

                value = sb.ToString();
            }
        }

        private static string ReadName(
            string html,
            ref int index)
        {
            StringBuilder sb = new StringBuilder();

            while (index < html.Length)
            {
                char c = html[index];

                if (char.IsWhiteSpace(c) ||
                    c == '>' ||
                    c == '/')
                    break;

                sb.Append(c);

                index++;
            }

            return sb.ToString().ToLowerInvariant();
        }

        private static void SkipWhiteSpace(
            string html,
            ref int index)
        {
            while (index < html.Length &&
                   char.IsWhiteSpace(html[index]))
            {
                index++;
            }
        }

        private static void SkipUntil(
            string html,
            ref int index,
            char end)
        {
            while (index < html.Length &&
                   html[index] != end)
            {
                index++;
            }
        }

        private static bool IsSelfClosing(string tag)
        {
            switch (tag)
            {
                case "br":
                case "img":
                case "hr":
                case "meta":
                case "link":
                case "input":
                    return true;

                default:
                    return false;
            }
        }
    }
}