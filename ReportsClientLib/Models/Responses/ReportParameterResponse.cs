namespace IKP.Client.Reports.Models.Responses
{
    /// <summary>
    /// A parameter of a report.
    /// </summary>
    public sealed class ReportParameterResponse
    {
        /// <summary>
        /// Gets or sets the identifier of the parameter.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the report.
        /// </summary>
        public Guid ReportDefinitionId { get; set; }

        /// <summary>
        /// Gets or sets the code of the parameter.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the identifier of the data type of the parameter.
        /// </summary>
        public Guid DataTypeCodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the parameter is required.
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the default value of the parameter.
        /// </summary>
        public string? DefaultValue { get; set; }
    }
}
