param(
    [ValidatePattern('^[a-z0-9][a-z0-9/-]*$')][string]$PreviewBranch = 'web-preview',
    [string]$ScratchDirectory,
    [string]$EvidenceDirectory = 'docs/evidence/local'
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
if (-not $ScratchDirectory) { $ScratchDirectory = Join-Path $projectRoot 'TestResults/preview-publish' }
$ScratchDirectory = [IO.Path]::GetFullPath($ScratchDirectory)
New-Item -ItemType Directory -Path $ScratchDirectory -Force | Out-Null
& node (Join-Path $PSScriptRoot 'validate-export.mjs')
if ($LASTEXITCODE -ne 0) { throw 'A real, complete Web export is required.' }
$stamp = Get-Content -LiteralPath (Join-Path $projectRoot 'WebPreview/build-info.json') -Raw | ConvertFrom-Json
foreach ($channel in @('chrome','msedge')) {
    $report = Get-Content -LiteralPath (Join-Path $projectRoot "$EvidenceDirectory/$channel-report.json") -Raw | ConvertFrom-Json
    if ($report.result -ne 'Passed' -or $report.build.buildId -ne $stamp.buildId -or $report.checks.Count -lt 10) {
        throw "The current build must pass the real local $channel checks before publishing."
    }
}
$workingChanges = & git -C $projectRoot status --porcelain
if ($workingChanges) { throw 'Commit source changes before publishing the preview snapshot.' }
$sourceHead = (& git -C $projectRoot rev-parse HEAD).Trim()
& git -C $projectRoot diff --quiet $stamp.sourceCommit $sourceHead -- Assets/_Project/Scripts Assets/_Project/Scenes Assets/_Project/Config Assets/_Project/Plugins Assets/_Project/Editor Assets/_Project/link.xml Assets/WebGLTemplates ProjectSettings Packages
if ($LASTEXITCODE -ne 0) { throw 'Unity source differs from the tested build revision. Rebuild and retest before publishing.' }
$oldIndex = $env:GIT_INDEX_FILE
try {
    $env:GIT_INDEX_FILE = Join-Path $ScratchDirectory ('preview-' + [Guid]::NewGuid().ToString('N') + '.index')
    & git -C $projectRoot read-tree HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Could not initialize preview index.' }
    & git -C $projectRoot add -f -- WebPreview
    if ($LASTEXITCODE -ne 0) { throw 'Could not stage the verified export.' }
    $tree = (& git -C $projectRoot write-tree).Trim()
    $previousPreview = & git -C $projectRoot show-ref --verify --hash "refs/heads/$PreviewBranch" 2>$null
    $parents = @('-p', $sourceHead)
    if ($previousPreview -and $previousPreview -ne $sourceHead) { $parents += @('-p', $previousPreview.Trim()) }
    $commit = (& git -C $projectRoot -c user.name=Codex -c user.email=codex@localhost commit-tree $tree @parents -m "Publish verified Phase 0 Web build $($stamp.buildId)").Trim()
    if ($LASTEXITCODE -ne 0) { throw 'Could not create the preview commit.' }
    $expectedOld = if ($previousPreview) { $previousPreview.Trim() } else { '0000000000000000000000000000000000000000' }
    & git -C $projectRoot update-ref "refs/heads/$PreviewBranch" $commit $expectedOld
    if ($LASTEXITCODE -ne 0) { throw 'Preview branch changed concurrently; no push was attempted.' }
    & git -C $projectRoot push origin "refs/heads/${PreviewBranch}:refs/heads/${PreviewBranch}"
    if ($LASTEXITCODE -ne 0) { throw 'Preview push failed.' }
    [pscustomobject]@{BuildId=$stamp.buildId;BuildSource=$stamp.sourceCommit;SourceSnapshot=$sourceHead;PreviewCommit=$commit;Branch=$PreviewBranch} | ConvertTo-Json
} finally { $env:GIT_INDEX_FILE = $oldIndex }
