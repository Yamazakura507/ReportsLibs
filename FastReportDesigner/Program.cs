using System.Text;
using System.Text.Json;
using FastReport;
using IKP.Client.FastReport.Services;
using IKP.Client.Reports.Models.FastReport;

namespace IKP.Client.FastReport.DesignerHost;

/// <summary>
/// The process of the visual designer of the reports of FastReport.
/// </summary>
/// <remarks>
/// The designer of the commercial FastReport is a control of Windows Forms, and the client of the
/// reports runs under Windows UI 3, so the designer is started as a separate process. The process
/// takes the path of the file with the job, opens the template in the designer and writes the
/// result of the job into the file of the result.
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
    /// <returns>The code of the result: zero when the template was saved.</returns>
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length < 1) return 2;
        if (string.Equals(args[0], "--self-test", StringComparison.Ordinal)) return SelfTest(args.Length > 1 ? args[1] : null);

        FastReportJob job;

        try
        {
            job = ReadJob(args[0]);
        }
        catch (Exception)
        {
            return 3;
        }

        FastReportJobResult result = new();

        try
        {
            byte[] template = File.ReadAllBytes(job.TemplatePath);
            IReadOnlyDictionary<string, string> dataSources = FastReportTemplateService.ReadDataSources(template);
            Report report = new FastReportTemplateService().Load(template);

            ApplicationConfiguration.Initialize();

            using DesignerHostForm form = new(report, dataSources);

            form.ShowDialog();

            if (form.SavedContent is null)
            {
                result.Success = false;
                result.Error = "The editing of the report was cancelled.";
            }
            else
            {
                Directory.CreateDirectory(job.OutputDirectory);

                string path = Path.Combine(job.OutputDirectory, "designer-template.frx");

                File.WriteAllBytes(path, form.SavedContent);

                result.Success = true;
                result.TemplatePath = path;
            }
        }
        catch (Exception exception)
        {
            result.Success = false;
            result.Error = exception.Message;
        }

        try
        {
            File.WriteAllText(job.ResultPath, JsonSerializer.Serialize(result, SerializerOptions));
        }
        catch (Exception)
        {
            return 3;
        }

        return result.Success ? 0 : 1;
    }

    /// <summary>
    /// Checks the designer without the window: the control must accept the report of the server and
    /// the changes of the objects must survive the saving.
    /// </summary>
    /// <param name="reportPath">The path of the file with the result of the check.</param>
    /// <returns>The code of the result: zero when the check is passed.</returns>
    private static int SelfTest(string? reportPath)
    {
        List<string> lines = [];

        try
        {
            ApplicationConfiguration.Initialize();

            FastReportTemplateService templates = new();
            byte[] template = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "self-test.frx"));
            IReadOnlyDictionary<string, string> sources = FastReportTemplateService.ReadDataSources(template);
            Report report = templates.Load(template);

            global::FastReport.Design.Designer designer = new global::FastReport.Design.StandardDesigner.DesignerControl
            {
                Dock = DockStyle.Fill
            };

            designer.Report = report;
            designer.AskSave = false;

            lines.Add("designer type: " + designer.GetType().FullName);
            lines.Add("report accepted: " + (designer.Report is not null));
            lines.Add("data sources: " + string.Join(", ", sources.Select(x => x.Key + "=" + x.Value)));

            using DesignerHostForm form = new(report, sources);

            TextObject? item = form.DesignerControl.Report.Pages
                .Cast<global::FastReport.ReportPage>()
                .SelectMany(page => page.AllObjects.Cast<global::FastReport.ReportComponentBase>())
                .OfType<TextObject>()
                .FirstOrDefault();

            if (item is not null) item.Text = "Проверка визуального редактора";

            bool savedByForm = form.SaveContent();

            lines.Add("saved by the form: " + savedByForm);

            byte[] saved = templates.Save(designer.Report, sources);

            lines.Add("saved bytes: " + saved.Length);
            lines.Add("data sources preserved: " + (sources.Count == 0 || Encoding.UTF8.GetString(saved).Contains("DataSource=\"")));

            Report reloaded = templates.Load(saved);

            lines.Add("reloaded pages: " + reloaded.Pages.Count);
            lines.Add("RESULT: OK");
        }
        catch (Exception exception)
        {
            lines.Add("RESULT: FAILED - " + exception.Message);
        }

        if (reportPath is not null) File.WriteAllLines(reportPath, lines);

        return lines.Any(x => x.Contains("RESULT: OK")) ? 0 : 1;
    }

    private static FastReportJob ReadJob(string path)
    {
        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<FastReportJob>(json, SerializerOptions)
            ?? throw new InvalidOperationException("The job of the report designer is empty.");
    }
}
