param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
$sources = @(
    'Assets/_Project/Scripts/Combat/HealthModel.cs',
    'Assets/_Project/Scripts/Combat/WeaponCycle.cs',
    'Assets/_Project/Scripts/Combat/OverdriveState.cs',
    'Assets/_Project/Scripts/Waves/WavePlan.cs',
    'Assets/_Project/Scripts/Waves/WaveRules.cs',
    'Assets/_Project/Scripts/Waves/WaveProgression.cs',
    'Assets/_Project/Tests/EditMode/CombatRulesTests.cs'
)
foreach ($source in $sources) {
    if (-not (Test-Path -LiteralPath (Join-Path $ProjectRoot $source))) {
        throw "Missing production API source: $source"
    }
}
$nunit = Get-ChildItem -LiteralPath (Join-Path $ProjectRoot 'Library/PackageCache') -Filter nunit.framework.dll -Recurse |
    Select-Object -First 1 -ExpandProperty FullName
if (-not $nunit) { throw 'Restore Unity packages first; nunit.framework.dll is required.' }
Add-Type -Path $nunit
$references = @(Get-ChildItem -LiteralPath (Join-Path $PSHOME 'ref') -Filter '*.dll' | Select-Object -ExpandProperty FullName) + $nunit
Add-Type -Path ($sources | ForEach-Object { Join-Path $ProjectRoot $_ }) -ReferencedAssemblies $references
$fixture = New-Object Outpost.Tests.CombatRulesTests
$tests = $fixture.GetType().GetMethods() | Where-Object {
    $_.GetCustomAttributes([NUnit.Framework.TestAttribute], $true).Count -gt 0
} | Sort-Object Name
if ($tests.Count -eq 0) { throw 'No combat rule tests were discovered.' }
$failures = 0
foreach ($test in $tests) {
    try {
        $test.Invoke($fixture, @()) | Out-Null
        Write-Output "PASS $($test.Name)"
    } catch {
        $failures++
        $cause = $_.Exception
        while ($cause.InnerException) { $cause = $cause.InnerException }
        Write-Output "FAIL $($test.Name): $($cause.Message)"
    }
}
Write-Output "Combat core: $($tests.Count - $failures) passed, $failures failed, 0 skipped. Real NUnit assertions against production sources; no Unity process."
if ($failures -gt 0) { exit 1 }
