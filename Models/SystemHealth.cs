namespace SystemInfoTool.Models;

public class SystemHealth
{
    public float CpuHealth { get; set; }

    public float RamHealth { get; set; }

    public float DiskHealth { get; set; }

    public float BatteryHealth { get; set; }

    public float OverallHealth =>
        (CpuHealth +
         RamHealth +
         DiskHealth +
         BatteryHealth) / 4;
}