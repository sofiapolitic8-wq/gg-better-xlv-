namespace XLV.Models;

public sealed class DeviceInfo
{
    public string Serial { get; init; } = "";
    public string State { get; init; } = "";
    public string Model { get; init; } = "Android device";
    public bool IsReady => State == "device";
}
