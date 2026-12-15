namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The job of the local host of the report engine.
/// </summary>
/// <remarks>
/// The engine of the commercial FastReport requires the desktop framework of Windows, so the
/// client runs it in a separate process. The job and its result are exchanged through the files
/// of JSON.
/// </remarks>
public sealed class FastReportJob
{
    /// <summary>
    /// Gets or sets the operation of the job: the reading, the editing or the creation.
    /// </summary>
    public string Operation { get; set; } = FastReportOperations.Read;

    /// <summary>
    /// Gets or sets the path of the file with the template of the report.
    /// </summary>
    public string TemplatePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the path of the file with the result of the job.
    /// </summary>
    public string ResultPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the directory for the files of the result.
    /// </summary>
    public string OutputDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the format of the preview of the report.
    /// </summary>
    public string Format { get; set; } = FastReportFormats.Pdf;

    /// <summary>
    /// Gets or sets the name of the first page of a report that is created from scratch.
    /// </summary>
    public string PageName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the changes of the objects of the template.
    /// </summary>
    public List<FastReportObjectEdit> Edits { get; set; } = [];
}
