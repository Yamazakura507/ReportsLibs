using FastReport;
using FastReport.Export.Image;
using FastReport.Export.Pdf;
using FastReport.Export.Text;
using IKP.Client.FastReport.Enums;
using IKP.Client.FastReport.Models;

namespace IKP.Client.FastReport.Services;

/// <summary>
/// The export of the prepared reports into the files of the preview.
/// </summary>
public sealed class FastReportExportService
{
    /// <summary>
    /// Exports a report into the requested format.
    /// </summary>
    /// <param name="report">The exported report.</param>
    /// <param name="format">The format of the result.</param>
    /// <returns>The content of the result.</returns>
    /// <exception cref="InvalidOperationException">The format is not supported.</exception>
    public ReportExportResult Export(Report report, ReportExportFormat format)
    {
        ArgumentNullException.ThrowIfNull(report);

        using MemoryStream target = new();

        switch (format)
        {
            case ReportExportFormat.Pdf:
                report.Export(new PDFExport(), target);

                return new ReportExportResult
                {
                    FileName = $"{SafeName(report)}.pdf",
                    ContentType = "application/pdf",
                    Content = target.ToArray()
                };
            case ReportExportFormat.Png:
                report.Export(new ImageExport(), target);

                return new ReportExportResult
                {
                    FileName = $"{SafeName(report)}.png",
                    ContentType = "image/png",
                    Content = target.ToArray()
                };
            case ReportExportFormat.Text:
                report.Export(new TextExport(), target);

                return new ReportExportResult
                {
                    FileName = $"{SafeName(report)}.txt",
                    ContentType = "text/plain",
                    Content = target.ToArray()
                };
            default:
                throw new InvalidOperationException($"The export format {format} is not supported.");
        }
    }

    private static string SafeName(Report report)
    {
        string name = string.IsNullOrWhiteSpace(report.Name) ? "report" : report.Name;

        foreach (char invalid in Path.GetInvalidFileNameChars()) name = name.Replace(invalid, '_');

        return name;
    }
}
