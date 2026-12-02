using System.Diagnostics;
using System.IO;

namespace XLV.Services;

public static class ToolPaths
{
    private static string Local(string file) =>
        Path.Combine(AppContext.BaseDirectory, "bin", "scrcpy", file);

    public static string Scrcpy => File.Exists(Local("scrcpy.exe")) ? Local("scrcpy.exe") : "scrcpy.exe";
    public static string Adb => File.Exists(Local("adb.exe")) ? Local("adb.exe") : "adb.exe";

    public static async Task<(int Code, string Output)> RunAsync(string exe, IReadOnlyList<string> args, int timeoutMs = 15000)
    {
        var psi = new ProcessStartInfo(exe)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        foreach (var arg in args) psi.ArgumentList.Add(arg);
        using var p = Process.Start(psi) ?? throw new InvalidOperationException("Could not start " + exe);
        var stdout = p.StandardOutput.ReadToEndAsync();
        var stderr = p.StandardError.ReadToEndAsync();
        using var cts = new CancellationTokenSource(timeoutMs);
        try
        {
            await p.WaitForExitAsync(cts.Token);
        }
        catch (OperationCanceledException)
        {
            try { p.Kill(true); } catch { }
            try { await Task.WhenAll(stdout, stderr); } catch { }
            return (-1, "Timed out.");
        }
        return (p.ExitCode, (await stdout) + (await stderr));
    }
}
