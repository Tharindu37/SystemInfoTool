using System.Windows.Forms;
using SystemInfoTool.Controls;
using SystemInfoTool.Services;

namespace SystemInfoTool.Forms;

public class MonitoringPage : UserControl
{
    private readonly MonitoringService monitor = new();

    private readonly GaugeControl cpuGauge;
    private readonly GaugeControl ramGauge;

    private readonly System.Windows.Forms.Timer timer;

    public MonitoringPage()
    {
        FlowLayoutPanel panel = new()
        {
            Dock = DockStyle.Fill
        };

        cpuGauge = new GaugeControl();
        ramGauge = new GaugeControl();

        panel.Controls.Add(cpuGauge);
        panel.Controls.Add(ramGauge);

        Controls.Add(panel);

        timer = new System.Windows.Forms.Timer();
        timer.Interval = 1000;
        timer.Tick += TimerTick;
        timer.Start();
    }

    private void TimerTick(object? sender, System.EventArgs e)
    {
        cpuGauge.Value = monitor.GetCpuUsage();
        ramGauge.Value = monitor.GetRamUsage();

        cpuGauge.Title = "CPU Usage";
        ramGauge.Title = "RAM Usage";

        cpuGauge.Invalidate();
        ramGauge.Invalidate();
    }
}