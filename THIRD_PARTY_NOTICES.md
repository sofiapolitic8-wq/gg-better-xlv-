# Third-party components

XLV does not modify these; it launches them as separate processes.

| Component | License | Source |
|---|---|---|
| scrcpy (Genymobile) with bundled adb / FFmpeg / SDL / libusb | Apache-2.0 (scrcpy, adb), LGPL-2.1+ (FFmpeg, libusb), zlib (SDL) | - |
| CommunityToolkit.Mvvm | MIT | - |
| .NET / WPF | MIT | - |

`scripts/fetch-tools.ps1` downloads the official scrcpy release, including its
license files, into `tools/scrcpy/`. Keep them when you redistribute a build.
