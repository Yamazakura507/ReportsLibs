using FastReport;
using IKP.Client.FastReport.Editor.Models;
using IKP.Client.FastReport.Services;
using IKP.Client.FastReport.Models;

namespace IKP.Client.FastReport.Editor.Services;

/// <summary>
/// The editor of the reports: it reads the structure of a template, changes its objects and
/// prepares a new version of the template.
/// </summary>
public sealed class ReportEditorService(FastReportTemplateService templates)
{
    /// <summary>
    /// Reads the structure of a template of a report.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <returns>The structure of the report.</returns>
    public ReportStructureInfo Inspect(byte[] template)
    {
        ArgumentNullException.ThrowIfNull(template);

        Report report = templates.Load(template);

        try
        {
            return templates.Describe(report);
        }
        finally
        {
            report.Dispose();
        }
    }

    /// <summary>
    /// Applies the changes of the objects of a template and prepares a new version of it.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="edits">The changes of the objects.</param>
    /// <param name="options">The options of the editor.</param>
    /// <returns>The content of the new version of the template.</returns>
    /// <exception cref="InvalidOperationException">The changes are blocked by the options.</exception>
    public byte[] ApplyEdits(byte[] template, IEnumerable<ReportObjectEdit> edits, ReportEditorOptions options)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(edits);
        ArgumentNullException.ThrowIfNull(options);

        if (!options.AllowObjectEdits) throw new InvalidOperationException("The changes of the objects of the report are blocked.");

        IReadOnlyDictionary<string, string> dataSources = FastReportTemplateService.ReadDataSources(template);
        Report report = templates.Load(template);

        try
        {
            templates.ApplyEdits(report, edits);

            return templates.Save(report, dataSources);
        }
        finally
        {
            report.Dispose();
        }
    }

    /// <summary>
    /// Creates a report from scratch and prepares its template.
    /// </summary>
    /// <param name="pageName">The name of the first page of the report.</param>
    /// <param name="options">The options of the editor.</param>
    /// <returns>The content of the new template.</returns>
    /// <exception cref="InvalidOperationException">The creation from scratch is blocked.</exception>
    public byte[] CreateFromScratch(string pageName, ReportEditorOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!options.AllowCreateFromScratch) throw new InvalidOperationException("The creation of a report from scratch is blocked.");

        Report report = templates.CreateWithTitle(pageName, pageName);

        try
        {
            return templates.Save(report);
        }
        finally
        {
            report.Dispose();
        }
    }
}
