namespace IKP.Client.FastReport.Editor.Models;

/// <summary>
/// The options of the editor of the reports.
/// </summary>
public sealed class ReportEditorOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether a report may be created from scratch.
    /// The creation is blocked when the client is installed without the rights of the editor.
    /// </summary>
    public bool AllowCreateFromScratch { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the objects of the report may be changed.
    /// </summary>
    public bool AllowObjectEdits { get; set; } = true;
}
