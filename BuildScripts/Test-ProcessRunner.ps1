$ErrorActionPreference = 'Stop'
$runnerPath = Join-Path $PSScriptRoot 'Invoke-CheckedProcess.ps1'
if (-not (Test-Path -LiteralPath $runnerPath)) { throw 'Checked process runner is missing.' }
. $runnerPath
$nodePath = (Get-Command node -ErrorAction Stop).Source
$stopwatch = [Diagnostics.Stopwatch]::StartNew()
$exitCode = Invoke-CheckedProcess -FilePath $nodePath -ArgumentList @('-e', 'setTimeout(() => process.exit(17), 250)') -WorkingDirectory $PSScriptRoot
$stopwatch.Stop()
if ($exitCode -ne 17) { throw "Expected child exit 17, received $exitCode" }
if ($stopwatch.ElapsedMilliseconds -lt 200) { throw 'Process runner returned before the child exited.' }
Write-Output 'PASS: process runner waits for completion and returns the actual nonzero child exit code.'
$exitCode = Invoke-CheckedProcess -FilePath $nodePath -ArgumentList @('-e', 'process.exit(process.argv[1] === "argument with spaces" ? 0 : 29)', 'argument with spaces') -WorkingDirectory $PSScriptRoot
if ($exitCode -ne 0) { throw 'Process runner did not preserve an argument containing spaces.' }
Write-Output 'PASS: process runner preserves argument boundaries.'
