namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The result of the job of the local host of the report engine.
/// </summary>
public sealed class FastReportJobResult
{
    /// <summary>
    /// Gets or sets a value indicating whether the job was completed.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the message about the failure of the job.
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// Gets or sets the message about the report that was prepared without the data.
    /// </summary>
    public string? Warning { get; set; }

    /// <summary>
    /// Gets or sets the structure of the report.
    /// </summary>
    public FastReportStructure? Structure { get; set; }

    /// <summary>
    /// Gets or sets the file of the preview of the report.
    /// </summary>
    public FastReportExportFile? Export { get; set; }

    /// <summary>
    /// Gets or sets the path of the file with the new version of the template.
    /// </summary>
    public string? TemplatePath { get; set; }
}
