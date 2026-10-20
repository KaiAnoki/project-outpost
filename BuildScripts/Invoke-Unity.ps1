param(
    [ValidateSet('Prepare', 'EditMode', 'PlayMode', 'Web')][string]$Action = 'Prepare',
    [string]$UnityPath = 'C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe'
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Invoke-CheckedProcess.ps1')
$projectRoot = Split-Path $PSScriptRoot -Parent
if (-not (Test-Path -LiteralPath $UnityPath -PathType Leaf)) {
    throw "Unity 6000.3.26f1 is required and was not found at $UnityPath. Install it with Web Build Support in Unity Hub, or provide -UnityPath."
}
if ($Action -eq 'Web') {
    $webModule = Join-Path (Split-Path $UnityPath -Parent) 'Data/PlaybackEngines/WebGLSupport'
    if (-not (Test-Path -LiteralPath $webModule)) { throw "Web Build Support missing: $webModule" }
}
$resultDirectory = Join-Path $projectRoot 'TestResults'
New-Item -ItemType Directory -Path $resultDirectory -Force | Out-Null
if ($Action -in @('EditMode', 'PlayMode')) {
    $previousResult = Join-Path $resultDirectory "$Action.xml"
    if (Test-Path -LiteralPath $previousResult) { Remove-Item -LiteralPath $previousResult }
}
$unityArguments = @('-batchmode', '-nographics', '-projectPath', $projectRoot,
    '-logFile', (Join-Path $resultDirectory "$Action.log"))
switch ($Action) {
    'Prepare' { $unityArguments += @('-executeMethod', 'Outpost.Editor.ProjectSetup.PrepareFoundation', '-quit') }
    'Web' { $unityArguments += @('-buildTarget', 'WebGL', '-executeMethod', 'Outpost.Editor.WebBuild.Export', '-quit') }
    default { $unityArguments += @('-runTests', '-testPlatform', $Action, '-testResults', (Join-Path $resultDirectory "$Action.xml")) }
}
$previousLocation = Get-Location
try {
    Set-Location -LiteralPath $projectRoot
    $unityExitCode = Invoke-CheckedProcess -FilePath $UnityPath -ArgumentList $unityArguments -WorkingDirectory $projectRoot
    if ($unityExitCode -ne 0) { throw "Unity $Action failed with exit code $unityExitCode. See TestResults/$Action.log." }
    if ($Action -in @('EditMode', 'PlayMode')) {
        $resultPath = Join-Path $resultDirectory "$Action.xml"
        if (-not (Test-Path -LiteralPath $resultPath)) { throw 'Unity did not produce a test result file.' }
        [xml]$testXml = Get-Content -LiteralPath $resultPath -Raw
        if ($testXml.'test-run'.result -ne 'Passed' -or [int]$testXml.'test-run'.total -lt 1) {
            throw "Unity tests did not pass. Inspect $resultPath."
        }
    }
    if ($Action -eq 'Web') {
        & node (Join-Path $PSScriptRoot 'validate-export.mjs')
        if ($LASTEXITCODE -ne 0) { throw 'Web export validation failed.' }
    }
} finally { Set-Location -LiteralPath $previousLocation.Path }
