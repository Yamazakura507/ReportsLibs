namespace IKP.Client.Reports.Models.Responses
{
    /// <summary>
    /// A version of the template of a report.
    /// </summary>
    public sealed class ReportTemplateVersionResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the version.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the report.
        /// </summary>
        public Guid ReportDefinitionId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the file with the template.
        /// </summary>
        public Guid FileId { get; set; }

        /// <summary>
        /// Gets or sets the number of the version.
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// Gets or sets the checksum of the content of the template.
        /// </summary>
        public string? ContentHash { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the version is published.
        /// </summary>
        public bool IsPublished { get; set; }
    }
}
