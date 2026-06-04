### System Info Tool
1. Install .Net 8 SDK
Download:
```
https://dotnet.microsoft.com/download?utm_source=chatgpt.com
```
Verify:
```
dotnet --version
```
2. Create the Project
Open a terminal:
```
dotnet new winforms -n SystemInfoTool
cd SystemInfoTool
```
Add the WMI package:
```
dotnet add package System.Management
```
3. Replace Program.cs
```
namespace SystemInfoTool;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
```
4. Create MainForm.cs
Delete the designer-generated form and create a new file called MainForm.cs.
```
using System;
using System.Linq;
using System.Management;
using System.Text;
using System.Windows.Forms;

namespace SystemInfoTool;

public class MainForm : Form
{
    private Button btnRefresh;
    private RichTextBox txtInfo;

    public MainForm()
    {
        Text = "System Information Tool";
        Width = 1000;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        btnRefresh = new Button
        {
            Text = "Refresh",
            Dock = DockStyle.Top,
            Height = 40
        };

        txtInfo = new RichTextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10),
            ReadOnly = true
        };

        btnRefresh.Click += (_, _) => LoadData();

        Controls.Add(txtInfo);
        Controls.Add(btnRefresh);

        LoadData();
    }

    private void LoadData()
    {
        StringBuilder sb = new();

        sb.AppendLine("==================================");
        sb.AppendLine(" SYSTEM INFORMATION TOOL");
        sb.AppendLine("==================================");
        sb.AppendLine();

        sb.AppendLine(GetComputerSystem());
        sb.AppendLine(GetBIOS());
        sb.AppendLine(GetCPU());
        sb.AppendLine(GetRAM());
        sb.AppendLine(GetStorage());

        txtInfo.Text = sb.ToString();
    }

    private string GetComputerSystem()
    {
        StringBuilder sb = new();

        try
        {
            var searcher =
                new ManagementObjectSearcher(
                    "SELECT Manufacturer, Model FROM Win32_ComputerSystem");

            foreach (ManagementObject obj in searcher.Get())
            {
                sb.AppendLine("COMPUTER");
                sb.AppendLine("-----------------------");
                sb.AppendLine($"Manufacturer : {obj["Manufacturer"]}");
                sb.AppendLine($"Model        : {obj["Model"]}");
                sb.AppendLine();
            }
        }
        catch (Exception ex)
        {
            sb.AppendLine(ex.Message);
        }

        return sb.ToString();
    }

    private string GetBIOS()
    {
        StringBuilder sb = new();

        var searcher =
            new ManagementObjectSearcher(
                "SELECT SMBIOSBIOSVersion FROM Win32_BIOS");

        foreach (ManagementObject obj in searcher.Get())
        {
            sb.AppendLine("BIOS");
            sb.AppendLine("-----------------------");
            sb.AppendLine($"Version : {obj["SMBIOSBIOSVersion"]}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private string GetCPU()
    {
        StringBuilder sb = new();

        var searcher =
            new ManagementObjectSearcher(
                "SELECT Name FROM Win32_Processor");

        foreach (ManagementObject obj in searcher.Get())
        {
            sb.AppendLine("CPU");
            sb.AppendLine("-----------------------");
            sb.AppendLine(obj["Name"]?.ToString());
            sb.AppendLine();
        }

        return sb.ToString();
    }

    private string GetRAM()
    {
        StringBuilder sb = new();

        sb.AppendLine("MEMORY");
        sb.AppendLine("-----------------------");

        ulong totalInstalled = 0;

        var ramSearcher =
            new ManagementObjectSearcher(
                "SELECT Capacity, Manufacturer, PartNumber FROM Win32_PhysicalMemory");

        int slot = 1;

        foreach (ManagementObject obj in ramSearcher.Get())
        {
            ulong cap = Convert.ToUInt64(obj["Capacity"]);
            totalInstalled += cap;

            sb.AppendLine(
                $"Slot {slot++} : " +
                $"{obj["Manufacturer"]} | " +
                $"{obj["PartNumber"]} | " +
                $"{cap / 1024 / 1024 / 1024} GB");
        }

        sb.AppendLine();
        sb.AppendLine($"Installed RAM : {totalInstalled / 1024 / 1024 / 1024} GB");

        var maxSearcher =
            new ManagementObjectSearcher(
                "SELECT MaxCapacity FROM Win32_PhysicalMemoryArray");

        foreach (ManagementObject obj in maxSearcher.Get())
        {
            ulong maxKb = Convert.ToUInt64(obj["MaxCapacity"]);
            ulong maxGb = maxKb / 1024 / 1024;

            sb.AppendLine($"Maximum RAM   : {maxGb} GB");
        }

        sb.AppendLine();

        return sb.ToString();
    }

    private string GetStorage()
    {
        StringBuilder sb = new();

        sb.AppendLine("STORAGE");
        sb.AppendLine("-----------------------");

        var searcher =
            new ManagementObjectSearcher(
                "SELECT Model, Size, Status FROM Win32_DiskDrive");

        foreach (ManagementObject obj in searcher.Get())
        {
            double size =
                Convert.ToDouble(obj["Size"]) /
                1024 / 1024 / 1024;

            sb.AppendLine($"Model  : {obj["Model"]}");
            sb.AppendLine($"Size   : {size:F0} GB");
            sb.AppendLine($"Health : {obj["Status"]}");
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
```
5. Build
Debug build:
```
dotnet build
dotnet run
```
Executable location:
```
bin\Debug\net8.0-windows\
```
6. Publish Single EXE
```
dotnet publish -c Release -r win-x64 --self-contained true ^
-p:PublishSingleFile=true
```
Output:
```
bin\Release\net8.0-windows\win-x64\publish\
```
You'll get a standalone .exe that can run on Windows without installing .NET.