param([string]$UnityPath = 'C:/Program Files/Unity/Hub/Editor/6000.3.26f1/Editor/Unity.exe')
$ErrorActionPreference = 'Stop'
# Run only if UPM reports the observed Burst zlib extraction error. Close Unity first.
# This repairs generated project cache only; it never changes engine files or shared caches.
$projectRoot = Split-Path $PSScriptRoot -Parent
$expectedHash = '2f3d916873ea867ff077372df3fe42447ba7d4c6'
$archivePath = Join-Path (Split-Path $UnityPath -Parent) 'Data/Resources/PackageManager/Editor/com.unity.burst-1.8.30.tgz'
$hash = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA1).Hash.ToLowerInvariant()
if ($hash -ne $expectedHash) { throw 'Bundled Burst archive does not match the verified Unity registry SHA-1. Do not extract it.' }
$cacheRoot = Join-Path $projectRoot 'Library/PackageCache'
$targetPath = Join-Path $cacheRoot ('com.unity.burst@' + $expectedHash.Substring(0,12))
if (Test-Path -LiteralPath $targetPath) {
    Write-Output 'Burst cache directory already exists. No files were changed; retry Unity Prepare to verify resolution.'
    return
}
New-Item -ItemType Directory -Path $targetPath -Force | Out-Null
& tar.exe -xzf $archivePath -C $targetPath --strip-components=1
if ($LASTEXITCODE -ne 0) { throw 'Burst extraction failed. The new generated directory is retained for diagnosis.' }
$package = Get-Content -LiteralPath (Join-Path $targetPath 'package.json') -Raw | ConvertFrom-Json
if ($package.name -ne 'com.unity.burst' -or $package.version -ne '1.8.30') { throw 'Extracted package identity is incorrect.' }
Write-Output 'Verified Burst 1.8.30 extracted into the generated project cache. Retry Unity Prepare; extraction alone is not an import test.'
