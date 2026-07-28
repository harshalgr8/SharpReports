using System.Collections.Generic;

namespace SharpReports.Html
{
    /// <summary>
    /// Represents a parsed HTML document.
    /// </summary>
    public sealed class HtmlDocument
    {
        /// <summary>
        /// Initializes a new instance of the HtmlDocument class.
        /// </summary>
        public HtmlDocument()
        {
        }

        /// <summary>
        /// Gets or sets the root document node.
        /// </summary>
        public HtmlNode Root { get; internal set; }

        /// <summary>
        /// Gets the HTML element.
        /// </summary>
        public HtmlNode Html
        {
            get
            {
                return FindFirst("html");
            }
        }

        /// <summary>
        /// Gets the HEAD element.
        /// </summary>
        public HtmlNode Head
        {
            get
            {
                return FindFirst("head");
            }
        }

        /// <summary>
        /// Gets the BODY element.
        /// </summary>
        public HtmlNode Body
        {
            get
            {
                return FindFirst("body");
            }
        }

        /// <summary>
        /// Finds the first element with the specified tag name.
        /// </summary>
        public HtmlNode FindFirst(string tagName)
        {
            if (Root == null)
                return null;

            return Root.FindFirst(tagName);
        }

        /// <summary>
        /// Returns all elements having the specified tag name.
        /// </summary>
        public IEnumerable<HtmlNode> FindAll(string tagName)
        {
            if (Root == null)
                yield break;

            foreach (HtmlNode node in Root.FindAll(tagName))
            {
                yield return node;
            }
        }

        /// <summary>
        /// Returns all nodes in the document.
        /// </summary>
        public IEnumerable<HtmlNode> Descendants()
        {
            if (Root == null)
                yield break;

            foreach (HtmlNode node in Root.Descendants())
            {
                yield return node;
            }
        }

        /// <summary>
        /// Gets the document title from the HEAD section.
        /// </summary>
        public string Title
        {
            get
            {
                HtmlNode title = FindFirst("title");

                if (title == null)
                    return null;

                if (title.FirstChild != null)
                    return title.FirstChild.InnerText;

                return title.InnerText;
            }
        }

        /// <summary>
        /// Returns the HTML representation.
        /// </summary>
        public override string ToString()
        {
            if (Root == null)
                return string.Empty;

            return Root.ToString();
        }
    }
}