namespace IKP.Client.FastReport.Models
{
    /// <summary>
    /// Describes one page of a report.
    /// </summary>
    public sealed class ReportPageInfo
    {
        /// <summary>
        /// Gets or sets the name of the page.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the bands of the page.
        /// </summary>
        public IReadOnlyList<ReportBandInfo> Bands { get; set; } = [];
    }
}
