using FastReport;
using IKP.Client.FastReport.Models;
using IKP.Client.FastReport.Services;
using IKP.Client.FastReport.Reader.Models;
using IKP.Client.FastReport.Enums;

namespace IKP.Client.FastReport.Reader.Services;

/// <summary>
/// The reader of the reports: it opens the template of a report, describes its structure and
/// prepares the file of the preview.
/// </summary>
/// <remarks>
/// The data of the reports are kept on the server, so the local reading shows the layout of the
/// template. The data-filled document is formed by the server with the same template.
/// </remarks>
public sealed class ReportReaderService(FastReportTemplateService templates, FastReportExportService exports)
{
    /// <summary>
    /// Reads a report and prepares the file of the preview.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="format">The format of the preview.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The structure of the report and the exported file.</returns>
    public Task<ReportReadResult> ReadAsync(byte[] template, ReportExportFormat format, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Report report = templates.Load(template);

        try
        {
            ReportStructureInfo structure = templates.Describe(report);

            string? warning = null;

            try
            {
                report.Prepare();
            }
            catch (Exception exception)
            {
                warning = $"Отчёт подготовлен без данных: {exception.Message}";
            }

            ReportExportResult export = exports.Export(report, format);

            return Task.FromResult(new ReportReadResult
            {
                Structure = structure,
                Export = export,
                Warning = warning
            });
        }
        finally
        {
            report.Dispose();
        }
    }

    /// <summary>
    /// Exports a report into the requested format without describing its structure.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="format">The format of the result.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The exported file.</returns>
    public Task<ReportExportResult> ExportAsync(byte[] template, ReportExportFormat format, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        Report report = templates.Load(template);

        try
        {
            return Task.FromResult(exports.Export(report, format));
        }
        finally
        {
            report.Dispose();
        }
    }
}
