using System.IO;
using System.Threading.Tasks;

using SharpReports.Render;
using SharpReports.Settings;

namespace SharpReports.Exporters
{
    /// <summary>
    /// Defines a contract for exporting a rendered document.
    /// </summary>
    public interface IExporter
    {
        /// <summary>
        /// Exports the rendered document to the specified stream.
        /// </summary>
        /// <param name="document">Render document.</param>
        /// <param name="stream">Destination stream.</param>
        /// <param name="settings">Report settings.</param>
        Task ExportAsync(
            RenderDocument document,
            Stream stream,
            ReportSettings settings);
    }
}