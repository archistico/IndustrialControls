$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$output = Join-Path $root ('artifacts/crt-monitor/' + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $output -Force | Out-Null
Push-Location $root
try {
    & dotnet build src/IndustrialControls.Avalonia.Demo -c Release
    if ($LASTEXITCODE -ne 0) { throw 'Demo build failed.' }
    foreach ($profile in @('fast','vignette')) {
        & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- --monitor-crt $output $profile
        if ($LASTEXITCODE -ne 0) { throw "CRT monitor failed: $profile" }
    }
    & (Join-Path $PSScriptRoot 'summarize-crt.ps1') -Directory $output
    Write-Host "Results: $output"
} finally { Pop-Location }
