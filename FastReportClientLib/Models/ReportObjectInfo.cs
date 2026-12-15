namespace IKP.Client.FastReport.Models
{
    /// <summary>
    /// Describes one object of a report.
    /// </summary>
    public sealed class ReportObjectInfo
    {
        /// <summary>
        /// Gets or sets the name of the object.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key of the object: the page, the band and the name of the object.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the text of the object.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the type of the object.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the object is shown.
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// Gets or sets the width of the object.
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// Gets or sets the height of the object.
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// Gets or sets the position of the object on the left.
        /// </summary>
        public double Left { get; set; }

        /// <summary>
        /// Gets or sets the position of the object on the top.
        /// </summary>
        public double Top { get; set; }
    }
}
