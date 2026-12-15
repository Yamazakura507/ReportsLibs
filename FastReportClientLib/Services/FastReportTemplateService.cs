using System.Text;
using System.Xml;
using System.Xml.Linq;
using FastReport;
using IKP.Client.FastReport.Models;

namespace IKP.Client.FastReport.Services;

/// <summary>
/// The operations of the template of a report: reading, describing, changing and saving.
/// </summary>
/// <remarks>
/// The engine of the commercial FastReport is used. The assembly works only on Windows, so the
/// library is built for the Windows target of the client.
/// </remarks>
public sealed class FastReportTemplateService
{
    /// <summary>
    /// Reads a template of a report.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <returns>The loaded report.</returns>
    public Report Load(byte[] template)
    {
        ArgumentNullException.ThrowIfNull(template);

        using MemoryStream source = new(template, writable: false);

        Report report = new();

        report.Load(source);

        return report;
    }

    /// <summary>
    /// Saves a report into the content of a template.
    /// </summary>
    /// <param name="report">The report to save.</param>
    /// <param name="dataSources">The references of the data bands of the original template.</param>
    /// <returns>The content of the template.</returns>
    /// <remarks>
    /// The engine keeps the reference of a data band only when the source is registered in the
    /// report, but the data of the reports stay on the server. The references of the original
    /// template are therefore written back into the saved content.
    /// </remarks>
    public byte[] Save(Report report, IReadOnlyDictionary<string, string>? dataSources = null)
    {
        ArgumentNullException.ThrowIfNull(report);

        using MemoryStream target = new();

        report.Save(target);

        if (dataSources is null || dataSources.Count == 0) return target.ToArray();

        return RestoreDataSources(target.ToArray(), dataSources);
    }

    /// <summary>
    /// Reads the references of the data bands of a template.
    /// </summary>
    /// <param name="template">The content of the template.</param>
    /// <returns>The name of the band and the name of its source.</returns>
    public static IReadOnlyDictionary<string, string> ReadDataSources(byte[] template)
    {
        ArgumentNullException.ThrowIfNull(template);

        Dictionary<string, string> sources = new(StringComparer.Ordinal);

        try
        {
            XDocument document = XDocument.Parse(TextOf(template));

            foreach (XElement band in DataBandsOf(document))
            {
                string? name = band.Attribute("Name")?.Value;
                string? source = band.Attribute("DataSource")?.Value;

                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(source)) sources[name] = source;
            }
        }
        catch (XmlException)
        {
            // The template that cannot be read as XML has no data bands.
        }

