using System;
using System.Collections.Generic;
using System.Management;
using LibreHardwareMonitor.Hardware;
using SystemInfoTool.Models;

namespace SystemInfoTool.Services;

public class HardwareService
{
    private readonly Computer computer;

    public HardwareService()
    {
        computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsStorageEnabled = true
        };

        computer.Open();
    }

    public CpuInfo GetCpuInfo()
    {
        CpuInfo cpu = new();

        using var searcher =
            new ManagementObjectSearcher(
                "SELECT Name,NumberOfCores,NumberOfLogicalProcessors FROM Win32_Processor");

        foreach (ManagementObject obj in searcher.Get())
        {
            cpu.Name = obj["Name"]?.ToString() ?? "";
            cpu.Cores = Convert.ToInt32(obj["NumberOfCores"]);
            cpu.LogicalProcessors =
                Convert.ToInt32(obj["NumberOfLogicalProcessors"]);
        }

        foreach (var hardware in computer.Hardware)
        {
            hardware.Update();

            if (hardware.HardwareType == HardwareType.Cpu)
            {
                foreach (var sensor in hardware.Sensors)
                {
                    if (sensor.SensorType == SensorType.Temperature)
                    {
                        cpu.Temperature = sensor.Value ?? 0;
                        break;
                    }
                }
            }
        }

        return cpu;
    }

    public RamInfo GetRamInfo()
    {
        RamInfo ram = new();

        ulong total = 0;

        using var searcher =
            new ManagementObjectSearcher(
                "SELECT Capacity,Speed FROM Win32_PhysicalMemory");

        foreach (ManagementObject obj in searcher.Get())
        {
            total += Convert.ToUInt64(obj["Capacity"]);
            ram.SpeedMHz = Convert.ToInt32(obj["Speed"]);
        }

        ram.InstalledGB =
            total / 1024 / 1024 / 1024;

        return ram;
    }

    public GpuInfo GetGpuInfo()
    {
        GpuInfo gpu = new();

        using var searcher =
            new ManagementObjectSearcher(
                "SELECT Name,AdapterRAM FROM Win32_VideoController");

        foreach (ManagementObject obj in searcher.Get())
        {
            gpu.Name = obj["Name"]?.ToString() ?? "";

            if (obj["AdapterRAM"] != null)
            {
                gpu.MemoryGB =
                    Convert.ToDouble(obj["AdapterRAM"])
                    / 1024 / 1024 / 1024;
            }

            break;
        }

        foreach (var hardware in computer.Hardware)
        {
            hardware.Update();

            if (hardware.HardwareType == HardwareType.GpuAmd ||
                hardware.HardwareType == HardwareType.GpuNvidia ||
                hardware.HardwareType == HardwareType.GpuIntel)
            {
                foreach (var sensor in hardware.Sensors)
                {
                    if (sensor.SensorType ==
                        SensorType.Temperature)
                    {
                        gpu.Temperature =
                            sensor.Value ?? 0;
                    }
                }
            }
        }

        return gpu;
    }

    public List<DiskInfo> GetDisks()
    {
        List<DiskInfo> disks = new();

        using var searcher =
            new ManagementObjectSearcher(
                "SELECT Model,Size,Status FROM Win32_DiskDrive");

        foreach (ManagementObject obj in searcher.Get())
        {
            disks.Add(new DiskInfo
            {
                Model = obj["Model"]?.ToString() ?? "",
                Status = obj["Status"]?.ToString() ?? "",
                SizeGB =
                    Convert.ToDouble(obj["Size"])
                    / 1024 / 1024 / 1024
            });
        }

        return disks;
    }

    public BatteryInfo GetBatteryInfo()
    {
        BatteryInfo battery = new();

        try
        {
            using var searcher =
                new ManagementObjectSearcher(
                    "SELECT Name FROM Win32_Battery");

            foreach (ManagementObject obj in searcher.Get())
            {
                battery.Name =
                    obj["Name"]?.ToString() ?? "";
            }
        }
        catch
        {
        }

        return battery;
    }

    public SystemReport GetFullReport()
    {
        return new SystemReport
        {
            Cpu = GetCpuInfo(),
            Gpu = GetGpuInfo(),
            Ram = GetRamInfo(),
            Battery = GetBatteryInfo(),
            Disks = GetDisks()
        };
    }

    public string GetSystemUptime()
    {
        var uptime =
            TimeSpan.FromMilliseconds(
                Environment.TickCount64);

        return
            $"{uptime.Days} Days " +
            $"{uptime.Hours} Hours " +
            $"{uptime.Minutes} Minutes";
    }

    public float GetRamUsagePercent()
    {
        var searcher =
            new ManagementObjectSearcher(
                "SELECT TotalVisibleMemorySize,FreePhysicalMemory " +
                "FROM Win32_OperatingSystem");

        foreach (ManagementObject obj in searcher.Get())
        {
            ulong total =
                Convert.ToUInt64(
                    obj["TotalVisibleMemorySize"]);

            ulong free =
                Convert.ToUInt64(
                    obj["FreePhysicalMemory"]);

            return
                ((float)(total - free) / total) * 100;
        }

        return 0;
    }

    public List<string> GetDriveUsage()
    {
        List<string> drives = new();

        foreach (var drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady)
                continue;

            drives.Add(
                $"{drive.Name} | " +
                $"Used: " +
                $"{(drive.TotalSize - drive.AvailableFreeSpace) / 1024 / 1024 / 1024} GB | " +
                $"Free: " +
                $"{drive.AvailableFreeSpace / 1024 / 1024 / 1024} GB");
        }

        return drives;
    }

    public float GetSsdHealth()
    {
        foreach (var hardware in computer.Hardware)
        {
            hardware.Update();

            if (hardware.HardwareType ==
               HardwareType.Storage)
            {
                foreach (var sensor in hardware.Sensors)
                {
                    if (sensor.Name.Contains("Health"))
                    {
                        return sensor.Value ?? 100;
                    }
                }
            }
        }

        return 100;
    }

    public float GetBatteryWear()
    {
        try
        {
            ulong design = 0;
            ulong full = 0;

            using var designSearch =
                new ManagementObjectSearcher(
                    @"root\WMI",
                    "SELECT * FROM BatteryStaticData");

            foreach (ManagementObject obj in designSearch.Get())
            {
                design =
                    Convert.ToUInt64(
                        obj["DesignedCapacity"]);
            }

            using var fullSearch =
                new ManagementObjectSearcher(
                    @"root\WMI",
                    "SELECT * FROM BatteryFullChargedCapacity");

            foreach (ManagementObject obj in fullSearch.Get())
            {
                full =
                    Convert.ToUInt64(
                        obj["FullChargedCapacity"]);
            }

            return
                ((float)(design - full) /
                design) * 100;
        }
        catch
        {
            return 0;
        }
    }

    public SystemHealth GetHealth()
    {
        return new SystemHealth
        {
            CpuHealth = 100,
            RamHealth = 100,
            DiskHealth = GetSsdHealth(),
            BatteryHealth = 100 - GetBatteryWear()
        };
    }
}