using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using XLV.Models;
using XLV.Services;

namespace XLV.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly AdbService _adb = new();
    private readonly ScrcpyService _scrcpy = new();

    public AppSettings Settings { get; } = SettingsStore.Load();
    public ObservableCollection<DeviceInfo> Devices { get; } = new();

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LaunchCommand))]
    [NotifyCanExecuteChangedFor(nameof(EnableWifiCommand))]
    private DeviceInfo? selectedDevice;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LaunchCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    private bool isStreaming;

    [ObservableProperty] private string status = "Idle";
    [ObservableProperty] private string log = "";
    [ObservableProperty] private string wifiAddress = "";
    [ObservableProperty] private string pairAddress = "";
    [ObservableProperty] private string pairCode = "";

    private void Append(string line)
    {
        void Do() => Log += $"[{DateTime.Now:HH:mm:ss}] {line}{Environment.NewLine}";
        if (Application.Current.Dispatcher.CheckAccess()) Do();
        else Application.Current.Dispatcher.Invoke(Do);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        Status = "Scanning…";
        try
        {
            var list = await _adb.ListDevicesAsync();
            var previous = SelectedDevice?.Serial;
            Devices.Clear();
            foreach (var d in list) Devices.Add(d);
            SelectedDevice = Devices.FirstOrDefault(d => d.Serial == previous)
                             ?? Devices.FirstOrDefault(d => d.IsReady);
            Status = IsStreaming ? "Streaming" : (Devices.Count == 0 ? "No devices" : $"{Devices.Count} device(s)");
            Append($"Scan finished: {Devices.Count} device(s).");
        }
        catch (Exception ex)
        {
            Status = "adb unavailable";
            Append("Scan failed: " + ex.Message);
        }
    }

    private bool CanLaunch() => SelectedDevice is { IsReady: true } && !IsStreaming;

    [RelayCommand(CanExecute = nameof(CanLaunch))]
    private void Launch()
    {
        if (SelectedDevice is null) return;
        SettingsStore.Save(Settings);
        try
        {
            _scrcpy.Start(SelectedDevice.Serial, Settings, Append, code =>
                Application.Current.Dispatcher.Invoke(() =>
                {
                    IsStreaming = false;
                    Status = "Idle";
                    Append($"Session ended (exit code {code}).");
                }));
            IsStreaming = true;
            Status = "Streaming";
            Append($"Streaming {SelectedDevice.Model} ({SelectedDevice.Serial}).");
        }
        catch (Exception ex)
        {
            Append("Launch failed: " + ex.Message);
        }
    }

    [RelayCommand(CanExecute = nameof(IsStreaming))]
    private void Stop() => _scrcpy.Stop();

    private bool CanEnableWifi() => SelectedDevice is { IsReady: true };

    [RelayCommand(CanExecute = nameof(CanEnableWifi))]
    private async Task EnableWifiAsync()
    {
        if (SelectedDevice is null) return;
        var serial = SelectedDevice.Serial;
        Append("Reading Wi-Fi address…");
        try
        {
            var ip = await _adb.GetWifiIpAsync(serial);
            if (ip is null) { Append("Could not find a Wi-Fi IP. Is the phone on Wi-Fi?"); return; }
            Append(await _adb.EnableTcpipAsync(serial));
            await Task.Delay(1500);
            Append(await _adb.ConnectAsync(ip));
            WifiAddress = ip;
            await RefreshAsync();
        }
        catch (Exception ex) { Append("Wi-Fi setup failed: " + ex.Message); }
    }

    [RelayCommand]
    private async Task ReturnToUsbAsync()
    {
        if (SelectedDevice is null) return;
        try
        {
            Append(await _adb.DisableTcpipAsync(SelectedDevice.Serial));
            await RefreshAsync();
        }
        catch (Exception ex) { Append("Return to USB failed: " + ex.Message); }
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        if (string.IsNullOrWhiteSpace(WifiAddress)) return;
        try
        {
            Append(await _adb.ConnectAsync(WifiAddress));
            await RefreshAsync();
        }
        catch (Exception ex) { Append("Connect failed: " + ex.Message); }
    }

    [RelayCommand]
    private async Task PairAsync()
    {
        if (string.IsNullOrWhiteSpace(PairAddress) || string.IsNullOrWhiteSpace(PairCode)) return;
        try { Append(await _adb.PairAsync(PairAddress, PairCode)); }
        catch (Exception ex) { Append("Pairing failed: " + ex.Message); }
    }

    [RelayCommand]
    private async Task DisconnectAllAsync()
    {
        try
        {
            Append(await _adb.DisconnectAllAsync());
            await RefreshAsync();
        }
        catch (Exception ex) { Append("Disconnect failed: " + ex.Message); }
    }

    public void Shutdown()
    {
        SettingsStore.Save(Settings);
        _scrcpy.Stop();
    }
}
