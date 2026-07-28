using SharpReports.Enums;
using SharpReports.Enums.SharpReports.Enums;
using System;

namespace SharpReports.Settings
{
    /// <summary>
    /// Represents the rendering and export settings for a report.
    /// </summary>
    public sealed class ReportSettings
    {
        public ReportSettings()
        {
            PageSize = PageSize.A4;
            Orientation = PageOrientation.Portrait;
            Margin = new Margin(20);

            Dpi = 300;

            Copies = 1;

            GrayScale = false;
            EmbedFonts = true;
            FitToPageWidth = true;
            ShowPageNumbers = false;

            DefaultFontFamily = "Arial";
            DefaultFontSize = 10;
        }

        /// <summary>
        /// Gets or sets the page size.
        /// </summary>
        public PageSize PageSize { get; set; }

        /// <summary>
        /// Gets or sets the page orientation.
        /// </summary>
        public PageOrientation Orientation { get; set; }

        /// <summary>
        /// Gets or sets page margins.
        /// </summary>
        public Margin Margin { get; set; }

        /// <summary>
        /// Gets or sets rendering DPI.
        /// </summary>
        public int Dpi { get; set; }

        /// <summary>
        /// Gets or sets whether output should be grayscale.
        /// </summary>
        public bool GrayScale { get; set; }

        /// <summary>
        /// Gets or sets whether fonts should be embedded.
        /// </summary>
        public bool EmbedFonts { get; set; }

        /// <summary>
        /// Gets or sets whether content should fit page width.
        /// </summary>
        public bool FitToPageWidth { get; set; }

        /// <summary>
        /// Gets or sets whether page numbers should be printed.
        /// </summary>
        public bool ShowPageNumbers { get; set; }

        /// <summary>
        /// Gets or sets number of copies.
        /// </summary>
        public int Copies { get; set; }

        /// <summary>
        /// Gets or sets default font family.
        /// </summary>
        public string DefaultFontFamily { get; set; }

        /// <summary>
        /// Gets or sets default font size.
        /// </summary>
        public float DefaultFontSize { get; set; }

        /// <summary>
        /// Gets or sets document title.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets document author.
        /// </summary>
        public string Author { get; set; }

        /// <summary>
        /// Gets or sets document subject.
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets document keywords.
        /// </summary>
        public string Keywords { get; set; }

        /// <summary>
        /// Copies settings from another instance.
        /// </summary>
        public void CopyFrom(ReportSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            PageSize = settings.PageSize;
            Orientation = settings.Orientation;

            Margin = new Margin(
                settings.Margin.Left,
                settings.Margin.Top,
                settings.Margin.Right,
                settings.Margin.Bottom);

            Dpi = settings.Dpi;
            GrayScale = settings.GrayScale;
            EmbedFonts = settings.EmbedFonts;
            FitToPageWidth = settings.FitToPageWidth;
            ShowPageNumbers = settings.ShowPageNumbers;
            Copies = settings.Copies;

            DefaultFontFamily = settings.DefaultFontFamily;
            DefaultFontSize = settings.DefaultFontSize;

            Title = settings.Title;
            Author = settings.Author;
            Subject = settings.Subject;
            Keywords = settings.Keywords;
        }

        /// <summary>
        /// Creates a deep copy of this instance.
        /// </summary>
        public ReportSettings Clone()
        {
            ReportSettings clone = new ReportSettings();

            clone.CopyFrom(this);

            return clone;
        }
    }
}