# M12C9: immutable catalog evidence and existing full package gate.
# Windows PowerShell 5.1; no automatic visual acceptance or publication.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m12c9-consolidation\$run"
$staging = Join-Path $output 'controls'
New-Item -ItemType Directory -Path $staging -Force | Out-Null
$status = Join-Path $output 'status.txt'
$manifest = Join-Path $root 'SHA256SUMS.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE - M12C9' -Encoding UTF8

function Confirm-TrackedFiles {
    $seen = @{}
    foreach ($line in (Get-Content -LiteralPath $manifest -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid manifest line: $line" }
        $expectedHash = $Matches[1]; $relative = $Matches[2]
        if ([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|[/\\])\.\.([/\\]|$)' -or $seen.ContainsKey($relative)) {
            throw "Invalid manifest path: $relative"
        }
        $seen[$relative] = $true
        if ((Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative)) -ne $expectedHash) { throw "Source manifest mismatch: $relative" }
    }
    if (-not $seen.ContainsKey('scripts/validate-m12c9.ps1')) { throw 'Gate not tracked in source manifest.' }
}

Push-Location $root
try {
    Confirm-TrackedFiles
    $before = Get-IndustrialFileSha256 -LiteralPath $manifest
    Set-Content -LiteralPath (Join-Path $output 'input-manifest.sha256') -Value $before -Encoding UTF8
    $env:DOTNET_CLI_UI_LANGUAGE = 'en-US'

    # Capture current catalog to artifacts ONLY. Never import or replace approved/historical PNGs.
    [xml] $demo = Get-Content -LiteralPath 'src\IndustrialControls.Avalonia.Demo\MainWindow.axaml' -Raw -Encoding UTF8
    $tags = @($demo.SelectNodes('//*[@Tag]') | ForEach-Object { $_.GetAttribute('Tag') })
    if ($tags.Count -ne 45 -or ($tags | Sort-Object -Unique).Count -ne $tags.Count -or $tags -notcontains 'IndustrialKnob') {
        throw 'Unexpected catalog targets; review M12C9 capture contract.'
    }
    & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls $staging 2>&1 |
        Tee-Object -FilePath (Join-Path $output 'capture.log') | Out-Host
    $code = $LASTEXITCODE
    Set-Content -LiteralPath (Join-Path $output 'capture.exitcode.txt') -Value $code -Encoding UTF8
    if ($code -ne 0) { throw "Capture failed with exit code $code." }
    $expectedPng = @($tags + 'Catalog' | ForEach-Object { "${_}.png" })
    $actualPng = @(Get-ChildItem -LiteralPath $staging -File -Filter '*.png' | ForEach-Object { $_.Name })
    if ($actualPng.Count -ne $expectedPng.Count -or (Compare-Object -ReferenceObject $expectedPng -DifferenceObject $actualPng)) {
        throw 'Exported PNG set does not match demo tags.'
    }
    $captureHashes = foreach ($name in ($expectedPng | Sort-Object)) {
        $file = Join-Path $staging $name
        $bytes = [IO.File]::ReadAllBytes($file)
        if ($bytes.Length -lt 24 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid PNG: $name" }
        "$(Get-IndustrialFileSha256 -LiteralPath $file)  $name"
    }
    Set-Content -LiteralPath (Join-Path $output 'captures.sha256') -Value $captureHashes -Encoding UTF8
    if ((Get-IndustrialFileSha256 -LiteralPath $manifest) -ne $before) { throw 'Manifest changed during capture.' }
    Confirm-TrackedFiles

    # Keep the existing package/consumer gate, including the strict catalog tests.
    $gateLog = Join-Path $output 'cumulative.log'
    & (Join-Path $PSHOME 'powershell.exe') -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'validate.ps1') -DetailedTests 2>&1 |
        Tee-Object -FilePath $gateLog | Where-Object { $_ -notmatch '^(passed |  from )' } | Out-Host
    $code = $LASTEXITCODE
    Set-Content -LiteralPath (Join-Path $output 'cumulative.exitcode.txt') -Value $code -Encoding UTF8
    if ($code -ne 0) { throw "Cumulative gate failed with exit code $code. See $gateLog." }
    if ((Get-IndustrialFileSha256 -LiteralPath $manifest) -ne $before) { throw 'Manifest changed during cumulative gate.' }
    Confirm-TrackedFiles
    $log = Get-Content -LiteralPath $gateLog
    $summary = @{}
    foreach ($line in $log) {
        if ($line -match '^\s*(total|failed|succeeded|skipped):\s*(\d+)\s*$') { $summary[$Matches[1]] = [int]$Matches[2] }
    }
    foreach ($key in @('total','failed','succeeded','skipped')) {
        if (-not $summary.ContainsKey($key)) { throw "Missing MTP summary field: $key" }
    }
    # 1316 (reported B9) + 152 M12C targeted tests + one added historic M8 vector.
    if ($summary.total -lt 1469 -or $summary.succeeded -ne $summary.total -or $summary.failed -ne 0 -or $summary.skipped -ne 0) {
        throw 'Incomplete or unsuccessful cumulative MTP summary.'
    }
    $expected = [ordered]@{
        M12A0AuditReproductionTests = 13
        M12A1IndustrialLampTests = 11
        M12A2RadialGaugeBandsTests = 33
        M12A3BacklitAlarmTests = 5
        M12A4IndicatorAvailabilityTests = 14
        M12A5DeviationGaugeTests = 26
        M12A6GaugeAvailabilityTests = 10
        M12B1RotaryKnobWheelTests = 13
        M12B2OperatorCoercionTests = 27
        M12B3AlarmOwnershipTests = 5
        M12B4IlluminatedPushButtonTests = 10
        M12B5BistableSwitchTests = 34
        M12B6PidPendingTests = 17
        M12B7DefaultMetadataTests = 12
        M12B8PidDecimalInputTests = 48
        M12C1VisualContractTests = 8
        M12C2GaugeTests = 20
        M12C3MarqueeTests = 19
        M12C4SevenSegmentTests = 29
        M12C5TechnicalGlyphTests = 16
        M12C6SafetyPlacardTests = 13
        M12C7OptionalTankThresholdTests = 32
        M12C8IndustrialScreenTests = 15
    }
    $results = foreach ($class in $expected.Keys) {
        $pattern = '^passed IndustrialControls\.Avalonia\.Tests\.' + [regex]::Escape($class) + '\.'
        $count = @($log -match $pattern).Count
        if ($count -lt $expected[$class]) { throw "$class coverage incomplete: $count passed, expected at least $($expected[$class])." }
        "$class : $count passed (minimum $($expected[$class]))"
    }
    foreach ($marker in @('M12B6 PUBLIC API SMOKE PASSED: PID local cancellation','PACKAGE CONSUMER PASSED: 1.2.0-dev.1','1.2.0-dev.1 VALIDATION PASSED')) {
        if (-not ($log -match ([regex]::Escape($marker)))) { throw "Missing gate marker: $marker" }
    }
    Set-Content -LiteralPath (Join-Path $output 'tests-summary.txt') -Value (@("total: $($summary.total)","succeeded: $($summary.succeeded)","failed: $($summary.failed)","skipped: $($summary.skipped)") + $results) -Encoding UTF8
    $message = "M12C9 AUTOMATED PASS - $($summary.total) passed, 0 failed, 0 skipped; $($expectedPng.Count) PNGs. Manual approval pending."
    Set-Content -LiteralPath $status -Value $message -Encoding UTF8
    Write-Host $message
} catch {
    Set-Content -LiteralPath $status -Value "FAILED OR INCOMPLETE - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "M12C9 evidence: $output"
}
