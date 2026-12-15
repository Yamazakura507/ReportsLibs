using System.Text.Json;
using IKP.Client.FastReport.Editor.Models;
using IKP.Client.FastReport.Editor.Services;
using IKP.Client.FastReport.Enums;
using IKP.Client.FastReport.Models;
using IKP.Client.FastReport.Reader.Models;
using IKP.Client.FastReport.Reader.Services;
using IKP.Client.FastReport.Services;
using IKP.Client.Reports.Models.FastReport;

namespace IKP.Client.FastReport.Host;

/// <summary>
/// The local host of the engine of the reports.
/// </summary>
/// <remarks>
/// The engine of the commercial FastReport requires the desktop framework of Windows, so the
/// client starts this host in a separate process. The host takes the path of the file with the
/// job, fills the file with the result of the job and finishes.
/// </remarks>
public static class Program
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Runs the job of the client.
    /// </summary>
    /// <param name="args">The path of the file with the job.</param>
    /// <returns>The code of the result: zero when the job is completed.</returns>
    public static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Error.WriteLine("The path of the job is required.");

            return 2;
        }

        try
        {
            FastReportJob job = ReadJob(args[0]);

            FastReportJobResult result = Execute(job);

            File.WriteAllText(job.ResultPath, JsonSerializer.Serialize(result, SerializerOptions));

            return result.Success ? 0 : 1;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);

            return 3;
        }
    }

    private static FastReportJob ReadJob(string path)
    {
        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<FastReportJob>(json, SerializerOptions)
            ?? throw new InvalidOperationException("The job of the report engine is empty.");
    }

    private static FastReportJobResult Execute(FastReportJob job)
    {
        FastReportJobResult result = new();

        try
        {
            switch (job.Operation)
            {
                case FastReportOperations.Read:
                    Read(job, result);

                    break;
                case FastReportOperations.Edit:
                    Edit(job, result);

                    break;
                case FastReportOperations.Create:
                    Create(job, result);

                    break;
                default:
                    throw new InvalidOperationException($"The operation {job.Operation} is not supported.");
            }

            result.Success = true;
        }
        catch (Exception exception)
        {
            result.Success = false;
            result.Error = exception.Message;
        }

        return result;
    }

    private static void Read(FastReportJob job, FastReportJobResult result)
    {
        byte[] template = File.ReadAllBytes(job.TemplatePath);
        ReportReaderService reader = new(new FastReportTemplateService(), new FastReportExportService());
        ReportReadResult read = reader.ReadAsync(template, FormatOf(job.Format)).GetAwaiter().GetResult();

        result.Structure = Map(read.Structure);
        result.Warning = read.Warning;

        string path = Path.Combine(job.OutputDirectory, read.Export.FileName);

        File.WriteAllBytes(path, read.Export.Content);

        result.Export = new FastReportExportFile
        {
            FileName = read.Export.FileName,
            ContentType = read.Export.ContentType,
            FilePath = path,
            Size = read.Export.Content.LongLength
        };
    }

    private static void Edit(FastReportJob job, FastReportJobResult result)
    {
        byte[] template = File.ReadAllBytes(job.TemplatePath);
        ReportEditorService editor = new(new FastReportTemplateService());
        byte[] edited = editor.ApplyEdits(
            template,
            job.Edits.Select(x => new ReportObjectEdit { Key = x.Key, Text = x.Text, Visible = x.Visible }),
            new ReportEditorOptions { AllowObjectEdits = true });
        string path = Path.Combine(job.OutputDirectory, "template.frx");

        File.WriteAllBytes(path, edited);

        result.TemplatePath = path;
    }

    private static void Create(FastReportJob job, FastReportJobResult result)
    {
        ReportEditorService editor = new(new FastReportTemplateService());
        byte[] created = editor.CreateFromScratch(job.PageName, new ReportEditorOptions { AllowCreateFromScratch = true });
        string path = Path.Combine(job.OutputDirectory, "template.frx");

        File.WriteAllBytes(path, created);

        result.TemplatePath = path;
    }

    private static ReportExportFormat FormatOf(string format) => format switch
    {
        FastReportFormats.Png => ReportExportFormat.Png,
        FastReportFormats.Text => ReportExportFormat.Text,
        _ => ReportExportFormat.Pdf
    };

    private static FastReportStructure Map(ReportStructureInfo structure) => new()
    {
        Name = structure.Name,
        PageCount = structure.Pages.Count,
        ObjectCount = structure.ObjectCount,
        Pages =
        [
            .. structure.Pages.Select(page => new FastReportPageStructure
            {
                Name = page.Name,
                Bands =
                [
                    .. page.Bands.Select(band => new FastReportBandStructure
                    {
                        Name = band.Name,
                        Type = band.Type,
                        Objects =
                        [
                            .. band.Objects.Select(item => new FastReportObjectStructure
                            {
                                Key = item.Key,
                                Name = item.Name,
                                Type = item.Type,
                                Text = item.Text,
                                Visible = item.Visible
                            })
                        ]
                    })
                ]
            })
        ]
    };
}
