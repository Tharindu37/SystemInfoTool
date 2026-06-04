using System.Threading.Tasks;
using System.Windows.Forms;
using SystemInfoTool.Services;

namespace SystemInfoTool.Forms;

public class BenchmarkPage : UserControl
{
    private readonly BenchmarkService benchmark = new();

    private Button btnCpu;
    private Label lblResult;

    public BenchmarkPage()
    {
        btnCpu = new Button
        {
            Text = "Run CPU Benchmark",
            Width = 250,
            Height = 50,
            Top = 50,
            Left = 50
        };

        lblResult = new Label
        {
            AutoSize = true,
            Top = 120,
            Left = 50,
            ForeColor = System.Drawing.Color.White
        };

        btnCpu.Click += async (_, _) =>
        {
            btnCpu.Enabled = false;

            lblResult.Text = "Running benchmark...";

            var score = await Task.Run(() =>
            {
                return benchmark.RunCpuBenchmark();
            });

            lblResult.Text = $"CPU Score : {score}";

            btnCpu.Enabled = true;
        };

        Controls.Add(btnCpu);
        Controls.Add(lblResult);
    }
}