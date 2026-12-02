using System.Text.RegularExpressions;
using XLV.Models;

namespace XLV.Services;

public sealed class AdbService
{
    public async Task<List<DeviceInfo>> ListDevicesAsync()
    {
        var (_, output) = await ToolPaths.RunAsync(ToolPaths.Adb, ["devices", "-l"]);
        var result = new List<DeviceInfo>();
        foreach (var raw in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var line = raw.Trim();
            if (line.StartsWith("List of") || line.StartsWith("*")) continue;
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            var model = parts.FirstOrDefault(x => x.StartsWith("model:"))?.Substring(6).Replace('_', ' ');
            result.Add(new DeviceInfo
            {
                Serial = parts[0],
                State = parts[1],
                Model = string.IsNullOrWhiteSpace(model) ? "Android device" : model
            });
        }
        return result;
    }

    public async Task<string?> GetWifiIpAsync(string serial)
    {
        var (_, output) = await ToolPaths.RunAsync(ToolPaths.Adb, ["-s", serial, "shell", "ip", "route"]);
        foreach (var line in output.Split('\n').OrderByDescending(l => l.Contains("wlan")))
        {
            var m = Regex.Match(line, @"src (\d{1,3}(?:\.\d{1,3}){3})");
            if (m.Success) return m.Groups[1].Value;
        }
        return null;
    }

    public async Task<string> EnableTcpipAsync(string serial)
    {
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["-s", serial, "tcpip", "5555"]);
        return o.Trim();
    }

    public async Task<string> DisableTcpipAsync(string serial)
    {
        var (_, output) = await ToolPaths.RunAsync(ToolPaths.Adb, ["-s", serial, "usb"]);
        return output.Trim();
    }

    public async Task<string> ConnectAsync(string address)
    {
        address = NormalizeEndpoint(address, allowDefaultPort: true);
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["connect", address]);
        return o.Trim();
    }

    public async Task<string> PairAsync(string address, string code)
    {
        address = NormalizeEndpoint(address, allowDefaultPort: false);
        code = code.Trim();
        if (code.Length is < 4 or > 12 || code.Any(c => !char.IsAsciiDigit(c)))
            throw new ArgumentException("Pairing code must contain 4–12 digits.", nameof(code));
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["pair", address, code]);
        return o.Trim();
    }

    private static string NormalizeEndpoint(string value, bool allowDefaultPort)
    {
        value = value.Trim();
        if (value.Length == 0 || value.Any(char.IsWhiteSpace) || value.Contains('/') || value.Contains('\\'))
            throw new ArgumentException("Enter an IP address and optional port.", nameof(value));

        if (!value.Contains(':') && allowDefaultPort) value += ":5555";
        var parts = value.Split(':');
        if (parts.Length != 2 ||
            !System.Net.IPAddress.TryParse(parts[0], out var ip) ||
            ip.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork ||
            !int.TryParse(parts[1], out var port) || port is < 1 or > 65535)
            throw new ArgumentException("Use IPv4:port (for example 192.168.1.20:5555).", nameof(value));
        return $"{ip}:{port}";
    }

    public async Task<string> DisconnectAllAsync()
    {
        var (_, o) = await ToolPaths.RunAsync(ToolPaths.Adb, ["disconnect"]);
        return o.Trim();
    }
}
