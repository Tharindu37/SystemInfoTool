using System.Windows.Forms;
using SystemInfoTool.Services;

namespace SystemInfoTool.Forms;

public class ExportPage : UserControl
{
    private readonly ExportService exporter = new();

    public ExportPage()
    {
        FlowLayoutPanel panel = new()
        {
            Dock = DockStyle.Fill
        };

        Button pdf = new()
        {
            Text = "Export PDF",
            Width = 200,
            Height = 50
        };

        Button excel = new()
        {
            Text = "Export Excel",
            Width = 200,
            Height = 50
        };

        Button json = new()
        {
            Text = "Export JSON",
            Width = 200,
            Height = 50
        };

        pdf.Click += (_, _) =>
        {
            exporter.ExportPdf();
            MessageBox.Show("PDF Exported");
        };

        excel.Click += (_, _) =>
        {
            exporter.ExportExcel();
            MessageBox.Show("Excel Exported");
        };

        json.Click += (_, _) =>
        {
            exporter.ExportJson();
            MessageBox.Show("JSON Exported");
        };

        panel.Controls.Add(pdf);
        panel.Controls.Add(excel);
        panel.Controls.Add(json);

        Controls.Add(panel);
    }
}