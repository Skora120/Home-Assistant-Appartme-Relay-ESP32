# Builds the tools into .\bin with the C# compiler that is part of Windows.
$ErrorActionPreference = 'Stop'
$framework = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$metadata = "$env:WINDIR\System32\WinMetadata"
$bin = Join-Path $PSScriptRoot 'bin'
$null = New-Item -ItemType Directory -Force $bin

$references = @(
    "$framework\System.Runtime.WindowsRuntime.dll"
    "$framework\System.Runtime.dll"
    "$framework\System.Runtime.InteropServices.WindowsRuntime.dll"
    "$framework\System.Threading.Tasks.dll"
    "$metadata\Windows.Foundation.winmd"
    "$metadata\Windows.Devices.winmd"
    "$metadata\Windows.Security.winmd"
    "$metadata\Windows.Storage.winmd"
) | ForEach-Object { "/r:$_" }

foreach ($tool in 'PairRelay', 'ReadRelay', 'WatchRelay') {
    & "$framework\csc.exe" /nologo /platform:x64 /target:exe "/out:$bin\$tool.exe" $references `
        "$PSScriptRoot\$tool.cs" "$PSScriptRoot\Common.cs"
    if ($LASTEXITCODE -ne 0) { throw "$tool did not compile" }
    "Built bin\$tool.exe"
}
