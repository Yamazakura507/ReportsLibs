using FastReport;
using FastReport.Design;
using FastReport.Design.StandardDesigner;
using IKP.Client.FastReport.Services;

namespace IKP.Client.FastReport.DesignerHost;

/// <summary>
/// The window of the visual designer of the reports.
/// </summary>
/// <remarks>
/// The designer of the commercial FastReport is a control of Windows Forms, so the client starts
/// it in a separate process. The window keeps the changes of the user and returns the new content
/// of the template to the client.
/// </remarks>
internal sealed class DesignerHostForm : Form
{
    private readonly Designer designer;
    private readonly IReadOnlyDictionary<string, string> dataSources;

    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerHostForm"/> class.
    /// </summary>
    /// <param name="report">The report that the designer opens.</param>
    /// <param name="dataSources">The references of the data bands of the original template.</param>
    public DesignerHostForm(Report report, IReadOnlyDictionary<string, string> dataSources)
    {
        this.dataSources = dataSources;

        designer = new DesignerControl
        {
            Dock = DockStyle.Fill
        };

        designer.Report = report;
        designer.AskSave = false;

        Text = "Редактор отчёта FastReport";
        Width = 1200;
        Height = 800;
        StartPosition = FormStartPosition.CenterScreen;

        FlowLayoutPanel commands = new()
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            Padding = new Padding(8),
            FlowDirection = FlowDirection.RightToLeft
        };

        Button save = new()
        {
            Text = "Сохранить в клиент",
            AutoSize = true,
            Margin = new Padding(8)
        };

        Button cancel = new()
        {
            Text = "Отмена",
            AutoSize = true,
            Margin = new Padding(8),
            DialogResult = DialogResult.Cancel
        };

        commands.Controls.Add(cancel);
        commands.Controls.Add(save);

        Controls.Add(designer);
        Controls.Add(commands);

        save.Click += OnSaveClicked;
    }

    /// <summary>
    /// Gets the content of the template that the user saved, or <c>null</c> when the editing was
    /// cancelled.
    /// </summary>
    public byte[]? SavedContent { get; private set; }

    /// <summary>
    /// Gets the designer of the window, so the check of the process can change the report.
    /// </summary>
    internal Designer DesignerControl => designer;

    /// <inheritdoc/>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (DialogResult != DialogResult.OK && designer.Modified)
        {
            DialogResult answer = MessageBox.Show(
                this,
                "Изменения шаблона не сохранены. Сохранить их в клиент?",
                "Редактор отчёта",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Cancel)
            {
                e.Cancel = true;

                return;
            }

            if (answer == DialogResult.Yes && !SaveContent())
            {
                e.Cancel = true;

                return;
            }
        }

        base.OnFormClosing(e);
    }

    private void OnSaveClicked(object sender, EventArgs e)
    {
        if (!SaveContent()) return;

        DialogResult = DialogResult.OK;

        Close();
    }

    /// <summary>
    /// Saves the report of the designer into the content of the template.
    /// </summary>
    /// <returns><c>true</c> when the content of the template is prepared.</returns>
    internal bool SaveContent()
    {
        try
        {
            Report report = designer.ActiveReport ?? designer.Report;

            if (report is null)
            {
                MessageBox.Show(this, "Отчёт не загружен.", "Редактор отчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            SavedContent = new FastReportTemplateService().Save(report, dataSources);

            return true;
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                "Не удалось сохранить шаблон: " + exception.Message,
                "Редактор отчёта",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);

            return false;
        }
    }
}
