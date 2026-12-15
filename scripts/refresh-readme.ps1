param([string] $Apply)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent $PSScriptRoot
$manifest = Join-Path $root 'SHA256SUMS.txt'
$utf8 = New-Object System.Text.UTF8Encoding($false)
$selected = @('Catalog','SevenSegmentDisplay','IndustrialDiagram','LedMatrixDisplay','RadialGauge',
    'SafetyPlacard','BoltedDataPlate','AlarmIndicatorPanel','PidFaceplate','TankDisplay','ValveIndicator',
    'LevelMeter','IndustrialKnob','IndustrialScreen','StateTimeline','OscilloscopeTimedLab')
$names = @($selected | ForEach-Object { "${_}.png" })
$readmePath = Join-Path $root 'README.md'
$captionPattern = '(?m)^\*Catture reali (?:storiche; aggiornamento alla baseline corrente da eseguire|aggiornate il [0-9-]+; riferimento sorgente [a-f0-9]{64})[^\r\n]*\*$'
function Hash([string] $Path) { Get-IndustrialFileSha256 -LiteralPath $Path }
function Write-Text([string] $Path, [string] $Text) { [IO.File]::WriteAllText($Path, $Text, $utf8) }
function Read-Hashes([string] $Path) {
    $hashes = @{}
    foreach ($line in (Get-Content -LiteralPath $Path -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid hash entry: $line" }
        $digest = $Matches[1].ToLowerInvariant(); $relative = $Matches[2]
        if ([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|[/\\])\.\.($|[/\\])' -or $relative -match '[\\:]' -or $hashes.ContainsKey($relative)) { throw "Invalid hash path: $relative" }
        $hashes.Add($relative, $digest)
    }
    return $hashes
}
function Check-Hashes($Hashes, [string] $Directory) {
    foreach ($relative in $Hashes.Keys) {
        if ((Hash (Join-Path $Directory $relative)) -ne $Hashes[$relative]) { throw "SHA-256 mismatch: $relative" }
    }
}
function Write-Hashes([string] $Path, [string] $Directory, [string[]] $Paths) {
    [Array]::Sort($Paths, [StringComparer]::Ordinal)
    $lines = foreach ($relative in $Paths) { "$(Hash (Join-Path $Directory $relative))  $relative" }
    Write-Text $Path (($lines -join "`n") + "`n")
}
function Check-Pngs([string] $Directory, [string[]] $Expected) {
    $actual = @(Get-ChildItem -LiteralPath $Directory -File | ForEach-Object { $_.Name })
    if (Compare-Object -ReferenceObject $Expected -DifferenceObject $actual) { throw 'Unexpected capture file set.' }
    Add-Type -AssemblyName System.Drawing
    foreach ($name in $Expected) {
        $file = Join-Path $Directory $name
        $bytes = [IO.File]::ReadAllBytes($file)
        if ($bytes.Length -lt 24 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid PNG signature: $name" }
        $image = [System.Drawing.Image]::FromFile($file, $false)
        try {
            if ($image.Width -le 0 -or $image.Height -le 0 -or $image.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid) { throw "Invalid PNG: $name" }
        } finally { $image.Dispose() }
    }
}
Push-Location $root
try {
    $sourceHashes = Read-Hashes $manifest
    Check-Hashes $sourceHashes $root
    # Prevent an overlay extraction with leftover source files from silently contaminating the capture.
    foreach ($directory in @('src','tests','benchmarks')) {
        foreach ($file in (Get-ChildItem -LiteralPath (Join-Path $root $directory) -Recurse -File)) {
            $relative = $file.FullName.Substring($root.Length + 1).Replace('\','/')
            if ($relative -match '(^|/)(bin|obj|artifacts|TestResults|\.vs)(/|$)') { continue }
            if (-not $sourceHashes.ContainsKey($relative)) { throw "Untracked project file: $relative. Extract into a clean directory." }
        }
    }
    $sourceHash = Hash $manifest
    $readme = [IO.File]::ReadAllText($readmePath)
    $links = @([regex]::Matches($readme, '!\[[^\]]*\]\(screenshot/controls/([^/)]+\.png)\)') | ForEach-Object { $_.Groups[1].Value })
    if (($links | Sort-Object -Unique).Count -ne $links.Count -or (Compare-Object $names $links)) { throw 'README image references do not match the refresh selection.' }
    if ([regex]::Matches($readme,$captionPattern).Count -ne 1) { throw 'README capture caption missing or ambiguous.' }
    foreach ($name in $names) { if (-not $sourceHashes.ContainsKey("screenshot/controls/$name")) { throw "Untracked README image: $name" } }
    [xml] $demo = Get-Content -LiteralPath 'src/IndustrialControls.Avalonia.Demo/MainWindow.axaml' -Raw -Encoding UTF8
    $tags = @($demo.SelectNodes('//*[@Tag]') | ForEach-Object { $_.GetAttribute('Tag') })
    if (($tags | Sort-Object -Unique).Count -ne $tags.Count -or $tags -contains 'Catalog') { throw 'Duplicate or reserved screenshot tags.' }
    $expected = @($tags + 'Catalog' | ForEach-Object { "${_}.png" })
    foreach ($name in $names) { if ($expected -notcontains $name) { throw "Missing demo target: $name" } }
    if (-not $Apply) {
        $run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
        $output = Join-Path $root "artifacts/readme-capture/$run"
        $staging = Join-Path $output 'controls'
        New-Item -ItemType Directory -Path $staging -Force | Out-Null
        $status = Join-Path $output 'status.txt'
        Write-Text $status 'INCOMPLETE - capture in progress'
        try {
            Write-Text (Join-Path $output 'input-manifest.sha256') ($sourceHash + "`n")
            & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release -- --render-controls $staging 2>&1 | Tee-Object -FilePath (Join-Path $output 'capture.log')
            if ($LASTEXITCODE -ne 0) { throw "Avalonia exporter failed: $LASTEXITCODE" }
            Check-Pngs $staging $expected
            Check-Hashes $sourceHashes $root
            if ((Hash $manifest) -ne $sourceHash) { throw 'Source manifest changed during capture.' }
            Write-Hashes (Join-Path $output 'captures.sha256') $staging $expected
            $review = Join-Path $output 'review'
            New-Item -ItemType Directory -Path $review | Out-Null
            foreach ($name in $names) { Copy-Item -LiteralPath (Join-Path $staging $name) -Destination $review }
            Write-Hashes (Join-Path $review 'captures.sha256') $review $names
            Copy-Item -LiteralPath (Join-Path $output 'input-manifest.sha256') -Destination $review
            Compress-Archive -Path (Join-Path $review '*') -DestinationPath (Join-Path $output 'readme-captures.zip')
            Write-Text $status 'CAPTURED - validated file set; visual review and explicit apply pending'
            Write-Host "Captured $($expected.Count) PNGs; review 16 README images: $review"
            Write-Host "Review ZIP: $(Join-Path $output 'readme-captures.zip')"
            Write-Host "After visual review: .\scripts\refresh-readme.cmd -Apply `"$output`""
        } catch { Write-Text $status "FAILED - $($_.Exception.Message)"; throw }
        finally { Write-Host "Evidence: $output" }
        return
    }
    $output = (Resolve-Path -LiteralPath $Apply).Path
    $captureRoot = [IO.Path]::GetFullPath((Join-Path $root 'artifacts/readme-capture')) + [IO.Path]::DirectorySeparatorChar
    if (-not $output.StartsWith($captureRoot, [StringComparison]::OrdinalIgnoreCase)) { throw 'Apply requires a run under artifacts/readme-capture.' }
    $status = Join-Path $output 'status.txt'
    if (-not ([IO.File]::ReadAllText($status).StartsWith('CAPTURED -'))) { throw 'Run is not ready to apply.' }
    if ([IO.File]::ReadAllText((Join-Path $output 'input-manifest.sha256')).Trim() -ne $sourceHash) { throw 'Stale capture: source manifest changed; capture again.' }
    $staging = Join-Path $output 'controls'
    $captureHashes = Read-Hashes (Join-Path $output 'captures.sha256')
    if (Compare-Object $expected @($captureHashes.Keys)) { throw 'Capture manifest file set mismatch.' }
    Check-Hashes $captureHashes $staging
    Check-Pngs $staging $expected
    $backup = Join-Path $output 'backup'
    if (Test-Path -LiteralPath $backup) { throw 'Backup already exists; do not apply twice.' }
    New-Item -ItemType Directory -Path $backup | Out-Null
    foreach ($name in $names) { Copy-Item -LiteralPath (Join-Path $root "screenshot/controls/$name") -Destination $backup }
    Copy-Item -LiteralPath $readmePath -Destination $backup
    Copy-Item -LiteralPath $manifest -Destination $backup
    try {
        foreach ($name in $names) { Copy-Item -LiteralPath (Join-Path $staging $name) -Destination (Join-Path $root "screenshot/controls/$name") -Force }
        $caption = '*Catture reali aggiornate il ' + (Get-Date -Format 'yyyy-MM-dd') + '; riferimento sorgente ' + $sourceHash + '; [procedura](docs/DEMO_CATALOG.md).*'
        Write-Text $readmePath ([regex]::Replace($readme,$captionPattern,$caption))
        $newManifest = Join-Path $output 'new-SHA256SUMS.txt'
        Write-Hashes $newManifest $root @($sourceHashes.Keys)
        $newHashes = Read-Hashes $newManifest
        Check-Hashes $newHashes $root
        foreach ($relative in $sourceHashes.Keys) {
            if ($relative -eq 'README.md') { continue }
            if ($relative.StartsWith('screenshot/controls/') -and $names -contains [IO.Path]::GetFileName($relative)) {
                if ($newHashes[$relative] -ne $captureHashes[[IO.Path]::GetFileName($relative)]) { throw "Import mismatch: $relative" }
            } elseif ($newHashes[$relative] -ne $sourceHashes[$relative]) { throw "Unexpected source change: $relative" }
        }
        Copy-Item -LiteralPath $newManifest -Destination $manifest -Force
        Write-Text (Join-Path $output 'output-manifest.sha256') ((Hash $manifest) + "`n")
        Write-Text $status 'APPLIED - 16 README PNGs; user initiated after review; no runtime validation implied'
        Write-Host 'README capture refresh applied; source manifest updated.'
    } catch {
        foreach ($name in $names) { Copy-Item -LiteralPath (Join-Path $backup $name) -Destination (Join-Path $root "screenshot/controls/$name") -Force }
        Copy-Item -LiteralPath (Join-Path $backup 'README.md') -Destination $readmePath -Force
        Copy-Item -LiteralPath (Join-Path $backup 'SHA256SUMS.txt') -Destination $manifest -Force
        Write-Text $status "FAILED - import rolled back: $($_.Exception.Message)"
        throw
    }
} finally { Pop-Location }
