namespace XLV.Models;

public sealed class AppSettings
{
    public int MaxSize { get; set; } = 1920;      // 2560 (slider max) means native resolution
    public int BitrateMbps { get; set; } = 8;
    public int MaxFps { get; set; } = 60;
    public bool Audio { get; set; } = true;
    public bool StayAwake { get; set; } = true;
    public bool TurnScreenOff { get; set; } = false;
    public bool AlwaysOnTop { get; set; } = false;
    public bool Fullscreen { get; set; } = false;
    public bool ShowTouches { get; set; } = false;
    public bool Record { get; set; } = false;

    public void Normalize()
    {
        MaxSize = Math.Clamp(MaxSize, 480, 2560);
        BitrateMbps = Math.Clamp(BitrateMbps, 1, 40);
        MaxFps = Math.Clamp(MaxFps, 15, 120);
    }
}
