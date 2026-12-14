$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m11-catalog-capture\$run"
$staging = Join-Path $output 'controls'
New-Item -ItemType Directory -Path $staging -Force | Out-Null
$status = Join-Path $output 'status.txt'
Set-Content -LiteralPath $status -Value 'INCOMPLETE - M11A5 catalog capture' -Encoding UTF8
$manifest = Join-Path $root 'SHA256SUMS.txt'
$galleryPath = Join-Path $root 'docs/CONTROL_GUIDE.md'
$relativeImage = 'screenshot/controls/IndustrialKnob.png'
$imageLink = '![IndustrialKnob - three finishes and diagnostic examples](../screenshot/controls/IndustrialKnob.png)'
$marker = '<!-- M11A5_CAPTURE_PENDING -->'
$utf8 = New-Object System.Text.UTF8Encoding($false)
Push-Location $root
try {
    # Verify the tracked source before running the exporter. Never include build outputs in the manifest.
    $originalHashes = @{}
    $paths = New-Object 'System.Collections.Generic.List[string]'
    foreach ($line in (Get-Content -LiteralPath $manifest -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid manifest line: $line" }
        $expectedHash = $Matches[1]; $relative = $Matches[2]
        if ([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|/)\.\.(/|$)' -or $paths.Contains($relative)) { throw "Invalid manifest path: $relative" }
        $actual = (Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative))
        if ($actual -ne $expectedHash) { throw "Source manifest mismatch: $relative" }
        $paths.Add($relative)
        $originalHashes[$relative] = $expectedHash
    }
    if (-not $paths.Contains('docs/CONTROL_GUIDE.md')) { throw 'Control guide is not tracked.' }
    $before = (Get-IndustrialFileSha256 -LiteralPath $manifest)
    Set-Content -LiteralPath (Join-Path $output 'input-manifest.sha256') -Value $before -Encoding UTF8
    $gallery = [IO.File]::ReadAllText($galleryPath)
    if (-not $gallery.Contains($marker) -and -not $gallery.Contains($imageLink)) { throw 'IndustrialKnob catalog insertion point missing.' }
    [xml] $demo = Get-Content -LiteralPath 'src\IndustrialControls.Avalonia.Demo\MainWindow.axaml' -Raw -Encoding UTF8
    $tags = @($demo.SelectNodes('//*[@Tag]') | ForEach-Object { $_.GetAttribute('Tag') })
    if (($tags | Sort-Object -Unique).Count -ne $tags.Count -or $tags -notcontains 'IndustrialKnob') { throw 'Invalid or missing catalog targets.' }
    & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls $staging 2>&1 | Tee-Object -FilePath (Join-Path $output 'capture.log')
    if ($LASTEXITCODE -ne 0) { throw "Avalonia exporter failed: $LASTEXITCODE" }
    $expected = @($tags + 'Catalog' | ForEach-Object { "${_}.png" })
    $actualNames = @(Get-ChildItem -LiteralPath $staging -File -Filter '*.png' | ForEach-Object { $_.Name })
    if (Compare-Object -ReferenceObject $expected -DifferenceObject $actualNames) { throw 'Exported PNG set does not match demo tags.' }
    $captureHashes = foreach ($name in ($expected | Sort-Object)) {
        $file = Join-Path $staging $name
        $bytes = [IO.File]::ReadAllBytes($file)
        if ($bytes.Length -lt 24 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid PNG: $name" }
        $hash = (Get-IndustrialFileSha256 -LiteralPath $file)
        "$hash  $name"
    }
    Set-Content -LiteralPath (Join-Path $output 'captures.sha256') -Value $captureHashes -Encoding UTF8
    foreach ($relative in $paths) {
        if ((Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative)) -ne $originalHashes[$relative]) { throw "Source changed during capture: $relative" }
    }
    # Keep every existing catalog image; only import the actually rendered IndustrialKnob image.
    Copy-Item -LiteralPath (Join-Path $staging 'IndustrialKnob.png') -Destination (Join-Path $root $relativeImage) -Force
    if ($gallery.Contains($marker)) { [IO.File]::WriteAllText($galleryPath, $gallery.Replace($marker, $imageLink), $utf8) }
    if (-not $paths.Contains($relativeImage)) { $paths.Add($relativeImage) }
    $ordered = $paths.ToArray()
    [Array]::Sort($ordered, [StringComparer]::Ordinal)
    $lines = foreach ($relative in $ordered) {
        $hash = (Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative))
        "$hash  $relative"
    }
    [IO.File]::WriteAllText($manifest, (($lines -join "`n") + "`n"), $utf8)
    $after = (Get-IndustrialFileSha256 -LiteralPath $manifest)
    Set-Content -LiteralPath (Join-Path $output 'output-manifest.sha256') -Value $after -Encoding UTF8
    Set-Content -LiteralPath $status -Value "CAPTURED - $($expected.Count) PNGs; only IndustrialKnob imported; visual acceptance pending" -Encoding UTF8
    Write-Host 'M11A5 CATALOG CAPTURE PASSED (visual approval pending)'
} catch {
    Set-Content -LiteralPath $status -Value "FAILED - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "Evidence: $output"
}
