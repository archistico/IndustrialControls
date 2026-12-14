$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m12b9-consolidation\$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
$manifest = Join-Path $root 'SHA256SUMS.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE - M12B9' -Encoding UTF8

function Invoke-ChildGate {
    param([string] $Name, [string] $Script, [string[]] $Arguments)
    $log = Join-Path $output "$Name.log"
    & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot $Script) @Arguments |
        Tee-Object -FilePath $log | Where-Object { $_ -notmatch '^(passed |  from )' } | Out-Host
    $code = $LASTEXITCODE
    Set-Content -LiteralPath (Join-Path $output "$Name.exitcode.txt") -Value $code -Encoding UTF8
    if ($code -ne 0) { throw "$Name failed with exit code $code. See $log." }
}

try {
    Set-Content (Join-Path $output 'input-manifest.sha256') (Get-IndustrialFileSha256 $manifest)
    Invoke-ChildGate -Name 'capture' -Script 'capture-m11-catalog.ps1'
    $captured = Get-IndustrialFileSha256 $manifest
    Set-Content (Join-Path $output 'gate-input-manifest.sha256') $captured

    # Keep MTP's summary labels stable across Windows locales.
    $env:DOTNET_CLI_UI_LANGUAGE = 'en-US'
    Invoke-ChildGate -Name 'cumulative' -Script 'validate.ps1' -Arguments @('-DetailedTests')
    if ((Get-IndustrialFileSha256 $manifest) -ne $captured) { throw 'Manifest changed during validation.' }
    $log = Get-Content -LiteralPath (Join-Path $output 'cumulative.log')
    $summary = @{}
    foreach ($line in $log) {
        if ($line -match '^\s*(total|failed|succeeded|skipped):\s*(\d+)\s*$') {
            $summary[$Matches[1]] = [int]$Matches[2]
        }
    }
    if ($summary.total -lt 1316 -or $summary.succeeded -ne $summary.total -or
        $summary.failed -ne 0 -or $summary.skipped -ne 0) {
        throw 'Missing or incomplete MTP summary. Check cumulative.log.'
    }
    $expected = @(13, 27, 5, 10, 34, 17, 12, 48)
    $results = foreach ($number in 1..8) {
        $count = @($log -match "^passed IndustrialControls\.Avalonia\.Tests\.M12B$number[A-Za-z]+Tests\.").Count
        if ($count -lt $expected[$number - 1]) { throw "M12B$number coverage incomplete: $count passed." }
        "M12B$number passed: $count"
    }
    if (-not ($log -match 'M12B6 PUBLIC API SMOKE PASSED: PID local cancellation')) {
        throw 'Missing M12B6 package consumer evidence.'
    }
    Set-Content -LiteralPath (Join-Path $output 'tests-summary.txt') -Value $results -Encoding UTF8
    $message = "M12B9 AUTOMATED PASS - $($summary.total) passed, 0 failed, 0 skipped. Manual approval pending."
    Set-Content -LiteralPath $status -Value $message -Encoding UTF8
    Write-Host $message
} catch {
    Set-Content -LiteralPath $status -Value "FAILED - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Write-Host "M12B9 evidence: $output"
}
