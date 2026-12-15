using IKP.Client.FastReport.Models;

namespace IKP.Client.FastReport.Reader.Models;

/// <summary>
/// The result of the reading of a report: its structure and the exported file.
/// </summary>
public sealed class ReportReadResult
{
    /// <summary>
    /// Gets or sets the structure of the report.
    /// </summary>
    public ReportStructureInfo Structure { get; set; } = new();

    /// <summary>
    /// Gets or sets the exported file of the report.
    /// </summary>
    public ReportExportResult Export { get; set; } = new();

    /// <summary>
    /// Gets or sets the warning of the reading, for example the absence of the data of the report.
    /// </summary>
    public string? Warning { get; set; }
}
