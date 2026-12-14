namespace IKP.Client.Reports.Models.Requests
{
    /// <summary>
    /// A request of the generation of a report.
    /// </summary>
    public sealed class GenerateReportRequest
    {
        /// <summary>
        /// Gets or sets the identifier of the report.
        /// </summary>
        public Guid ReportDefinitionId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the version of the template.
        /// </summary>
        public Guid? TemplateVersionId { get; set; }

        /// <summary>
        /// Gets or sets the requested format of the result.
        /// </summary>
        public string? Format { get; set; }

        /// <summary>
        /// Gets or sets the values of the parameters of the report.
        /// </summary>
        public Dictionary<string, string?> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
