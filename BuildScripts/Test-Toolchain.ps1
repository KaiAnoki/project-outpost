param([string]$UnityPath = 'C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe')
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
$editorDirectory = Split-Path $UnityPath -Parent
$projectVersion = ((Get-Content -LiteralPath (Join-Path $projectRoot 'ProjectSettings/ProjectVersion.txt') | Select-String '^m_EditorVersion:').Line -split ': ', 2)[1]
$editorVersion = (Get-Item -LiteralPath $UnityPath -ErrorAction Stop).VersionInfo.ProductVersion
if (-not $editorVersion.StartsWith($projectVersion + '_')) { throw "Editor version mismatch: expected $projectVersion, found $editorVersion" }
Write-Output "PASS: installed editor version $editorVersion matches the project."
$webModule = Join-Path $editorDirectory 'Data/PlaybackEngines/WebGLSupport'
if (-not (Test-Path -LiteralPath $webModule -PathType Container)) { throw 'Web Build Support is missing.' }
Write-Output 'PASS: Web Build Support is installed.'
$manifest = Get-Content -LiteralPath (Join-Path $projectRoot 'Packages/manifest.json') -Raw | ConvertFrom-Json
foreach ($packageId in @('com.unity.render-pipelines.universal', 'com.unity.test-framework')) {
    $packagePath = Join-Path $editorDirectory "Data/Resources/PackageManager/BuiltInPackages/$packageId/package.json"
    $installedPackage = Get-Content -LiteralPath $packagePath -Raw | ConvertFrom-Json
    $pinnedVersion = $manifest.dependencies.$packageId
    if ($pinnedVersion -ne $installedPackage.version) { throw "Bundled core package mismatch: $packageId is pinned to $pinnedVersion, but this editor includes $($installedPackage.version)." }
    Write-Output "PASS: $packageId $pinnedVersion matches the bundled core package."
}
Write-Output 'Toolchain file checks passed. License activation, package resolution and Unity compilation are separate checks.'
