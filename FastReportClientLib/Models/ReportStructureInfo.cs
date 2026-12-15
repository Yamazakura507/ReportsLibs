namespace IKP.Client.FastReport.Models
{
    /// <summary>
    /// Describes the structure of a report.
    /// </summary>
    public sealed class ReportStructureInfo
    {
        /// <summary>
        /// Gets or sets the name of the report.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the pages of the report.
        /// </summary>
        public IReadOnlyList<ReportPageInfo> Pages { get; set; } = [];

        /// <summary>
        /// Gets or sets the number of the objects of the report.
        /// </summary>
        public int ObjectCount { get; set; }
    }
}
