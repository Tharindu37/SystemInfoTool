using System;
using System.Drawing;
using System.Windows.Forms;
using SystemInfoTool.Controls;

namespace SystemInfoTool.Forms;

public class MainForm : Form
{
    private Panel sidebar;
    private Panel contentPanel;

    public MainForm()
    {
        Text = "System Information Tool";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(24, 24, 24);

        InitializeLayout();
        CreateMenu();

        LoadPage(new DashboardPage());
    }

    private void InitializeLayout()
    {
        sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Color.FromArgb(30, 30, 30)
        };

        contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(24, 24, 24)
        };

        Controls.Add(contentPanel);
        Controls.Add(sidebar);
    }

    private void CreateMenu()
    {
        AddMenuButton("Dashboard", () => LoadPage(new DashboardPage()));
        AddMenuButton("Hardware", () => LoadPage(new HardwarePage()));
        AddMenuButton("Monitoring", () => LoadPage(new MonitoringPage()));
        AddMenuButton("Benchmark", () => LoadPage(new BenchmarkPage()));
        AddMenuButton("Export", () => LoadPage(new ExportPage()));
    }

    private void AddMenuButton(string text, Action click)
    {
        SidebarButton btn = new()
        {
            Text = text
        };

        btn.Click += (_, _) => click();

        sidebar.Controls.Add(btn);
        sidebar.Controls.SetChildIndex(btn, 0);
    }

    private void LoadPage(Control page)
    {
        contentPanel.Controls.Clear();
        page.Dock = DockStyle.Fill;
        contentPanel.Controls.Add(page);
    }
}
// using System;
// using System.Linq;
// using System.Management;
// using System.Text;
// using System.Windows.Forms;

// namespace SystemInfoTool;

// public class MainForm : Form
// {
//     private Button btnRefresh;
//     private RichTextBox txtInfo;

//     public MainForm()
//     {
//         Text = "System Information Tool";
//         Width = 1000;
//         Height = 700;
//         StartPosition = FormStartPosition.CenterScreen;

//         btnRefresh = new Button
//         {
//             Text = "Refresh",
//             Dock = DockStyle.Top,
//             Height = 40
//         };

//         txtInfo = new RichTextBox
//         {
//             Dock = DockStyle.Fill,
//             Font = new Font("Consolas", 10),
//             ReadOnly = true
//         };

//         btnRefresh.Click += (_, _) => LoadData();

//         Controls.Add(txtInfo);
//         Controls.Add(btnRefresh);

//         LoadData();
//     }

//     private void LoadData()
//     {
//         StringBuilder sb = new();

//         sb.AppendLine("==================================");
//         sb.AppendLine(" SYSTEM INFORMATION TOOL");
//         sb.AppendLine("==================================");
//         sb.AppendLine();

//         sb.AppendLine(GetComputerSystem());
//         sb.AppendLine(GetBIOS());
//         sb.AppendLine(GetCPU());
//         sb.AppendLine(GetRAM());
//         sb.AppendLine(GetStorage());

//         txtInfo.Text = sb.ToString();
//     }

//     private string GetComputerSystem()
//     {
//         StringBuilder sb = new();

//         try
//         {
//             var searcher =
//                 new ManagementObjectSearcher(
//                     "SELECT Manufacturer, Model FROM Win32_ComputerSystem");

//             foreach (ManagementObject obj in searcher.Get())
//             {
//                 sb.AppendLine("COMPUTER");
//                 sb.AppendLine("-----------------------");
//                 sb.AppendLine($"Manufacturer : {obj["Manufacturer"]}");
//                 sb.AppendLine($"Model        : {obj["Model"]}");
//                 sb.AppendLine();
//             }
//         }
//         catch (Exception ex)
//         {
//             sb.AppendLine(ex.Message);
//         }

//         return sb.ToString();
//     }

//     private string GetBIOS()
//     {
//         StringBuilder sb = new();

//         var searcher =
//             new ManagementObjectSearcher(
//                 "SELECT SMBIOSBIOSVersion FROM Win32_BIOS");

//         foreach (ManagementObject obj in searcher.Get())
//         {
//             sb.AppendLine("BIOS");
//             sb.AppendLine("-----------------------");
//             sb.AppendLine($"Version : {obj["SMBIOSBIOSVersion"]}");
//             sb.AppendLine();
//         }

//         return sb.ToString();
//     }

//     private string GetCPU()
//     {
//         StringBuilder sb = new();

//         var searcher =
//             new ManagementObjectSearcher(
//                 "SELECT Name FROM Win32_Processor");

//         foreach (ManagementObject obj in searcher.Get())
//         {
//             sb.AppendLine("CPU");
//             sb.AppendLine("-----------------------");
//             sb.AppendLine(obj["Name"]?.ToString());
//             sb.AppendLine();
//         }

//         return sb.ToString();
//     }

//     private string GetRAM()
//     {
//         StringBuilder sb = new();

//         sb.AppendLine("MEMORY");
//         sb.AppendLine("-----------------------");

//         ulong totalInstalled = 0;

//         var ramSearcher =
//             new ManagementObjectSearcher(
//                 "SELECT Capacity, Manufacturer, PartNumber FROM Win32_PhysicalMemory");

//         int slot = 1;

//         foreach (ManagementObject obj in ramSearcher.Get())
//         {
//             ulong cap = Convert.ToUInt64(obj["Capacity"]);
//             totalInstalled += cap;

//             sb.AppendLine(
//                 $"Slot {slot++} : " +
//                 $"{obj["Manufacturer"]} | " +
//                 $"{obj["PartNumber"]} | " +
//                 $"{cap / 1024 / 1024 / 1024} GB");
//         }

//         sb.AppendLine();
//         sb.AppendLine($"Installed RAM : {totalInstalled / 1024 / 1024 / 1024} GB");

//         var maxSearcher =
//             new ManagementObjectSearcher(
//                 "SELECT MaxCapacity FROM Win32_PhysicalMemoryArray");

//         foreach (ManagementObject obj in maxSearcher.Get())
//         {
//             ulong maxKb = Convert.ToUInt64(obj["MaxCapacity"]);
//             ulong maxGb = maxKb / 1024 / 1024;

//             sb.AppendLine($"Maximum RAM   : {maxGb} GB");
//         }

//         sb.AppendLine();

//         return sb.ToString();
//     }

//     private string GetStorage()
//     {
//         StringBuilder sb = new();

//         sb.AppendLine("STORAGE");
//         sb.AppendLine("-----------------------");

//         var searcher =
//             new ManagementObjectSearcher(
//                 "SELECT Model, Size, Status FROM Win32_DiskDrive");

//         foreach (ManagementObject obj in searcher.Get())
//         {
//             double size =
//                 Convert.ToDouble(obj["Size"]) /
//                 1024 / 1024 / 1024;

//             sb.AppendLine($"Model  : {obj["Model"]}");
//             sb.AppendLine($"Size   : {size:F0} GB");
//             sb.AppendLine($"Health : {obj["Status"]}");
//             sb.AppendLine();
//         }

//         return sb.ToString();
//     }
// }