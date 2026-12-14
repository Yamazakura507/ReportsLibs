namespace IKP.Client.Reports.Models.Responses
{
    /// <summary>
    /// The definition of a report of the server.
    /// </summary>
    public sealed class ReportDefinitionResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the report.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the code of the report.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the key of the name of the report.
        /// </summary>
        public string NameKey { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the category of the report.
        /// </summary>
        public Guid CategoryId { get; set; }
    }
}
