param(
    [string]$Url='https://outpost-pc-preview.onrender.com/',
    [string]$ReceiptPath='docs/evidence/phase1/render-asset-integrity.json'
)
$ErrorActionPreference='Stop'
$projectRoot=Split-Path $PSScriptRoot -Parent
$exportRoot=Join-Path $projectRoot 'WebPreview'
$downloadRoot=Join-Path $projectRoot 'TestResults/render-asset-check'
$baseUri=[Uri]($Url.TrimEnd('/')+'/')
$rows=@()
foreach($file in Get-ChildItem -LiteralPath $exportRoot -Recurse -File){
    $relativePath=[IO.Path]::GetRelativePath($exportRoot,$file.FullName).Replace([char]92,[char]47)
    $destination=Join-Path $downloadRoot $relativePath
    New-Item -ItemType Directory -Path (Split-Path $destination -Parent) -Force|Out-Null
    $response=Invoke-WebRequest -Uri ([Uri]::new($baseUri,$relativePath)) -Headers @{'Accept-Encoding'='identity'} -OutFile $destination -PassThru
    $localHash=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
    $remoteHash=(Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash
    if($localHash -ne $remoteHash){throw "Deployed file differs from tested export: $relativePath"}
    $rows+=[pscustomobject]@{Path=$relativePath;Status=[int]$response.StatusCode;Bytes=$file.Length;SHA256=$localHash;ContentType=($response.Headers['Content-Type'] -join ',');ContentEncoding=($response.Headers['Content-Encoding'] -join ',');MatchesTestedExport=$true}
}
$receipt=[pscustomobject]@{Url=$baseUri.AbsoluteUri;CheckedAtUtc=[DateTime]::UtcNow.ToString('O');Build=(Get-Content (Join-Path $exportRoot 'build-info.json') -Raw|ConvertFrom-Json);Files=$rows}
$receipt|ConvertTo-Json -Depth 6|Set-Content (Join-Path $projectRoot $ReceiptPath)
Write-Output "Render HTTPS: $($rows.Count) files returned successfully and matched local SHA-256 hashes."
