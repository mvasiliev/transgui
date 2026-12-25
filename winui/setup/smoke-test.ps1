# Installs the application silently, checks that it starts and stays running, and removes it again.
# Meant for a build server: it replaces and then uninstalls an installed copy.
# Usage: pwsh winui/setup/smoke-test.ps1 -Setup file -Dir empty-folder
param([Parameter(Mandatory)][string]$Setup, [Parameter(Mandatory)][string]$Dir)
$ErrorActionPreference = 'Stop'

$app = Join-Path $Dir 'app'
$settings = Join-Path $Dir 'home'
$p = Start-Process $Setup '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/NOICONS', "/DIR=`"$app`"" -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Setup failed: $($p.ExitCode)" }

$p = Start-Process (Join-Path $app 'TransGui.exe') "--home=`"$settings`"" -PassThru
$exited = $p.WaitForExit(15000)
$log = Join-Path $settings 'error.log'
if (Test-Path $log) { Get-Content $log }
if ($exited) { throw "The application ended at startup: $($p.ExitCode)" }
$p.Refresh()
$window = $p.MainWindowHandle
$p.Kill()
$p.WaitForExit()
if (Test-Path $log) { throw 'The application logged an error' }
if ($window -eq 0) { throw 'The application did not show its window' }

$p = Start-Process (Join-Path $app 'unins000.exe') '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "Uninstall failed: $($p.ExitCode)" }
for ($i = 0; $i -lt 20 -and (Test-Path (Join-Path $app 'TransGui.exe')); $i++) { Start-Sleep -Milliseconds 500 }
if (Test-Path (Join-Path $app 'TransGui.exe')) { throw 'Uninstall left the application behind' }
'Installed, started and uninstalled without errors.'
