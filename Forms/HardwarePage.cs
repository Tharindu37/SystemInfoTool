using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SystemInfoTool.Services;

namespace SystemInfoTool.Forms;

public class HardwarePage : UserControl
{
    private readonly HardwareService hardware = new();

    private readonly RichTextBox txtInfo;

    public HardwarePage()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(24, 24, 24);

        Label title = new()
        {
            Text = "Hardware Information",
            Dock = DockStyle.Top,
            Height = 50,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(24, 24, 24),
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Padding = new Padding(20, 10, 0, 0)
        };

        txtInfo = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BorderStyle = BorderStyle.None,
            BackColor = Color.FromArgb(30, 30, 30),
            ForeColor = Color.White,
            Font = new Font("Consolas", 10)
        };

        Controls.Add(txtInfo);
        Controls.Add(title);

        LoadHardwareInfo();
    }

    private void LoadHardwareInfo()
    {
        StringBuilder sb = new();

        var cpu = hardware.GetCpuInfo();
        var ram = hardware.GetRamInfo();
        var gpu = hardware.GetGpuInfo();
        var battery = hardware.GetBatteryInfo();
        var disks = hardware.GetDisks();

        sb.AppendLine("=========================================");
        sb.AppendLine("SYSTEM INFORMATION");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        sb.AppendLine($"Computer Name : {Environment.MachineName}");
        sb.AppendLine($"Uptime        : {hardware.GetSystemUptime()}");
        sb.AppendLine();

        sb.AppendLine("=========================================");
        sb.AppendLine("CPU");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        sb.AppendLine($"Name          : {cpu.Name}");
        sb.AppendLine($"Cores         : {cpu.Cores}");
        sb.AppendLine($"Threads       : {cpu.LogicalProcessors}");
        sb.AppendLine($"Temperature   : {cpu.Temperature:F1} °C");
        sb.AppendLine("Health        : Excellent");
        sb.AppendLine();

        sb.AppendLine("=========================================");
        sb.AppendLine("MEMORY");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        sb.AppendLine($"Installed RAM : {ram.InstalledGB} GB");
        sb.AppendLine($"Speed         : {ram.SpeedMHz} MT/s");
        sb.AppendLine($"Usage         : {hardware.GetRamUsagePercent():F0}%");
        sb.AppendLine();

        sb.AppendLine("=========================================");
        sb.AppendLine("GPU");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        sb.AppendLine($"Name          : {gpu.Name}");
        sb.AppendLine($"Memory        : {gpu.MemoryGB:F1} GB");
        sb.AppendLine($"Temperature   : {gpu.Temperature:F1} °C");
        sb.AppendLine();

        sb.AppendLine("=========================================");
        sb.AppendLine("STORAGE");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        foreach (var disk in disks)
        {
            sb.AppendLine($"Model         : {disk.Model}");
            sb.AppendLine($"Size          : {disk.SizeGB:F0} GB");
            sb.AppendLine($"Status        : {disk.Status}");
            sb.AppendLine();

            float health = hardware.GetSsdHealth();

            sb.AppendLine($"Health        : {health:F0}%");

            if (health >= 90)
                sb.AppendLine("Condition     : Excellent");
            else if (health >= 70)
                sb.AppendLine("Condition     : Good");
            else
                sb.AppendLine("Condition     : Warning");

            sb.AppendLine();
        }

        sb.AppendLine("=========================================");
        sb.AppendLine("DRIVE USAGE");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        foreach (var drive in hardware.GetDriveUsage())
        {
            sb.AppendLine(drive);
        }

        sb.AppendLine();

        sb.AppendLine("=========================================");
        sb.AppendLine("BATTERY");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        if (!string.IsNullOrWhiteSpace(battery.Name))
        {
            float wear = hardware.GetBatteryWear();

            sb.AppendLine($"Battery       : {battery.Name}");
            sb.AppendLine($"Wear Level    : {wear:F1}%");
            sb.AppendLine($"Health        : {100 - wear:F1}%");
        }
        else
        {
            sb.AppendLine("Battery Not Detected");
        }

        sb.AppendLine();
        sb.AppendLine("=========================================");
        sb.AppendLine("HEALTH SUMMARY");
        sb.AppendLine("=========================================");
        sb.AppendLine();

        var healthInfo = hardware.GetHealth();

        sb.AppendLine($"CPU Health      : {healthInfo.CpuHealth:F0}%");
        sb.AppendLine($"RAM Health      : {healthInfo.RamHealth:F0}%");
        sb.AppendLine($"SSD Health      : {healthInfo.DiskHealth:F0}%");
        sb.AppendLine($"Battery Health  : {healthInfo.BatteryHealth:F0}%");
        sb.AppendLine();
        sb.AppendLine($"Overall Health  : {healthInfo.OverallHealth:F0}%");

        txtInfo.Text = sb.ToString();
    }
}