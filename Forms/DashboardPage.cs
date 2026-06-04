using System.Drawing;
using System.Windows.Forms;
using SystemInfoTool.Controls;
using SystemInfoTool.Services;

namespace SystemInfoTool.Forms;

public class DashboardPage : UserControl
{
    private readonly HardwareService hardware = new();
    private readonly MonitoringService monitoring = new();

    private GaugeControl cpuGauge = null!;
    private GaugeControl ramGauge = null!;
    private System.Windows.Forms.Timer timer = null!;

    public DashboardPage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(24, 24, 24);

        BuildUI();
        StartMonitoring();
    }

    private void BuildUI()
    {
        Panel container = new()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.FromArgb(24, 24, 24)
        };

        Label title = new()
        {
            Text = "System Dashboard",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(20, 15, 0, 0)
        };

        container.Controls.Add(title);

        FlowLayoutPanel cardPanel = new()
        {
            Dock = DockStyle.Top,
            Height = 190,
            Padding = new Padding(15),
            WrapContents = true
        };

        LoadHardwareCards(cardPanel);

        container.Controls.Add(cardPanel);

        FlowLayoutPanel gaugePanel = new()
        {
            Dock = DockStyle.Top,
            Height = 300,
            Padding = new Padding(15)
        };

        cpuGauge = new GaugeControl
        {
            Title = "CPU Usage"
        };

        ramGauge = new GaugeControl
        {
            Title = "RAM Usage"
        };

        gaugePanel.Controls.Add(cpuGauge);
        gaugePanel.Controls.Add(ramGauge);

        container.Controls.Add(gaugePanel);

        GroupBox summaryBox = new()
        {
            Text = "System Summary",
            ForeColor = Color.White,
            Width = 1200,
            Height = 260,
            Dock = DockStyle.Top
        };

        RichTextBox summary = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(35, 35, 35),
            ForeColor = Color.White,
            Font = new Font("Consolas", 10)
        };

        var cpu = hardware.GetCpuInfo();
        var ram = hardware.GetRamInfo();
        var gpu = hardware.GetGpuInfo();

        summary.Text =
$@"SYSTEM OVERVIEW

CPU       : {cpu.Name}

RAM       : {ram.InstalledGB} GB

GPU       : {gpu.Name}

CPU Temp  : {cpu.Temperature:F1} °C

GPU Temp  : {gpu.Temperature:F1} °C

Uptime    : {hardware.GetSystemUptime()}";

        summaryBox.Controls.Add(summary);

        container.Controls.Add(summaryBox);

        Controls.Add(container);
    }

    private void LoadHardwareCards(
        FlowLayoutPanel panel)
    {
        var cpu = hardware.GetCpuInfo();
        var ram = hardware.GetRamInfo();
        var gpu = hardware.GetGpuInfo();

        InfoCard cpuCard = new();
        cpuCard.SetData(
            "CPU",
            cpu.Name);

        InfoCard ramCard = new();
        ramCard.SetData(
            "RAM",
            $"{ram.InstalledGB} GB");

        InfoCard gpuCard = new();
        gpuCard.SetData(
            "GPU",
            gpu.Name);

        InfoCard diskCard = new();
        diskCard.SetData(
            "Storage",
            $"{hardware.GetDisks().Count} Drive(s)");

        InfoCard batteryCard = new();
        batteryCard.SetData(
            "Battery",
            string.IsNullOrWhiteSpace(
                hardware.GetBatteryInfo().Name)
                ? "Desktop"
                : "Available");

        panel.Controls.Add(cpuCard);
        panel.Controls.Add(ramCard);
        panel.Controls.Add(gpuCard);
        panel.Controls.Add(diskCard);
        panel.Controls.Add(batteryCard);
    }

    private void StartMonitoring()
    {
        timer = new System.Windows.Forms.Timer();

        timer.Interval = 1000;

        timer.Tick += (_, _) =>
        {
            cpuGauge.Value =
                monitoring.GetCpuUsage();

            ramGauge.Value =
                monitoring.GetRamUsage();
        };

        timer.Start();
    }
}