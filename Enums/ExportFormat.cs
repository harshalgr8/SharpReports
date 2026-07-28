namespace SharpReports.Enums
{
    /// <summary>
    /// Supported export formats.
    /// </summary>
    public enum ExportFormat
    {
        /// <summary>
        /// Portable Document Format (.pdf)
        /// </summary>
        Pdf = 1,

        /// <summary>
        /// Microsoft Excel Workbook (.xlsx)
        /// </summary>
        Excel,

        /// <summary>
        /// Microsoft Word Document (.docx)
        /// </summary>
        Word,

        /// <summary>
        /// OpenDocument Text (.odt)
        /// </summary>
        OpenDocumentText,

        /// <summary>
        /// OpenDocument Spreadsheet (.ods)
        /// </summary>
        OpenDocumentSpreadsheet,

        /// <summary>
        /// Portable Network Graphics (.png)
        /// </summary>
        Png,

        /// <summary>
        /// JPEG Image (.jpg/.jpeg)
        /// </summary>
        Jpeg,

        /// <summary>
        /// Bitmap Image (.bmp)
        /// </summary>
        Bmp,

        /// <summary>
        /// Tagged Image File Format (.tiff)
        /// </summary>
        Tiff,

        /// <summary>
        /// Scalable Vector Graphics (.svg)
        /// </summary>
        Svg,

        /// <summary>
        /// Plain Text (.txt)
        /// </summary>
        Text,

        /// <summary>
        /// HyperText Markup Language (.html)
        /// </summary>
        Html
    }
}