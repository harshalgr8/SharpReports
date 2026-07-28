using SharpReports.Css;
using System;
using System.Collections.Generic;
using System.Text;

namespace SharpReports.Render
{
    public sealed class RenderNode
    {
        public RenderNode()
        {
            Children = new List<RenderNode>();
        }

        public string Name { get; set; }

        public string Text { get; set; }

        public CssStyle Style { get; set; }

        public IList<RenderNode> Children { get; private set; }

        public float X { get; set; }

        public float Y { get; set; }

        public float Width { get; set; }

        public float Height { get; set; }

        public void AddChild(RenderNode child)
        {
            if (child == null)
                throw new ArgumentNullException(nameof(child));

            Children.Add(child);
        }
    }
}
