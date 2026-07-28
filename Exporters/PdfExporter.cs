using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using SharpReports.Render;
using SharpReports.Settings;

namespace SharpReports.Exporters
{
    /// <summary>
    /// Exports a render document to PDF.
    /// </summary>
    internal sealed class PdfExporter : IExporter
    {
        public async Task ExportAsync(
            RenderDocument document,
            Stream stream,
            ReportSettings settings)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            // TODO:
            // Replace with real PDF writer.
            // This is only a placeholder so the pipeline is functional.

            string text =
@"SharpReports PDF Exporter

This is a placeholder implementation.

The PDF rendering engine has not been implemented yet.";

            byte[] bytes = Encoding.UTF8.GetBytes(text);

            await stream.WriteAsync(bytes, 0, bytes.Length);
        }
    }
}