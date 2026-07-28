using System;

using SharpReports.Enums;

namespace SharpReports.Exporters
{
    /// <summary>
    /// Creates exporters based on the requested format.
    /// </summary>
    internal static class ExportFactory
    {
        public static IExporter Create(ExportFormat format)
        {
            switch (format)
            {
                case ExportFormat.Pdf:
                    return new PdfExporter();

                case ExportFormat.Excel:
                    return new ExcelExporter();

                //case ExportFormat.Word:
                //    return new WordExporter();

                //case ExportFormat.Html:
                //    return new HtmlExporter();

                //case ExportFormat.Text:
                //    return new TextExporter();

                //case ExportFormat.Png:
                //case ExportFormat.Jpeg:
                //case ExportFormat.Bmp:
                //case ExportFormat.Tiff:
                //case ExportFormat.Svg:
                //    return new ImageExporter(format);

                default:
                    throw new NotSupportedException(
                        string.Format("Export format '{0}' is not supported.", format));
            }
        }
    }
}