namespace SystemInfoTool.Models;

public class RamInfo
{
    public ulong InstalledGB { get; set; }
    public ulong AvailableGB { get; set; }
    public int SpeedMHz { get; set; }
    public float UsagePercent { get; set; }
}