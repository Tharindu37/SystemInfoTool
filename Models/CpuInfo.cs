namespace SystemInfoTool.Models;

public class CpuInfo
{
    public string Name { get; set; } = "";
    public int Cores { get; set; }
    public int LogicalProcessors { get; set; }
    public float Usage { get; set; }
    public float Temperature { get; set; }
}