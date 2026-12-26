# Builds the office preview, plays its self-running tour and collects screenshots.
param([int]$Width = 1600, [int]$Height = 1000, [switch]$SkipBuild, [switch]$TentOnly, [switch]$BarnOnly, [switch]$InnOnly, [switch]$FinaleOnly)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
$project = Join-Path $root 'game\TheInvisibleIntruder'
$log = Join-Path $env:TEMP 'ti-office-build.log'
$tour = Join-Path $root 'tools\_work\tour'

if (-not $SkipBuild) {
& $unity -batchmode -nographics -quit -projectPath $project -executeMethod TheInvisibleIntruder.EditorTools.ExplorationSetup.SetupAndBuild -logFile $log | Out-Null
$code = $LASTEXITCODE
Select-String -Path $log -Pattern 'error CS|Shader error|EXPLORATION_BUILD|Office build' | Select-Object -First 12 | ForEach-Object { $_.Line }
if ($code -ne 0) { exit $code }
}

if (Test-Path $tour) { Remove-Item $tour -Recurse }
$playerLog = Join-Path $env:TEMP 'ti-tour.log'
$player = Start-Process (Join-Path $project 'Builds\Office\TheInvisibleIntruder.exe') -PassThru -ArgumentList "-screen-width $Width -screen-height $Height -screen-fullscreen 0 -logFile `"$playerLog`" -tour `"$tour`" $(if ($FinaleOnly) { '-finale' } elseif ($InnOnly) { '-inn' } elseif ($BarnOnly) { '-barn' } elseif ($TentOnly) { '-tent' })"
if (-not $player.WaitForExit(1500000)) { $player.Kill(); 'TOUR TIMED OUT' }
Select-String -Path $playerLog -Pattern 'Exception|Error|OFFICE_OK|TENT_OK|BARN_OK|INN_OK|TOUR_OK' | Select-Object -First 12 | ForEach-Object { $_.Line }
