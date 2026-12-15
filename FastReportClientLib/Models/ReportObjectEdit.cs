namespace IKP.Client.FastReport.Models
{
    /// <summary>
    /// One change of an object of a report.
    /// </summary>
    public sealed class ReportObjectEdit
    {
        /// <summary>
        /// Gets or sets the key of the changed object.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the new text of the object.
        /// </summary>
        public string? Text { get; set; }

        /// <summary>
        /// Gets or sets the new state of the visibility of the object.
        /// </summary>
        public bool? Visible { get; set; }
    }
}
