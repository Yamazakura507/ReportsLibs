namespace IKP.Client.Reports.Models.FastReport;

/// <summary>
/// The change of one object of the template of a report.
/// </summary>
public sealed class FastReportObjectEdit
{
    /// <summary>
    /// Gets or sets the key of the object: the page, the band and the name of the object.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the new text of the object. The text is kept when the value is not set.
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the new state of the visibility of the object. The state is kept when the
    /// value is not set.
    /// </summary>
    public bool? Visible { get; set; }
}
