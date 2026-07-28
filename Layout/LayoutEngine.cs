using System;

using SharpReports.Html;
using SharpReports.Render;
using SharpReports.Settings;

namespace SharpReports.Layout
{
    /// <summary>
    /// Calculates the layout of an HTML document.
    /// </summary>
    public sealed class LayoutEngine
    {
        /// <summary>
        /// Builds a render document from an HTML document.
        /// </summary>
        /// <param name="document">HTML document.</param>
        /// <param name="settings">Report settings.</param>
        /// <returns>Render document.</returns>
        public RenderDocument Build(
            HtmlDocument document,
            ReportSettings settings)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            RenderDocument renderDocument = new RenderDocument();

            if (document.Body != null)
            {
                LayoutNode(
                    document.Body,
                    renderDocument.Root,
                    settings);
            }

            return renderDocument;
        }

        private void LayoutNode(
            HtmlNode htmlNode,
            RenderNode parent,
            ReportSettings settings)
        {
            RenderNode renderNode = new RenderNode();

            renderNode.Name = htmlNode.Name;
            renderNode.Text = htmlNode.InnerText;
            renderNode.Style = htmlNode.Style;

            parent.AddChild(renderNode);

            foreach (HtmlNode child in htmlNode.Children)
            {
                LayoutNode(child, renderNode, settings);
            }
        }
    }
}