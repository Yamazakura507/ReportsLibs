namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// Contains the operations of the local host of the report engine.
/// </summary>
public static class FastReportOperations
{
    /// <summary>
    /// Reads the template of a report: its structure and the file of the preview.
    /// </summary>
    public const string Read = "read";

    /// <summary>
    /// Applies the changes of the objects of the template of a report.
    /// </summary>
    public const string Edit = "edit";

    /// <summary>
    /// Creates the template of a report from scratch.
    /// </summary>
    public const string Create = "create";

    /// <summary>
    /// Opens the template of a report in the visual designer.
    /// </summary>
    public const string Designer = "designer";
}
