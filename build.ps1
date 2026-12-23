$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    throw 'Windows .NET Framework C# compiler not found.'
}
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Path $dist -Force | Out-Null
$output = Join-Path $dist 'HyperWater2.exe'
& $compiler /nologo /nowarn:0649 /optimize /target:winexe /platform:x64 "/out:$output" (Join-Path $root 'Water2.cs')
if ($LASTEXITCODE -ne 0) { throw "C# compilation failed (exit code $LASTEXITCODE)." }
Write-Host "Built $output"
