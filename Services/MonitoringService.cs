using System;
using System.Diagnostics;
using System.Management;

namespace SystemInfoTool.Services;

public class MonitoringService
{
    private readonly PerformanceCounter cpuCounter;
    private readonly PerformanceCounter ramCounter;

    public MonitoringService()
    {
        cpuCounter = new PerformanceCounter(
            "Processor",
            "% Processor Time",
            "_Total");

        ramCounter = new PerformanceCounter(
            "Memory",
            "% Committed Bytes In Use");

        cpuCounter.NextValue();
    }

    public float GetCpuUsage()
    {
        return cpuCounter.NextValue();
    }

    public float GetRamUsage()
    {
        return ramCounter.NextValue();
    }

    public ulong GetAvailableMemoryGB()
    {
        using var searcher =
            new ManagementObjectSearcher(
                "SELECT FreePhysicalMemory FROM Win32_OperatingSystem");

        foreach (ManagementObject obj in searcher.Get())
        {
            ulong kb =
                Convert.ToUInt64(obj["FreePhysicalMemory"]);

            return kb / 1024 / 1024;
        }

        return 0;
    }
}