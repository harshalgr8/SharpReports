using System;
using System.Collections.Generic;
using SharpReports.Css;

namespace SharpReports.Html
{
    /// <summary>
    /// Represents a node in an HTML document.
    /// </summary>
    public sealed class HtmlNode
    {
        /// <summary>
        /// Initializes a new instance of HtmlNode.
        /// </summary>
        public HtmlNode()
        {
            Children = new List<HtmlNode>();

            Attributes = new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);

            Style = new CssStyle();
        }

        /// <summary>
        /// Gets or sets the tag name.
        /// Examples: html, body, div, table, tr, td, #text
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the parent node.
        /// </summary>
        public HtmlNode Parent { get; internal set; }

        /// <summary>
        /// Gets the child nodes.
        /// </summary>
        public IList<HtmlNode> Children { get; private set; }

        /// <summary>
        /// Gets the HTML attributes.
        /// </summary>
        public IDictionary<string, string> Attributes { get; private set; }

        /// <summary>
        /// Gets the computed CSS style.
        /// </summary>
        public CssStyle Style { get; private set; }

        /// <summary>
        /// Gets or sets the text for text nodes.
        /// </summary>
        public string InnerText { get; set; }

        /// <summary>
        /// Gets whether this node is a text node.
        /// </summary>
        public bool IsTextNode
        {
            get
            {
                return string.Equals(Name, "#text", StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Gets whether this node is the document node.
        /// </summary>
        public bool IsDocumentNode
        {
            get
            {
                return string.Equals(Name, "#document", StringComparison.OrdinalIgnoreCase);
            }
        }

        /// <summary>
        /// Gets whether the node has child nodes.
        /// </summary>
        public bool HasChildren
        {
            get
            {
                return Children.Count > 0;
            }
        }

        /// <summary>
        /// Gets the first child.
        /// </summary>
        public HtmlNode FirstChild
        {
            get
            {
                if (Children.Count == 0)
                    return null;

                return Children[0];
            }
        }

        /// <summary>
        /// Gets the last child.
        /// </summary>
        public HtmlNode LastChild
        {
            get
            {
                if (Children.Count == 0)
                    return null;

                return Children[Children.Count - 1];
            }
        }

        /// <summary>
        /// Adds a child node.
        /// </summary>
        public void AddChild(HtmlNode child)
        {
            if (child == null)
                throw new ArgumentNullException(nameof(child));

            child.Parent = this;

            Children.Add(child);
        }

        /// <summary>
        /// Removes a child node.
        /// </summary>
        public bool RemoveChild(HtmlNode child)
        {
            if (child == null)
                return false;

            child.Parent = null;

            return Children.Remove(child);
        }

        /// <summary>
        /// Sets an attribute.
        /// </summary>
        public void SetAttribute(string name, string value)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(nameof(name));

            Attributes[name] = value;
        }

        /// <summary>
        /// Gets an attribute value.
        /// </summary>
        public string GetAttribute(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            string value;

            if (Attributes.TryGetValue(name, out value))
                return value;

            return null;
        }

        /// <summary>
        /// Returns true if the attribute exists.
        /// </summary>
        public bool HasAttribute(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            return Attributes.ContainsKey(name);
        }

        /// <summary>
        /// Removes an attribute.
        /// </summary>
        public bool RemoveAttribute(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            return Attributes.Remove(name);
        }

        /// <summary>
        /// Finds the first descendant with the specified tag.
        /// </summary>
        public HtmlNode FindFirst(string tagName)
        {
            if (string.Equals(Name, tagName, StringComparison.OrdinalIgnoreCase))
                return this;

            foreach (HtmlNode child in Children)
            {
                HtmlNode node = child.FindFirst(tagName);

                if (node != null)
                    return node;
            }

            return null;
        }

        /// <summary>
        /// Finds all descendants with the specified tag.
        /// </summary>
        public IEnumerable<HtmlNode> FindAll(string tagName)
        {
            if (string.Equals(Name, tagName, StringComparison.OrdinalIgnoreCase))
                yield return this;

            foreach (HtmlNode child in Children)
            {
                foreach (HtmlNode node in child.FindAll(tagName))
                    yield return node;
            }
        }

        /// <summary>
        /// Enumerates this node and all descendants.
        /// </summary>
        public IEnumerable<HtmlNode> Descendants()
        {
            yield return this;

            foreach (HtmlNode child in Children)
            {
                foreach (HtmlNode node in child.Descendants())
                    yield return node;
            }
        }

        /// <summary>
        /// Gets the previous sibling.
        /// </summary>
        public HtmlNode PreviousSibling
        {
            get
            {
                if (Parent == null)
                    return null;

                int index = Parent.Children.IndexOf(this);

                if (index <= 0)
                    return null;

                return Parent.Children[index - 1];
            }
        }

        /// <summary>
        /// Gets the next sibling.
        /// </summary>
        public HtmlNode NextSibling
        {
            get
            {
                if (Parent == null)
                    return null;

                int index = Parent.Children.IndexOf(this);

                if (index < 0 || index >= Parent.Children.Count - 1)
                    return null;

                return Parent.Children[index + 1];
            }
        }

        /// <summary>
        /// Returns the HTML tag or text.
        /// </summary>
        public override string ToString()
        {
            if (IsTextNode)
                return InnerText ?? string.Empty;

            return "<" + Name + ">";
        }
    }
}