using System.Diagnostics;
using System.Text.Json;
using IKP.Client.Reports.Models.FastReport;

namespace IKP.Client.Reports.Services;

/// <summary>
/// Starts the local host of the report engine and exchanges the jobs with it.
/// </summary>
/// <remarks>
/// The engine of the commercial FastReport requires the desktop framework of Windows, so the
/// client runs it in a separate process. The client writes the job into a file, starts the host
/// and reads the result from the file that the host fills.
/// </remarks>
public sealed class FastReportHostClient
{
    /// <summary>
    /// The name of the file of the host of the engine.
    /// </summary>
    public const string HostFileName = "FastReportHost.exe";

    /// <summary>
    /// The name of the directory of the host of the engine.
    /// </summary>
    public const string HostFolderName = "FastReportHost";

    /// <summary>
    /// The name of the file of the visual designer of the reports.
    /// </summary>
    public const string DesignerFileName = "FastReportDesigner.exe";

    /// <summary>
    /// The name of the directory of the visual designer of the reports.
    /// </summary>
    public const string DesignerFolderName = "FastReportDesigner";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly string baseDirectory;

    /// <summary>
    /// Initializes a new instance of the <see cref="FastReportHostClient"/> class.
    /// </summary>
    /// <param name="baseDirectory">The directory with the files of the processes of the engine.</param>
    public FastReportHostClient(string baseDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);

