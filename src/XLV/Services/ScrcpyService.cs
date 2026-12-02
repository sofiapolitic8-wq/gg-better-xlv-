using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using XLV.Models;

namespace XLV.Services;

public sealed class ScrcpyService
{
    private Process? _process;

    public bool IsRunning => _process is { HasExited: false };

    public static List<string> BuildArgs(string serial, AppSettings s)
    {
        s.Normalize();
        var a = new List<string> { "-s", serial, "--window-title", "XLV" };

        if (s.MaxSize < 2560) { a.Add("--max-size"); a.Add(s.MaxSize.ToString()); }
        a.Add("--video-bit-rate"); a.Add($"{s.BitrateMbps}M");
        a.Add("--max-fps"); a.Add(s.MaxFps.ToString());

        if (!s.Audio) a.Add("--no-audio");
        if (s.StayAwake) a.Add("--stay-awake");
        if (s.TurnScreenOff) a.Add("--turn-screen-off");
        if (s.AlwaysOnTop) a.Add("--always-on-top");
        if (s.Fullscreen) a.Add("--fullscreen");
        if (s.ShowTouches) a.Add("--show-touches");

        if (s.Record)
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "XLV");
            Directory.CreateDirectory(dir);
            a.Add("--record");
            a.Add(Path.Combine(dir, $"XLV-{DateTime.Now:yyyyMMdd-HHmmss}.mp4"));
        }
        return a;
    }

    public void Start(string serial, AppSettings settings, Action<string> onLine, Action<int> onExit)
    {
        if (IsRunning) return;

        var exe = ToolPaths.Scrcpy;
        var psi = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = File.Exists(exe) ? Path.GetDirectoryName(exe)! : AppContext.BaseDirectory
        };
        foreach (var arg in BuildArgs(serial, settings)) psi.ArgumentList.Add(arg);

        try
        {
            var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
            p.OutputDataReceived += (_, e) => { if (e.Data != null) onLine(e.Data); };
            p.ErrorDataReceived += (_, e) => { if (e.Data != null) onLine(e.Data); };
            p.Exited += (_, _) => onExit(p.ExitCode);
            p.Start();
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            _process = p;
        }
        catch (Win32Exception)
        {
            throw new FileNotFoundException(
                "scrcpy.exe was not found. Run scripts/fetch-tools.ps1 and rebuild, or put scrcpy on PATH.");
        }
    }

    public void Stop()
    {
        try { if (IsRunning) _process!.Kill(true); } catch { }
    }
}
