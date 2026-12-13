$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root

try {
    dotnet run --project benchmarks\IndustrialControls.Avalonia.Benchmarks\IndustrialControls.Avalonia.Benchmarks.csproj -c Release
    if ($LASTEXITCODE -ne 0) { throw "Benchmark failed: $LASTEXITCODE" }
}
finally {
    Pop-Location
}
