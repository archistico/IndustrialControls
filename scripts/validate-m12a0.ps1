$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m12a0-audit-reproduction\$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE - M12A0 targeted diagnostic run' -Encoding UTF8
$project = 'tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj'
function Invoke-LoggedDotNet {
    param([string] $Name, [string[]] $Arguments)
    & dotnet @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $output "$Name.log") | Out-Host
    $code = $LASTEXITCODE
    Set-Content -LiteralPath (Join-Path $output "$Name.exitcode.txt") -Value $code -Encoding UTF8
    return $code
}
Push-Location $root
try {
    $manifest = Join-Path $root 'SHA256SUMS.txt'
    foreach ($line in (Get-Content -LiteralPath $manifest -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid manifest line: $line" }
        $expected = $Matches[1]; $relative = $Matches[2]
        if ((Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative)) -ne $expected) { throw "Manifest mismatch: $relative" }
    }
    Set-Content -LiteralPath (Join-Path $output 'source-manifest.sha256') -Value (Get-IndustrialFileSha256 -LiteralPath $manifest) -Encoding UTF8
    if ((Invoke-LoggedDotNet -Name 'environment' -Arguments @('--info')) -ne 0) { throw 'dotnet --info failed.' }
    if ((Invoke-LoggedDotNet -Name 'build' -Arguments @('build', $project, '-c', 'Release')) -ne 0) { throw 'Targeted test project build failed.' }
    # Direct MTP executable mode, not VSTest. A nonzero exit is preserved, never swallowed.
    $code = Invoke-LoggedDotNet -Name 'tests' -Arguments @('run', '--project', $project, '-c', 'Release', '--no-build', '--', '--filter-class', 'IndustrialControls.Avalonia.Tests.M12A0AuditReproductionTests')
    if ($code -eq 0) {
        Set-Content -LiteralPath $status -Value 'AUTOMATED COMMAND EXIT 0 - verify 13 cases and no skipped tests in log; real window deactivation still pending' -Encoding UTF8
    } else {
        Set-Content -LiteralPath $status -Value "AUTOMATED NONZERO EXIT $code - inspect tests.log to distinguish reproduced defects from infrastructure errors; real window deactivation still pending" -Encoding UTF8
    }
    Write-Host "Evidence: $output"
    exit $code
} catch {
    Set-Content -LiteralPath $status -Value "INCOMPLETE - $($_.Exception.Message)" -Encoding UTF8
    Write-Host "Evidence: $output"
    throw
} finally {
    Pop-Location
}
