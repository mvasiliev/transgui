# Builds the release files for one architecture into winui/artifacts:
# a zip of the application and, if Inno Setup is available, an installer.
# Usage: pwsh winui/setup/build.ps1 [-Arch x64|arm64] [-Iscc path\to\ISCC.exe] [-RequireSetup]
param(
    [ValidateSet('x64', 'arm64')][string]$Arch = 'x64',
    [string]$Iscc,
    [switch]$RequireSetup
)
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'
$output = Join-Path $artifacts "win-$Arch"
$version = (Get-Content (Join-Path $root 'VERSION.txt') -Raw).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "VERSION.txt must look like 1.2.3, not '$version'" }

# Files of an earlier build must not end up in the release.
if (Test-Path -LiteralPath $output) { Remove-Item -LiteralPath $output -Recurse -Force }
dotnet publish (Join-Path $root 'src/TransGui') -c Release -r "win-$Arch" "-p:Platform=$($Arch -replace 'arm', 'ARM')" --self-contained -o $output
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed: $LASTEXITCODE" }
foreach ($file in 'TransGui.exe', 'TransGui.pri', 'LICENSE.txt', 'lang/transgui.de', 'Assets/transgui.ico') {
    if (-not (Test-Path (Join-Path $output $file))) { throw "Missing in the published application: $file" }
}

$zip = Join-Path $artifacts "TransGui-$version-win-$Arch.zip"
Compress-Archive -Path (Join-Path $output '*') -DestinationPath $zip -Force

if (-not $Iscc) {
    $Iscc = @("${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
        "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
}
if ($Iscc) {
    & $Iscc /Qp "/DArch=$Arch" (Join-Path $PSScriptRoot 'setup.iss')
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed: $LASTEXITCODE" }
}
elseif ($RequireSetup) { throw 'Inno Setup 6 was not found' }
else { Write-Warning 'Inno Setup 6 was not found, so no installer was built' }
Get-ChildItem $artifacts -File -Filter "TransGui-$version-win-$Arch*" | ForEach-Object { '{0}  {1:N1} MB' -f $_.Name, ($_.Length / 1MB) }
