using System;
using System.IO;
using System.Threading.Tasks;

using SharpReports.Css;
using SharpReports.Enums;
using SharpReports.Enums.SharpReports.Enums;
using SharpReports.Export;
using SharpReports.Exporters;
using SharpReports.Html;
using SharpReports.Layout;
using SharpReports.Render;
using SharpReports.Settings;

namespace SharpReports
{
    /// <summary>
    /// Provides a fluent API for configuring and exporting reports.
    /// </summary>
    public sealed class ReportBuilder
    {
        private readonly string _html;
        private readonly ReportSettings _settings;

        internal ReportBuilder(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                throw new ArgumentException("HTML cannot be null or empty.", nameof(html));

            _html = html;
            _settings = new ReportSettings();
        }

        /// <summary>
        /// Gets the report settings.
        /// </summary>
        public ReportSettings Settings
        {
            get { return _settings; }
        }

        #region Configuration

        public ReportBuilder WithSettings(ReportSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            _settings.CopyFrom(settings);

            return this;
        }

        public ReportBuilder PageSize(PageSize pageSize)
        {
            _settings.PageSize = pageSize;
            return this;
        }

        public ReportBuilder Portrait()
        {
            _settings.Orientation = PageOrientation.Portrait;
            return this;
        }

        public ReportBuilder Landscape()
        {
            _settings.Orientation = PageOrientation.Landscape;
            return this;
        }

        public ReportBuilder Margin(float all)
        {
            _settings.Margin = new Margin(all);
            return this;
        }

        public ReportBuilder Margin(float left, float top, float right, float bottom)
        {
            _settings.Margin = new Margin(left, top, right, bottom);
            return this;
        }

        #endregion

        #region Export

        public Task<byte[]> ExportAsync(ExportFormat format)
        {
            MemoryStream stream = new MemoryStream();

            return ExportToMemoryAsync(stream, format);
        }

        public async Task ExportAsync(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentException(nameof(fileName));

            ExportFormat format = ExportFormatHelper.FromFileName(fileName);

            using (FileStream stream = File.Create(fileName))
            {
                await ExportAsync(stream, format);
            }
        }

        public async Task ExportAsync(Stream stream, ExportFormat format)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));

            // Parse HTML
            HtmlParser parser = new HtmlParser();
            HtmlDocument document = parser.Parse(_html);

            // Resolve CSS
            CssStyleResolver resolver = new CssStyleResolver();
            resolver.Resolve(document);

            // Layout
            LayoutEngine layout = new LayoutEngine();
            RenderDocument renderDocument =
                layout.Build(document, _settings);

            // Export
            IExporter exporter =
                ExportFactory.Create(format);

            await exporter.ExportAsync(renderDocument, stream, _settings);
        }

        private async Task<byte[]> ExportToMemoryAsync(
            MemoryStream stream,
            ExportFormat format)
        {
            using (stream)
            {
                await ExportAsync(stream, format);

                return stream.ToArray();
            }
        }

        #endregion
    }
}