namespace IKP.Client.Reports.Models.Requests
{
    /// <summary>
    /// A request that registers a file as a new version of the template of a report.
    /// </summary>
    public sealed class CreateReportTemplateVersionRequest
    {
        /// <summary>
        /// Gets or sets the identifier of the uploaded file.
        /// </summary>
        public Guid FileId { get; set; }

        /// <summary>
        /// Gets or sets the checksum of the content of the file.
        /// </summary>
        public string? ContentHash { get; set; }

        /// <summary>
        /// Gets or sets the size of the file.
        /// </summary>
        public long? Size { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the version is published.
        /// </summary>
        public bool IsPublished { get; set; }
    }
}
