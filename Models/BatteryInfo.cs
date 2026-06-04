namespace SystemInfoTool.Models;

public class BatteryInfo
{
    public string Name { get; set; } = "";
    public float WearLevel { get; set; }
    public int DesignCapacity { get; set; }
    public int FullChargeCapacity { get; set; }
}