namespace IKP.Client.FastReport.Models;

/// <summary>
/// The result of the export of a report.
/// </summary>
public sealed class ReportExportResult
{
    /// <summary>
    /// Gets or sets the name of the file of the result.
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the media type of the result.
    /// </summary>
    public string ContentType { get; set; } = "application/octet-stream";

    /// <summary>
    /// Gets or sets the content of the result.
    /// </summary>
    public byte[] Content { get; set; } = [];
}
