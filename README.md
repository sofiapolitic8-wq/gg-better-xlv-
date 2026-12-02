<p align="center">
  <img src="docs/assets/img/banner.png" alt="XLV — Android screen mirroring for Windows" width="100%">
</p>

# XLV

A focused Windows desktop front-end for mirroring and controlling an Android device with the official **scrcpy** and **Android Debug Bridge (ADB)** tools.

XLV keeps the common controls in one place: device discovery, video quality, audio, recording, and wireless ADB connections.

<p align="center">
  <img src="docs/assets/img/how-it-works.png" alt="How XLV connects an Android phone through ADB and scrcpy" width="100%">
</p>

## Features

- Scan and select connected Android devices.
- Launch scrcpy with configurable resolution, bitrate, and frame rate.
- Toggle audio, stay-awake, screen-off, always-on-top, fullscreen, and touch indicators.
- Record sessions to the current user's `Videos\XLV` folder.
- Switch a USB-connected device to ADB over TCP, connect by address, or pair using Android Wireless Debugging.
- Remember settings between launches.
- View ADB and scrcpy output in the built-in log.

## Requirements

- Windows 10 or Windows 11, 64-bit.
- .NET 8 Desktop Runtime to run the framework-dependent release package.
- Android device with Developer options and USB debugging enabled.
- For wireless use, the phone and PC must be reachable on the same local network.

## Build from source

Install the .NET 8 SDK and PowerShell 7 or Windows PowerShell 5.1. From the repository root, run:

```powershell
./scripts/fetch-tools.ps1
dotnet restore src/XLV/XLV.csproj
dotnet publish src/XLV/XLV.csproj -c Release -r win-x64 --self-contained false -o publish
```

The fetch script downloads the official Windows x64 scrcpy release from the Genymobile GitHub release API and stages its files under `tools/scrcpy`. The project copies those tools beside the published application under `bin/scrcpy`.

To run from source:

```powershell
dotnet run --project src/XLV/XLV.csproj -c Release
```

## GitHub Actions

The build workflow runs on pushes to `main`, pull requests, version tags, and manual dispatch. It publishes `XLV-win-x64.zip` as a workflow artifact. Pushing a version tag such as `v0.1.0` also creates a GitHub Release with that ZIP attached:

```powershell
git tag v0.1.0
git push origin v0.1.0
```

A separate scheduled workflow updates the download total shown on the project site. Set `historyCount` in `docs/assets/js/main.js` to the number of downloads that predate GitHub Releases. The automated count adds that historical value to the current release-asset download counts.

To publish the site, open the repository's **Settings → Pages**, choose **Deploy from a branch**, select `main` and the `/docs` folder, then save.

## Android setup

1. Enable Developer options and USB debugging on the Android device.
2. Connect the phone to the PC and approve the USB debugging prompt on the phone.
3. Open XLV and select **Scan for devices**.
4. Select the device and choose **Launch mirror**.
5. For wireless pairing, open Android's **Wireless debugging** screen and enter its pairing address and code in XLV.

Only pair with devices and networks you own or are authorized to administer. Wireless ADB exposes a device-control interface to other devices that can reach its debugging port; turn Wireless debugging off when you are finished.

## Project layout

```text
.github/workflows/   Automated build and download-counter workflows
docs/                Minimal project site and original project artwork
scripts/             Official scrcpy tool-fetch script
src/XLV/             WPF application source
tools/scrcpy/        Downloaded build-time tools (not committed)
```

## Credits and licensing

- XLV application source: Copyright (c) 2026 Roshan.io, MIT License.
- scrcpy and its bundled dependencies retain their respective upstream licenses. See `THIRD_PARTY_NOTICES.md`.
- CommunityToolkit.Mvvm is distributed under the MIT License.

XLV is an independent front-end. It does not claim ownership of scrcpy, ADB, or other third-party components.