        return sources;
    }

    /// <summary>
    /// Describes the structure of a report: its pages, bands and objects.
    /// </summary>
    /// <param name="report">The described report.</param>
    /// <returns>The structure of the report.</returns>
    public ReportStructureInfo Describe(Report report)
    {
        ArgumentNullException.ThrowIfNull(report);

        List<ReportPageInfo> pages = [];

        foreach (object rawPage in report.Pages)
        {
            if (rawPage is not ReportPage page) continue;

            pages.Add(new ReportPageInfo
            {
                Name = page.Name,
                Bands = BandsOf(page)
            });
        }

        return new ReportStructureInfo
        {
            Name = report.Name,
            Pages = pages,
            ObjectCount = pages.Sum(x => x.Bands.Sum(y => y.Objects.Count))
        };
    }

    /// <summary>
    /// Applies the changes of the objects of a report.
    /// </summary>
    /// <param name="report">The changed report.</param>
    /// <param name="edits">The changes.</param>
    /// <returns>The number of the changed objects.</returns>
    public int ApplyEdits(Report report, IEnumerable<ReportObjectEdit> edits)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(edits);

        int changed = 0;

        foreach (ReportObjectEdit edit in edits)
        {
            if (Find(report, edit.Key) is not ReportComponentBase item) continue;
            if (edit.Text is not null && item is TextObject text) text.Text = edit.Text;
            if (edit.Visible.HasValue) item.Visible = edit.Visible.Value;

            changed++;
        }

        return changed;
    }

    /// <summary>
    /// Creates an empty report with one page.
    /// </summary>
    /// <param name="pageName">The name of the page of the report.</param>
    /// <returns>The created report.</returns>
    public Report CreateEmpty(string pageName)
    {
        Report report = new();
        ReportPage page = new ()
        {
            Name = PageNameOf(pageName)
        };

        report.Pages.Add(page);

        return report;
    }

    /// <summary>
    /// Creates a report with one page and the band of the title.
    /// </summary>
    /// <remarks>
    /// The report that is created from scratch must contain the objects that the editor can
    /// change, so the title band with one text object is added to it.
    /// </remarks>
    /// <param name="pageName">The name of the page of the report.</param>
    /// <param name="title">The text of the title of the report.</param>
    /// <returns>The created report.</returns>
    public Report CreateWithTitle(string pageName, string title)
    {
        Report report = CreateEmpty(pageName);
        ReportPage page = (ReportPage)report.Pages[0];
        ReportTitleBand band = new ()
        {
            Name = "ReportTitle",
            Height = 60
        };

        band.Objects.Add(new TextObject
        {
            Name = "Title",
            Text = string.IsNullOrWhiteSpace(title) ? PageNameOf(pageName) : title,
            Left = 10,
            Top = 10,
            Width = 400,
            Height = 20
        });
        page.Bands.Add(band);

        return report;
    }

    /// <summary>
    /// Finds an object of a report by its key.
    /// </summary>
    /// <param name="report">The searched report.</param>
    /// <param name="key">The key of the object: the page, the band and the name of the object.</param>
    /// <returns>The found object or <c>null</c>.</returns>
    public static ReportComponentBase? Find(Report report, string key)
    {
        ArgumentNullException.ThrowIfNull(report);

        string[] parts = key.Split('.');

        if (parts.Length != 3) return null;

        foreach (object rawPage in report.Pages)
        {
            if (rawPage is not ReportPage page || !string.Equals(page.Name, parts[0], StringComparison.Ordinal)) continue;

            foreach (object rawBand in page.Bands)
            {
                if (rawBand is not BandBase band || !string.Equals(band.Name, parts[1], StringComparison.Ordinal)) continue;

                foreach (object rawItem in band.Objects)
                {
                    if (rawItem is ReportComponentBase item && string.Equals(item.Name, parts[2], StringComparison.Ordinal)) return item;
                }
            }

            foreach (object rawObject in page.AllObjects)
            {
                if (rawObject is not ReportComponentBase item 
                    || item.Parent is not BandBase band
                    || !string.Equals(band.Name, parts[1], StringComparison.Ordinal)) continue;
                if (string.Equals(item.Name, parts[2], StringComparison.Ordinal)) return item;
            }
        }

        return null;
    }

    /// <summary>
    /// Builds the key of an object of a report.
    /// </summary>
    /// <param name="pageName">The name of the page.</param>
    /// <param name="bandName">The name of the band.</param>
    /// <param name="objectName">The name of the object.</param>
    /// <returns>The key of the object.</returns>
    public static string KeyOf(string pageName, string bandName, string objectName) => $"{pageName}.{bandName}.{objectName}";

    private static byte[] RestoreDataSources(byte[] content, IReadOnlyDictionary<string, string> sources)
    {
        XDocument document;

        try
        {
            document = XDocument.Parse(TextOf(content));
        }
        catch (XmlException)
        {
            return content;
        }

        bool changed = false;

        foreach (XElement band in DataBandsOf(document))
        {
            string? name = band.Attribute("Name")?.Value;

            if (string.IsNullOrWhiteSpace(name) 
                || band.Attribute("DataSource") is not null 
                || !sources.TryGetValue(name, out string? source)) continue;

            band.SetAttributeValue("DataSource", source);

            changed = true;
        }

        if (!changed) return content;

        using MemoryStream stream = new();

        XmlWriterSettings settings = new()
        {
            Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
            Indent = false,
            OmitXmlDeclaration = false
        };

        using (XmlWriter writer = XmlWriter.Create(stream, settings))
        {
            document.Save(writer);
        }

        return stream.ToArray();
    }

    private static IEnumerable<XElement> DataBandsOf(XDocument document) =>
        document.Descendants().Where(element => string.Equals(element.Name.LocalName, "DataBand", StringComparison.Ordinal));

    private static string TextOf(byte[] content) => Encoding.UTF8.GetString(content).TrimStart('\uFEFF');

    private static string PageNameOf(string pageName) => string.IsNullOrWhiteSpace(pageName) ? "Страница 1" : pageName.Trim();

    private static IReadOnlyList<ReportBandInfo> BandsOf(ReportPage page)
    {
        List<ReportBandInfo> bands = [];

        foreach (object rawBand in page.Bands)
        {
            if (rawBand is not BandBase band) continue;

            bands.Add(new ReportBandInfo
            {
                Name = band.Name,
                Type = band.GetType().Name,
                Objects = ObjectsOf(band, page.Name)
            });
        }

        foreach (object rawObject in page.AllObjects)
        {
            if (rawObject is not ReportComponentBase item 
                || item.Parent is not BandBase band
                || bands.Any(x => string.Equals(x.Name, band.Name, StringComparison.Ordinal))) continue;

            bands.Add(new ReportBandInfo
            {
                Name = band.Name,
                Type = band.GetType().Name,
                Objects = ObjectsOf(band, page.Name)
            });
        }

        return bands;
    }

    private static IReadOnlyList<ReportObjectInfo> ObjectsOf(BandBase band, string pageName)
    {
        List<ReportObjectInfo> objects = [];

        foreach (object rawItem in band.Objects)
        {
            if (rawItem is not ReportComponentBase item) continue;

            objects.Add(new ReportObjectInfo
            {
                Name = item.Name,
                Text = item is TextObject text ? text.Text ?? string.Empty : string.Empty,
                Type = item.GetType().Name,
                Visible = item.Visible,
                Width = item.Width,
                Height = item.Height,
                Left = item.Left,
                Top = item.Top,
                Key = KeyOf(pageName, band.Name, item.Name)
            });
        }

        return objects;
    }
}
