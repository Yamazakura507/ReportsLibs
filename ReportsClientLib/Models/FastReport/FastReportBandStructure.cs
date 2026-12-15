namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The description of one band of the template of a report.
/// </summary>
public sealed class FastReportBandStructure
{
    /// <summary>
    /// Gets or sets the name of the band.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of the band.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the objects of the band.
    /// </summary>
    public List<FastReportObjectStructure> Objects { get; set; } = [];
}
