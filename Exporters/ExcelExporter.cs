using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

using SharpReports.Render;
using SharpReports.Settings;

namespace SharpReports.Exporters
{
    /// <summary>
    /// Exports a render document to Excel.
    /// </summary>
    internal sealed class ExcelExporter : IExporter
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
            // Replace with real XLSX writer.

            string text =
@"SharpReports Excel Exporter

This is a placeholder implementation.

The Excel rendering engine has not been implemented yet.";

            byte[] bytes = Encoding.UTF8.GetBytes(text);

            await stream.WriteAsync(bytes, 0, bytes.Length);
        }
    }
}