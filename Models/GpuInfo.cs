namespace SystemInfoTool.Models;

public class GpuInfo
{
    public string Name { get; set; } = "";
    public double MemoryGB { get; set; }
    public float Usage { get; set; }
    public float Temperature { get; set; }
}