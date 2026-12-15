namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The description of one object of the template of a report.
/// </summary>
public sealed class FastReportObjectStructure
{
    /// <summary>
    /// Gets or sets the key of the object: the page, the band and the name of the object.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the object.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the type of the object.
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the text of the object.
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the object is visible.
    /// </summary>
    public bool Visible { get; set; } = true;
}
