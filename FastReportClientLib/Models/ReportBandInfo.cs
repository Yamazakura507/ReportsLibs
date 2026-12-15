namespace IKP.Client.FastReport.Models
{
    /// <summary>
    /// Describes one band of a page of a report.
    /// </summary>
    public sealed class ReportBandInfo
    {
        /// <summary>
        /// Gets or sets the name of the band.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the type of the band.
        /// </summary>
        public string Type { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the objects of the band.
        /// </summary>
        public IReadOnlyList<ReportObjectInfo> Objects { get; set; } = [];
    }
}
