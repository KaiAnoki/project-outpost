$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$sourcePath = Join-Path $projectRoot 'Assets/_Project/Scripts/Core/DodgeClock.cs'
if (-not (Test-Path -LiteralPath $sourcePath)) { throw 'DodgeClock implementation is missing.' }
Add-Type -Path $sourcePath
$script:checks = 0
function Assert-Rule([bool]$Condition, [string]$Name) {
    if (-not $Condition) { throw "FAIL: $Name" }
    $script:checks++
    Write-Output "PASS: $Name"
}
$clock = [Outpost.Core.DodgeClock]::new(4.0, 0.18)
Assert-Rule (-not $clock.TryStart(0, $false)) 'Stationary dodge is rejected'
Assert-Rule ($clock.TryStart(0, $true)) 'First moving dodge starts immediately'
Assert-Rule ($clock.IsActive(0.1)) 'Dodge is active inside its window'
Assert-Rule (-not $clock.IsActive(0.18)) 'Dodge stops at the exact duration'
Assert-Rule (-not $clock.TryStart(3.999, $true)) 'Cooldown prevents early reuse'
Assert-Rule ([Math]::Abs($clock.Remaining(2) - 2) -lt 0.00001) 'Remaining cooldown is measured in seconds'
Assert-Rule ($clock.TryStart(4, $true)) 'Dodge becomes ready at the exact cooldown'
Assert-Rule ($clock.Remaining(100) -eq 0) 'Cooldown does not become negative'
Assert-Rule (-not $clock.TryStart([double]::NaN, $true)) 'Invalid command time cannot start dodge'
Assert-Rule (-not $clock.IsActive(3)) 'Time before activation is not an active dodge'
Assert-Rule ([Math]::Abs($clock.ActiveSeconds(4.17, 0.1) - 0.01) -lt 0.00001) 'Final dash frame uses only remaining duration'
Assert-Rule ($clock.ActiveSeconds(4.18, 0.1) -lt 0.00001) 'Completed dash contributes no extra movement'
Write-Output "Pure C# rules: $script:checks checks passed. Unity tests were not run by this script."
