using System;
using SharpReports.Html;

namespace SharpReports.Css
{
    /// <summary>
    /// Resolves CSS styles for HTML elements.
    /// Version 1 supports inline style attributes only.
    /// </summary>
    public sealed class CssStyleResolver
    {
        /// <summary>
        /// Resolves all styles in the document.
        /// </summary>
        public void Resolve(HtmlDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            if (document.Root == null)
                return;

            ResolveNode(document.Root);
        }

        private void ResolveNode(HtmlNode node)
        {
            if (node == null)
                return;

            string style = node.GetAttribute("style");

            if (!string.IsNullOrWhiteSpace(style))
            {
                ParseInlineStyle(node.Style, style);
            }

            foreach (HtmlNode child in node.Children)
            {
                ResolveNode(child);
            }
        }

        /// <summary>
        /// Parses a CSS style declaration.
        /// Example:
        /// color:red; font-size:12px; text-align:center;
        /// </summary>
        private void ParseInlineStyle(CssStyle css, string style)
        {
            string[] declarations = style.Split(';');

            foreach (string declaration in declarations)
            {
                if (string.IsNullOrWhiteSpace(declaration))
                    continue;

                int index = declaration.IndexOf(':');

                if (index <= 0)
                    continue;

                string property = declaration.Substring(0, index).Trim();
                string value = declaration.Substring(index + 1).Trim();

                if (property.Length == 0)
                    continue;

                css.Set(property, value);
            }
        }
    }
}