namespace IKP.Client.Reports.Models.Responses
{
    /// <summary>
    /// The record of one execution of a report.
    /// </summary>
    public sealed class ReportExecutionResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the execution.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the report.
        /// </summary>
        public Guid ReportDefinitionId { get; set; }

        /// <summary>
        /// Gets or sets the code of the status of the execution.
        /// </summary>
        public string StatusCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the file with the result.
        /// </summary>
        public string? OutputFileId { get; set; }

        /// <summary>
        /// Gets or sets the media type of the result.
        /// </summary>
        public string? OutputContentType { get; set; }

        /// <summary>
        /// Gets or sets the message of the failure of the execution.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the format of the result.
        /// </summary>
        public string? Format { get; set; }
    }
}
