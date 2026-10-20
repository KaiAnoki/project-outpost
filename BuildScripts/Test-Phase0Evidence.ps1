$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$evidence = Join-Path $projectRoot 'docs/evidence'
$deployment = Get-Content (Join-Path $evidence 'render-deployment.json') -Raw | ConvertFrom-Json
foreach ($suite in @(@{Name='EditMode'; Count=4}, @{Name='PlayMode'; Count=7})) {
    [xml]$xml = Get-Content (Join-Path $evidence ($suite.Name+'.xml')) -Raw
    $run = $xml.'test-run'
    if ($run.result -ne 'Passed' -or [int]$run.total -ne $suite.Count -or [int]$run.failed -ne 0 -or [int]$run.skipped -ne 0) {
        throw "Invalid Unity result: $($suite.Name)"
    }
    Write-Output "PASS: recorded Unity $($suite.Name) $($run.passed)/$($run.total), no failed or skipped tests."
}
foreach ($location in @('local','render')) {
    foreach ($channel in @('chrome','msedge')) {
        $report = Get-Content (Join-Path $evidence "$location/$channel-report.json") -Raw | ConvertFrom-Json
        if ($report.result -ne 'Passed' -or $report.checks.Count -ne 10 -or $report.build.buildId -ne $deployment.buildId -or
            $report.build.sourceCommit -ne $deployment.buildSourceCommit -or $report.focusWhileMinimized -ne $false -or
            $report.pageErrors.Count -ne 0 -or $report.failedRequests.Count -ne 0 -or
            @($report.console | Where-Object level -eq 'error').Count -ne 0 -or
            @($report.responses | Where-Object status -ge 400).Count -ne 0 -or $null -eq $report.resumeMovementPixels) {
            throw "Invalid browser evidence: $location/$channel"
        }
        foreach ($scene in @('home-1366x768','arena-1366x768','paused','focus-paused','dodge','wall-collision','home-after-return','home-1920x1080','arena-1920x1080')) {
            $screenshot = Get-Item (Join-Path $evidence "$location/$channel-$scene.png")
            if ($screenshot.Length -lt 1000) { throw "Empty screenshot: $screenshot" }
        }
        Write-Output "PASS: recorded $location $channel $($report.browserVersion), 10 checks, build $($report.build.buildId), load $($report.loadMilliseconds)ms."
    }
}
$integrity = Get-Content (Join-Path $evidence 'render-asset-integrity.json') -Raw | ConvertFrom-Json
if ($integrity.Build.buildId -ne $deployment.buildId -or $integrity.Files.Count -ne 6 -or
    @($integrity.Files | Where-Object { -not $_.MatchesTestedExport -or $_.Status -ne 200 -or $_.SHA256 -notmatch '^[A-Fa-f0-9]{64}$' }).Count -ne 0) {
    throw 'Invalid remote asset integrity evidence.'
}
if ($deployment.status -ne 'live' -or $deployment.serviceType -ne 'static_site') { throw 'No live static deployment receipt.' }
Write-Output 'PASS: six recorded HTTPS asset hashes match the tested export; deployment receipt is live/static_site.'
Write-Output 'Evidence consistency passed. This reads recorded execution artifacts; it does not rerun Unity or browsers.'
