# Builds the Microsoft Store package for x64 and ARM64 into winui/artifacts/store and combines both in one bundle.
# Usage: pwsh winui/setup/store.ps1 [-Arch x64]   (one architecture gives a single package and no bundle)
# The result is not signed: Microsoft Store signs it.
param([ValidateSet('x64', 'ARM64')][string[]]$Arch = @('x64', 'ARM64'))
$ErrorActionPreference = 'Stop'

$root = Split-Path $PSScriptRoot
$output = Join-Path $root 'artifacts/store'
$version = (Get-Content (Join-Path $root 'VERSION.txt') -Raw).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "VERSION.txt must look like 1.2.3, not '$version'" }

# Files of an earlier build must not end up in the bundle.
if (Test-Path -LiteralPath $output) { Remove-Item -LiteralPath $output -Recurse -Force }
$packages = Join-Path $output 'packages'
$null = New-Item -ItemType Directory $packages
foreach ($a in $Arch) {
    $build = Join-Path $output "build-$a"
    dotnet publish (Join-Path $root 'src/TransGui') -c Release -r "win-$($a.ToLowerInvariant())" "-p:Platform=$a" --self-contained `
        -p:StorePackage=true "-p:AppxPackageDir=$build\"
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed: $LASTEXITCODE" }
    $msix = @(Get-ChildItem $build -Recurse -Filter '*.msix' | Where-Object FullName -NotMatch '\\Dependencies\\')
    if ($msix.Count -ne 1) { throw "Expected one package for $a, found $($msix.Count)" }
    Copy-Item $msix[0].FullName (Join-Path $packages "Torrhelm-$version-$a.msix")
}

if ($Arch.Count -gt 1) {
    $nuget = if ($env:NUGET_PACKAGES) { $env:NUGET_PACKAGES } else { Join-Path $HOME '.nuget/packages' }
    $makeappx = Get-ChildItem (Join-Path $nuget 'microsoft.windows.sdk.buildtools/*/bin/*/x64/makeappx.exe') |
        Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
    if (-not $makeappx) { throw 'makeappx.exe was not found in the NuGet packages' }
    & $makeappx bundle /o /bv "$version.0" /d $packages /p (Join-Path $output "Torrhelm-$version.msixbundle") | Select-Object -Last 3
    if ($LASTEXITCODE -ne 0) { throw "makeappx failed: $LASTEXITCODE" }
}
Get-ChildItem $output -Recurse -File -Include 'Torrhelm-*' | ForEach-Object { '{0}  {1:N1} MB' -f $_.FullName, ($_.Length / 1MB) }