        this.baseDirectory = baseDirectory;
    }

    /// <summary>
    /// Gets the path of the file of the host of the engine.
    /// </summary>
    public string HostPath => Path.Combine(baseDirectory, HostFolderName, HostFileName);

    /// <summary>
    /// Gets the path of the file of the visual designer of the reports.
    /// </summary>
    public string DesignerPath => Path.Combine(baseDirectory, DesignerFolderName, DesignerFileName);

    /// <summary>
    /// Gets a value indicating whether the local engine is available on this device.
    /// </summary>
    public bool IsAvailable => OperatingSystem.IsWindows() && File.Exists(HostPath);

    /// <summary>
    /// Gets a value indicating whether the visual designer of the reports is available on this
    /// device.
    /// </summary>
    public bool IsDesignerAvailable => OperatingSystem.IsWindows() && File.Exists(DesignerPath);

    /// <summary>
    /// Reads the template of a report and prepares the file of the preview.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="format">The format of the preview.</param>
    /// <param name="outputDirectory">The directory for the file of the preview.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The structure of the report and the file of the preview.</returns>
    public async Task<FastReportJobResult> ReadAsync(byte[] template, string format, string outputDirectory, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        string directory = CreateWorkDirectory();

        try
        {
            string templatePath = Path.Combine(directory, "template.frx");

            await File.WriteAllBytesAsync(templatePath, template, cancellationToken).ConfigureAwait(false);

            FastReportJobResult result = await ExecuteAsync(
                new FastReportJob
                {
                    Operation = FastReportOperations.Read,
                    TemplatePath = templatePath,
                    OutputDirectory = directory,
                    Format = format
                },
                directory,
                cancellationToken).ConfigureAwait(false);

            if (result.Success && result.Export is not null)
            {
                Directory.CreateDirectory(outputDirectory);

                string target = Path.Combine(outputDirectory, result.Export.FileName);

                File.Copy(result.Export.FilePath, target, overwrite: true);

                result.Export.FilePath = target;
            }

            return result;
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    /// <summary>
    /// Applies the changes of the objects of the template of a report.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="edits">The changes of the objects.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the new version of the template.</returns>
    public async Task<byte[]> EditAsync(byte[] template, IReadOnlyList<FastReportObjectEdit> edits, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(edits);

        string directory = CreateWorkDirectory();

        try
        {
            string templatePath = Path.Combine(directory, "template.frx");

            await File.WriteAllBytesAsync(templatePath, template, cancellationToken).ConfigureAwait(false);

            FastReportJobResult result = await ExecuteAsync(
                new FastReportJob
                {
                    Operation = FastReportOperations.Edit,
                    TemplatePath = templatePath,
                    OutputDirectory = directory,
                    Edits = [.. edits]
                },
                directory,
                cancellationToken).ConfigureAwait(false);

            if (!result.Success) throw new InvalidOperationException(result.Error ?? "The template of the report was not changed.");

            if (string.IsNullOrWhiteSpace(result.TemplatePath) || !File.Exists(result.TemplatePath))
                throw new InvalidOperationException("The host of the report engine did not return the new template.");

            return await File.ReadAllBytesAsync(result.TemplatePath, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    /// <summary>
    /// Creates the template of a report from scratch.
    /// </summary>
    /// <param name="pageName">The name of the first page of the report.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the new template.</returns>
    public async Task<byte[]> CreateAsync(string pageName, CancellationToken cancellationToken = default)
    {
        string directory = CreateWorkDirectory();

        try
        {
            FastReportJobResult result = await ExecuteAsync(
                new FastReportJob
                {
                    Operation = FastReportOperations.Create,
                    OutputDirectory = directory,
                    PageName = pageName
                },
                directory,
                cancellationToken).ConfigureAwait(false);

            if (!result.Success) throw new InvalidOperationException(result.Error ?? "The template of the report was not created.");

            if (string.IsNullOrWhiteSpace(result.TemplatePath) || !File.Exists(result.TemplatePath))
                throw new InvalidOperationException("The host of the report engine did not return the new template.");

            return await File.ReadAllBytesAsync(result.TemplatePath, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    /// <summary>
    /// Opens the template of a report in the visual designer of the engine.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The content of the new version of the template, or <c>null</c> when the user
    /// cancelled the editing.</returns>
    /// <exception cref="PlatformNotSupportedException">The visual designer is not available.</exception>
    public async Task<byte[]?> EditVisualAsync(byte[] template, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(template);

        if (!IsDesignerAvailable) throw new PlatformNotSupportedException("The visual designer of the reports is available only in the client for Windows.");

        string directory = CreateWorkDirectory();

        try
        {
            string templatePath = Path.Combine(directory, "template.frx");

            await File.WriteAllBytesAsync(templatePath, template, cancellationToken).ConfigureAwait(false);

            FastReportJobResult result = await ExecuteAsync(
                new FastReportJob
                {
                    Operation = FastReportOperations.Designer,
                    TemplatePath = templatePath,
                    OutputDirectory = directory
                },
                directory,
                cancellationToken,
                DesignerPath,
                TimeSpan.FromHours(4)).ConfigureAwait(false);

            if (!result.Success) return null;
            if (string.IsNullOrWhiteSpace(result.TemplatePath) || !File.Exists(result.TemplatePath))
                throw new InvalidOperationException("The visual designer did not return the new template.");

            return await File.ReadAllBytesAsync(result.TemplatePath, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            DeleteDirectory(directory);
        }
    }

    private async Task<FastReportJobResult> ExecuteAsync(
        FastReportJob job,
        string directory,
        CancellationToken cancellationToken,
        string? executable = null,
        TimeSpan? timeoutLimit = null)
    {
        if (!IsAvailable) throw new PlatformNotSupportedException("The local engine of the reports is available only in the client for Windows.");

        job.ResultPath = Path.Combine(directory, "result.json");
        string jobPath = Path.Combine(directory, "job.json");

        await File.WriteAllTextAsync(jobPath, JsonSerializer.Serialize(job, SerializerOptions), cancellationToken).ConfigureAwait(false);

        ProcessStartInfo info = new()
        {
            FileName = executable ?? HostPath,
            WorkingDirectory = directory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        info.ArgumentList.Add(jobPath);

        using Process process = Process.Start(info) ?? throw new InvalidOperationException("The host of the report engine was not started.");

        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        timeout.CancelAfter(timeoutLimit ?? TimeSpan.FromMinutes(2));

        try
        {
            await process.WaitForExitAsync(timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("The host of the report engine did not finish the job in time.");
        }

        string error = await process.StandardError.ReadToEndAsync(cancellationToken).ConfigureAwait(false);

        if (!File.Exists(job.ResultPath))
        {
            throw new InvalidOperationException($"The host of the report engine did not return the result. {error}".Trim());
        }

        string json = await File.ReadAllTextAsync(job.ResultPath, cancellationToken).ConfigureAwait(false);

        return JsonSerializer.Deserialize<FastReportJobResult>(json, SerializerOptions)
            ?? throw new InvalidOperationException("The host of the report engine returned an empty result.");
    }

    private static string CreateWorkDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "IKP", "FastReport", Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(directory);

        return directory;
    }

    private static void DeleteDirectory(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
        catch (IOException)
        {
            // The temporary files of the job are removed by the system when they are not locked.
        }
        catch (UnauthorizedAccessException)
        {
            // The temporary files of the job are removed by the system when they are not locked.
        }
    }
}
