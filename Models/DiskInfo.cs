namespace SystemInfoTool.Models;

public class DiskInfo
{
    public string Model { get; set; } = "";
    public double SizeGB { get; set; }
    public string Status { get; set; } = "";
    public float HealthPercent { get; set; }
}