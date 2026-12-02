# Downloads the latest official scrcpy Windows x64 release into tools/scrcpy.
$ErrorActionPreference = 'Stop'
$ProgressPreference = 'SilentlyContinue'

$dest = Join-Path $PSScriptRoot '..\tools\scrcpy'
$tmp = Join-Path ([IO.Path]::GetTempPath()) ("xlv-scrcpy-" + [guid]::NewGuid())

try {
    New-Item -ItemType Directory -Force -Path $dest, $tmp | Out-Null

    $headers = @{ 'User-Agent' = 'XLV-build'; 'Accept' = 'application/vnd.github+json' }
    $release = Invoke-RestMethod -Uri 'https://api.github.com/repos/Genymobile/scrcpy/releases/latest' -Headers $headers
    $asset = $release.assets |
        Where-Object { $_.name -match '^scrcpy-win64-.*\.zip$' } |
        Select-Object -First 1

    if (-not $asset) { throw 'The latest scrcpy release has no Windows x64 ZIP asset.' }

    $archive = Join-Path $tmp $asset.name
    Write-Host "Downloading official scrcpy release $($release.tag_name)..."
    Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $archive -Headers @{ 'User-Agent' = 'XLV-build' }
    Expand-Archive -LiteralPath $archive -DestinationPath $tmp -Force

    $exe = Get-ChildItem -Path $tmp -Filter 'scrcpy.exe' -File -Recurse |
        Select-Object -First 1
    if (-not $exe) { throw 'The downloaded archive did not contain scrcpy.exe.' }

    $source = $exe.Directory.FullName
    Get-ChildItem -LiteralPath $source -Force |
        Copy-Item -Destination $dest -Recurse -Force

    if (-not (Test-Path (Join-Path $dest 'adb.exe'))) {
        throw 'The scrcpy archive did not include adb.exe; refusing to leave an incomplete tool folder.'
    }
    if (-not (Test-Path (Join-Path $dest 'scrcpy.exe'))) {
        throw 'scrcpy.exe was not installed correctly.'
    }

    Write-Host "scrcpy $($release.tag_name) and adb are ready in $dest"
}
finally {
    if (Test-Path $tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force }
}
