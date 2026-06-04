using System.Collections.Generic;

namespace SystemInfoTool.Models;

public class SystemReport
{
    public CpuInfo Cpu { get; set; } = new();
    public GpuInfo Gpu { get; set; } = new();
    public RamInfo Ram { get; set; } = new();
    public BatteryInfo Battery { get; set; } = new();
    public List<DiskInfo> Disks { get; set; } = new();
}