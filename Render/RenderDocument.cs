using System;
using System.Collections.Generic;
using System.Text;

namespace SharpReports.Render
{
    public sealed class RenderDocument
    {
        public RenderDocument()
        {
            Root = new RenderNode();
            Root.Name = "#document";
        }

        public RenderNode Root { get; private set; }
    }
}
