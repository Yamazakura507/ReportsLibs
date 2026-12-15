namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The description of one page of the template of a report.
/// </summary>
public sealed class FastReportPageStructure
{
    /// <summary>
    /// Gets or sets the name of the page.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the bands of the page.
    /// </summary>
    public List<FastReportBandStructure> Bands { get; set; } = [];
}
