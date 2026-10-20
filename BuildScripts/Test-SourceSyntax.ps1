$ErrorActionPreference = 'Stop'
# Add-Type loads the Roslyn compiler shipped with PowerShell 7.
Add-Type -TypeDefinition 'internal static class OutpostSyntaxBootstrap {}'
$projectRoot = Split-Path $PSScriptRoot -Parent
$sources = Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Assets') -Recurse -Filter '*.cs' -File
$syntaxErrors = @()
foreach ($source in $sources) {
    $tree = [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText([IO.File]::ReadAllText($source.FullName))
    $syntaxErrors += @($tree.GetDiagnostics() | Where-Object Severity -eq 'Error' | ForEach-Object { "$($source.Name): $_" })
}
if ($syntaxErrors.Count -gt 0) { throw ($syntaxErrors -join [Environment]::NewLine) }
Write-Output "C# syntax parsed for $($sources.Count) files. Unity assembly references and API compatibility were not compiled."
