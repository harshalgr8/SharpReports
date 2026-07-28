using System;
using System.IO;

using SharpReports.Enums;

namespace SharpReports.Export
{
    /// <summary>
    /// Provides helper methods for working with export formats.
    /// </summary>
    internal static class ExportFormatHelper
    {
        /// <summary>
        /// Returns the export format based on the file extension.
        /// </summary>
        public static ExportFormat FromFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                throw new ArgumentNullException(nameof(fileName));

            string extension = Path.GetExtension(fileName);

            if (string.IsNullOrWhiteSpace(extension))
                throw new NotSupportedException("File extension is missing.");

            switch (extension.ToLowerInvariant())
            {
                case ".pdf":
                    return ExportFormat.Pdf;

                case ".xlsx":
                    return ExportFormat.Excel;

                case ".docx":
                    return ExportFormat.Word;

                case ".odt":
                    return ExportFormat.OpenDocumentText;

                case ".ods":
                    return ExportFormat.OpenDocumentSpreadsheet;

                case ".png":
                    return ExportFormat.Png;

                case ".jpg":
                case ".jpeg":
                    return ExportFormat.Jpeg;

                case ".bmp":
                    return ExportFormat.Bmp;

                case ".tif":
                case ".tiff":
                    return ExportFormat.Tiff;

                case ".svg":
                    return ExportFormat.Svg;

                case ".txt":
                    return ExportFormat.Text;

                case ".html":
                case ".htm":
                    return ExportFormat.Html;

                default:
                    throw new NotSupportedException(
                        string.Format("Unsupported file extension '{0}'.", extension));
            }
        }

        /// <summary>
        /// Returns the default file extension for an export format.
        /// </summary>
        public static string GetExtension(ExportFormat format)
        {
            switch (format)
            {
                case ExportFormat.Pdf:
                    return ".pdf";

                case ExportFormat.Excel:
                    return ".xlsx";

                case ExportFormat.Word:
                    return ".docx";

                case ExportFormat.OpenDocumentText:
                    return ".odt";

                case ExportFormat.OpenDocumentSpreadsheet:
                    return ".ods";

                case ExportFormat.Png:
                    return ".png";

                case ExportFormat.Jpeg:
                    return ".jpg";

                case ExportFormat.Bmp:
                    return ".bmp";

                case ExportFormat.Tiff:
                    return ".tiff";

                case ExportFormat.Svg:
                    return ".svg";

                case ExportFormat.Text:
                    return ".txt";

                case ExportFormat.Html:
                    return ".html";

                default:
                    throw new NotSupportedException(
                        string.Format("Unsupported export format '{0}'.", format));
            }
        }

        /// <summary>
        /// Returns true if the format is an image format.
        /// </summary>
        public static bool IsImageFormat(ExportFormat format)
        {
            switch (format)
            {
                case ExportFormat.Png:
                case ExportFormat.Jpeg:
                case ExportFormat.Bmp:
                case ExportFormat.Tiff:
                case ExportFormat.Svg:
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Returns true if the format is document-based.
        /// </summary>
        public static bool IsDocumentFormat(ExportFormat format)
        {
            return !IsImageFormat(format);
        }
    }
}