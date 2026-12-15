namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The structure of the template of a report.
/// </summary>
public sealed class FastReportStructure
{
    /// <summary>
    /// Gets or sets the name of the report.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of the pages of the report.
    /// </summary>
    public int PageCount { get; set; }

    /// <summary>
    /// Gets or sets the number of the objects of the report.
    /// </summary>
    public int ObjectCount { get; set; }

    /// <summary>
    /// Gets or sets the pages of the report.
    /// </summary>
    public List<FastReportPageStructure> Pages { get; set; } = [];
}
