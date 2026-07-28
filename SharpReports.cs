using SharpReports.Settings;
using System;
using System.IO;

namespace SharpReports
{
    /// <summary>
    /// Entry point for creating report export operations.
    /// </summary>
    public sealed class SharpReports
    {
        private readonly string _html;
        private readonly ReportSettings _settings;

        private SharpReports(string html)
        {
            if (string.IsNullOrWhiteSpace(html))
                throw new ArgumentException("HTML content cannot be null or empty.", nameof(html));

            _html = html;
            _settings = new ReportSettings();
        }

        /// <summary>
        /// Creates a new report from an HTML string.
        /// </summary>
        /// <param name="html">HTML document to export.</param>
        /// <returns>Report builder.</returns>
        public static ReportBuilder FromHtml(string html)
        {
            return new ReportBuilder(html);
        }

        /// <summary>
        /// Creates a new report from an HTML file.
        /// </summary>
        /// <param name="filePath">Path to HTML file.</param>
        /// <returns>Report builder.</returns>
        public static ReportBuilder FromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("HTML file not found.", filePath);

            return new ReportBuilder(File.ReadAllText(filePath));
        }

        /// <summary>
        /// Creates a new report from a stream.
        /// </summary>
        /// <param name="stream">HTML stream.</param>
        /// <returns>Report builder.</returns>
        public static ReportBuilder FromStream(Stream stream, StreamReader reader)
        {
            if (stream == null)
                throw new ArgumentNullException(nameof(stream));
            return new ReportBuilder(reader.ReadToEnd());
        }
    }
}