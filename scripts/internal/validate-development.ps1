# Development-only gate: deliberately does not pack or publish any candidate.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m10-validation\$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE — development gate only' -Encoding UTF8

function Invoke-LoggedDotNet {
    param([string] $Name, [string[]] $Arguments)
    Write-Host "=== $Name ==="
    & dotnet @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $output "$Name.log")
    $code = $LASTEXITCODE
    if ($code -ne 0) { throw "$Name failed with exit code $code." }
}

Push-Location $root
try {
    Invoke-LoggedDotNet -Name 'environment' -Arguments @('--info')
    Invoke-LoggedDotNet -Name 'restore' -Arguments @('restore','IndustrialControls.Avalonia.sln','--force-evaluate')
    Invoke-LoggedDotNet -Name 'build' -Arguments @('build','IndustrialControls.Avalonia.sln','-c','Release','--no-restore','--no-incremental')
    Invoke-LoggedDotNet -Name 'tests' -Arguments @('test','--project','tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj','-c','Release','--no-build')
    Set-Content -LiteralPath $status -Value 'PASSED — restore, build and test only; package, raster, UI and release gates pending' -Encoding UTF8
    Write-Host 'M10 DEVELOPMENT VALIDATION PASSED (NO PACK)'
} catch {
    Set-Content -LiteralPath $status -Value "FAILED — $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "Evidence: $output"
}
