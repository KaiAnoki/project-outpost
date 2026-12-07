param([string]$OutputPath)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
& python (Join-Path $PSScriptRoot 'sanitize-evidence.py') --root $projectRoot --check
if ($LASTEXITCODE -ne 0) { throw 'Public evidence privacy check failed. Run sanitize-evidence.py --write and review the diff.' }
if (-not $OutputPath) { $OutputPath = Join-Path (Split-Path $projectRoot -Parent) 'ProjectOutpost-source.zip' }
$OutputPath = [IO.Path]::GetFullPath($OutputPath)
$sourceFiles = @(& git -C $projectRoot -c core.quotepath=false ls-files --cached --others --exclude-standard | Sort-Object -Unique)
if ($LASTEXITCODE -ne 0 -or $sourceFiles.Count -eq 0) { throw 'A local Git repository with source files is required.' }
$archive = [IO.Compression.ZipFile]::Open($OutputPath, [IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($relativePath in $sourceFiles) {
        $absolutePath = Join-Path $projectRoot $relativePath
        if (-not (Test-Path -LiteralPath $absolutePath -PathType Leaf)) { throw "Source file is missing: $relativePath" }
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $absolutePath, 'ProjectOutpost/' + $relativePath.Replace('\', '/')) | Out-Null
    }
} finally { $archive.Dispose() }
$archive = [IO.Compression.ZipFile]::OpenRead($OutputPath)
try {
    if ($archive.Entries.Count -ne $sourceFiles.Count) { throw 'Archive file count differs from source.' }
    foreach ($relativePath in $sourceFiles) {
        $entry = $archive.GetEntry('ProjectOutpost/' + $relativePath.Replace('\', '/'))
        if ($null -eq $entry) { throw "Archive omitted $relativePath" }
        $stream = $entry.Open()
        $hasher = [Security.Cryptography.SHA256]::Create()
        try { $archiveHash = [Convert]::ToHexString($hasher.ComputeHash($stream)) }
        finally { $hasher.Dispose(); $stream.Dispose() }
        if ($archiveHash -ne (Get-FileHash -LiteralPath (Join-Path $projectRoot $relativePath) -Algorithm SHA256).Hash) {
            throw "Archive content differs from $relativePath"
        }
    }
} finally { $archive.Dispose() }
Write-Output "Verified $($sourceFiles.Count) source files against the ZIP using SHA-256: $OutputPath"
