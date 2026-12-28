# Registers the Microsoft Store package for the current user, starts it in the three ways Windows does
# (Start menu, .torrent file, magnet link), and removes it again. Needs Developer Mode, because the package is not signed.
# Usage: pwsh winui/setup/store-test.ps1 -Package file.msix -Dir empty-folder
param([Parameter(Mandatory)][string]$Package, [Parameter(Mandatory)][string]$Dir)
$ErrorActionPreference = 'Stop'

Add-Type -TypeDefinition @'
using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
public static class StoreApp {
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct Info {
        public int Size; public uint Mask; public IntPtr Window; public string Verb, File, Parameters, Directory; public int Show;
        public IntPtr Instance, List; public string Class; public IntPtr Key; public uint HotKey; public IntPtr Icon, Process;
    }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    static extern bool ShellExecuteExW(ref Info info);
    // Opens a file or link with one registered handler, whatever the default application of the user is.
    public static void Open(string target, string handler) {
        const uint className = 1, noAsync = 0x100, noUi = 0x400;
        var info = new Info { Mask = className | noAsync | noUi, Verb = "open", File = target, Class = handler, Show = 1 };
        info.Size = Marshal.SizeOf(info);
        if (!ShellExecuteExW(ref info)) throw new Win32Exception();
    }
}
'@

$Dir = (Resolve-Path $Dir).Path
$layout = Join-Path $Dir 'layout'
[IO.Compression.ZipFile]::ExtractToDirectory((Resolve-Path $Package).Path, $layout)
$manifest = Join-Path $layout 'AppxManifest.xml'
$name = ([xml](Get-Content $manifest -Raw)).Package.Identity.Name
if (Get-AppxPackage $name) { throw "$name is already installed; remove it first" }

Add-AppxPackage -Register $manifest
try {
    $app = Get-AppxPackage $name
    $id = "$($app.PackageFamilyName)!App"
    $data = Join-Path $env:LOCALAPPDATA "Packages\$($app.PackageFamilyName)\LocalState"
    # An existing settings file keeps the application from importing real connections and contacting a real server.
    $null = New-Item -ItemType Directory -Force $data
    Set-Content (Join-Path $data 'transgui.ini') "[Interface]`r`nCheckNewVersion=0`r`n"
    $torrent = Join-Path $Dir 'package test.torrent'
    Set-Content $torrent 'd4:infod4:name4:testee' -NoNewline
    $magnet = 'magnet:?xt=urn:btih:0123456789abcdef0123456789abcdef01234567'

    $capabilities = 'HKCU:\Software\Classes\Local Settings\Software\Microsoft\Windows\CurrentVersion\AppModel\Repository\Packages\' +
        "$($app.PackageFullName)\App\Capabilities"
    $fileHandler = (Get-ItemProperty "$capabilities\FileAssociations").'.torrent'
    $linkHandler = (Get-ItemProperty "$capabilities\URLAssociations").magnet
    if (-not $fileHandler -or -not $linkHandler) { throw 'Windows did not register the .torrent and magnet handlers' }

    foreach ($case in @(
            @('Start menu', { Start-Process "shell:AppsFolder\$id" }, 'TransGui.exe'),
            @('.torrent file', { [StoreApp]::Open($torrent, $fileHandler) }, $torrent),
            @('magnet link', { [StoreApp]::Open($magnet, $linkHandler) }, $magnet))) {
        & $case[1]
        $p = $null
        for ($i = 0; $i -lt 20 -and -not $p; $i++) {
            Start-Sleep -Milliseconds 500
            # Another copy of the application may be running, so only the process of this package counts.
            $p = Get-Process TransGui -ErrorAction SilentlyContinue | Where-Object Path -EQ (Join-Path $layout 'TransGui.exe') | Select-Object -First 1
        }
        if (-not $p) { throw "$($case[0]): the application did not start" }
        try {
            for ($i = 0; $i -lt 30 -and -not $p.HasExited -and $p.MainWindowHandle -eq 0; $i++) { Start-Sleep -Milliseconds 500; $p.Refresh() }
            if ($p.HasExited -or $p.MainWindowHandle -eq 0) { throw "$($case[0]): the application did not show its window" }
            Start-Sleep 2
            $command = (Get-CimInstance Win32_Process -Filter "ProcessId = $($p.Id)").CommandLine
            if (-not $command.Contains($case[2])) { throw "$($case[0]): wrong command line: $command" }
        }
        finally {
            if (-not $p.HasExited) { $p.Kill() }
            $p.WaitForExit()
        }
        "$($case[0]): passed"
    }
    $log = Join-Path $data 'error.log'
    if (Test-Path $log) { Get-Content $log; throw 'The application logged an error' }
}
finally { Get-AppxPackage $name | Remove-AppxPackage }
'Registered, started and removed without errors.'
