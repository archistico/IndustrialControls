# M12A7: reuse the existing genuine Avalonia capture and full package gate.
# Neither an automated exit code nor a captured PNG is manual visual approval.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m12a7-consolidation\$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
$manifest = Join-Path $root 'SHA256SUMS.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE - M12A7 cumulative gate' -Encoding UTF8

function Invoke-ChildGate {
    param([string] $Name, [string] $Script)
    # Separate processes keep the child exit status independent of this wrapper.
    & (Join-Path $PSHOME 'powershell.exe') -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot $Script) 2>&1 |
        Tee-Object -FilePath (Join-Path $output "$Name.log") | Out-Host
    $code = $LASTEXITCODE
    Set-Content -LiteralPath (Join-Path $output "$Name.exitcode.txt") -Value $code -Encoding UTF8
    if ($code -ne 0) { throw "$Name failed with exit code $code. See the child evidence path in $Name.log." }
}

Push-Location $root
try {
    Set-Content -LiteralPath (Join-Path $output 'input-manifest.sha256') -Value (Get-IndustrialFileSha256 -LiteralPath $manifest) -Encoding UTF8
    # The capture verifies every tracked file before running and records both manifests.
    # It exports all catalog targets, but imports only the actual IndustrialKnob PNG.
    Invoke-ChildGate -Name 'capture' -Script 'capture-m11-catalog.ps1'
    $capturedManifest = Get-IndustrialFileSha256 -LiteralPath $manifest
    Set-Content -LiteralPath (Join-Path $output 'gate-input-manifest.sha256') -Value $capturedManifest -Encoding UTF8
    # Original gate unchanged: full solution, all tests, pack, package and consumer.
    Invoke-ChildGate -Name 'cumulative' -Script 'validate.ps1'
    if ((Get-IndustrialFileSha256 -LiteralPath $manifest) -ne $capturedManifest) { throw 'Manifest changed during cumulative gate.' }
    Set-Content -LiteralPath $status -Value 'AUTOMATED COMMANDS EXIT 0 - verify complete test totals and zero skipped; M12A visual acceptance pending' -Encoding UTF8
    Write-Host 'M12A7 AUTOMATED COMMANDS EXIT 0 (manual visual approval pending)'
} catch {
    Set-Content -LiteralPath $status -Value "FAILED OR INCOMPLETE - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "M12A7 evidence: $output"
}
