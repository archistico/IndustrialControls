# CRT11 FIX1 C1 / M12F4G3C: cumulative gate, focused matrix and reference modes.
# Windows PowerShell 5.1. No source import, publication or automatic visual approval.
param([switch] $MatrixOnly, [switch] $ReferenceOnly)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
# Both the full and reference-only entry points use the same discovery and fail-fast path.
# Python reference checks use assertions: ignore PYTHONOPTIMIZE and avoid bytecode outputs.
function Find-ReferencePython {
    $candidates = @(Get-Command python.exe,python3.exe,py.exe -CommandType Application -All -ErrorAction SilentlyContinue |
        Select-Object -ExpandProperty Source)
    # The .NET WebAssembly workload can supply Python even without a PATH entry.
    $dotnet = Get-Command dotnet.exe -CommandType Application -ErrorAction SilentlyContinue
    if ($dotnet) {
        $packs = Join-Path (Split-Path $dotnet.Source) 'packs/Microsoft.NET.Runtime.Emscripten.*.Python.win-*/*/tools/python.exe'
        $candidates += @(Get-ChildItem -Path $packs -File -ErrorAction SilentlyContinue |
            Sort-Object FullName -Descending | Select-Object -ExpandProperty FullName)
    }
    foreach ($candidate in $candidates) {
        if ($candidate -like "$env:LOCALAPPDATA\Microsoft\WindowsApps\python*.exe") { continue }
        try {
            $version = & $candidate -E -B -c 'import sys; print(sys.version_info.major)' 2>$null
            if ($LASTEXITCODE -eq 0 -and $version -eq '3') { return $candidate }
        } catch { continue }
    }
    throw 'Python 3 non trovato. Installa Python 3 e aggiungi python.exe o py.exe al PATH.'
}
function Invoke-ReferenceChecks([string] $Destination = '') {
    $python = Find-ReferencePython
    Write-Host "Python: $python"
    $checks = @(Get-ChildItem -LiteralPath (Join-Path $root 'tests/reference') -Filter 'check-*.py' -File | Sort-Object Name)
    if ($checks.Count -lt 15) { throw 'Incomplete Python reference suite (minimum 15 checks).' }
    if ($Destination) { New-Item -ItemType Directory -Path $Destination -Force | Out-Null }
    Push-Location $root
    try {
        $results = foreach ($check in $checks) {
            Write-Host "=== $($check.Name) ==="
            if ($Destination) {
                & $python -E -B $check.FullName 2>&1 | Tee-Object -FilePath (Join-Path $Destination ($check.BaseName + '.log')) | Out-Host
            } else {
                & $python -E -B $check.FullName 2>&1 | Out-Host
            }
            $code = $LASTEXITCODE
            if ($code -ne 0) { throw "Reference check failed: $($check.Name) ($code)" }
            "$($check.Name): PASS"
        }
        if ($Destination) { $results | Set-Content -LiteralPath (Join-Path $Destination 'summary.txt') -Encoding UTF8 }
        Write-Host "PYTHON REFERENCE PASS - $($checks.Count)/$($checks.Count)"
    } finally { Pop-Location }
}
if ($ReferenceOnly) {
    if ($MatrixOnly) { throw 'Select only one validation mode.' }
    Invoke-ReferenceChecks
    return
}
$manifest = Join-Path $root 'SHA256SUMS.txt'
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$family = if ($MatrixOnly) { 'matrix-validation' } else { 'crt11-consolidation' }
$output = Join-Path $root "artifacts/$family/$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
$utf8 = New-Object System.Text.UTF8Encoding($false)
function Write-Text([string] $Path, [string] $Text) { [IO.File]::WriteAllText($Path, $Text, $utf8) }
function Hash([string] $Path) { Get-IndustrialFileSha256 -LiteralPath $Path }
function Read-Manifest([string] $Path) {
    $entries = @{}
    foreach ($line in (Get-Content -LiteralPath $Path -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid manifest entry: $line" }
        $digest = $Matches[1]; $relative = $Matches[2]
        if ([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|/)\.\.?(/|$)|[\\:]' -or $entries.ContainsKey($relative)) {
            throw "Invalid manifest path: $relative"
        }
        $entries.Add($relative, $digest)
    }
    return $entries
}
function Confirm-Hashes($Entries, [string] $Directory) {
    foreach ($relative in $Entries.Keys) {
        if ((Hash (Join-Path $Directory $relative)) -ne $Entries[$relative]) { throw "SHA-256 mismatch: $relative" }
    }
}
function Confirm-Source {
    if ((Hash $manifest) -ne $sourceHash) { throw 'Source manifest changed during gate.' }
    Confirm-Hashes $sourceEntries $root
    foreach ($directory in @('src','tests','benchmarks','scripts','docs','screenshot','integrations')) {
        foreach ($file in (Get-ChildItem -LiteralPath (Join-Path $root $directory) -Recurse -File -Force)) {
            $relative = $file.FullName.Substring($root.Length + 1).Replace('\','/')
            if ($relative -match '(^|/)(bin|obj|artifacts|TestResults|\.vs)(/|$)') { continue }
            if (-not $sourceEntries.ContainsKey($relative)) { throw "Untracked project file: $relative. Extract into a clean directory." }
        }
    }
}
function Confirm-Png([string] $Path, [int] $Width = 0, [int] $Height = 0) {
    $bytes = [IO.File]::ReadAllBytes($Path)
    if ($bytes.Length -lt 24 -or [BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid PNG signature: $Path" }
    $image = [System.Drawing.Image]::FromFile($Path, $false)
    try {
        if ($image.Width -le 0 -or $image.Height -le 0 -or $image.RawFormat.Guid -ne [System.Drawing.Imaging.ImageFormat]::Png.Guid) { throw "Invalid PNG: $Path" }
        if (($Width -gt 0 -and $image.Width -ne $Width) -or ($Height -gt 0 -and $image.Height -ne $Height)) { throw "PNG dimensions mismatch: $Path" }
    } finally { $image.Dispose() }
}
function Invoke-MatrixComparison {
    param([string] $Destination, [string] $LibraryHash, [string] $DemoHash)
    # Matrix FIX1 comparison; no modification to the production renderer.
    $matrixRoot = Join-Path $Destination 'matrix-benchmark'
    & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- --benchmark-matrix $matrixRoot 2>&1 |
        Tee-Object -FilePath (Join-Path $Destination 'matrix-benchmark.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Matrix comparison failed.' }
    $matrixRuns = @(Get-ChildItem -LiteralPath $matrixRoot -Directory)
    if ($matrixRuns.Count -ne 1) { throw 'Expected exactly one matrix benchmark run.' }
    $matrix = $matrixRuns[0].FullName
    $matrixRows = @(Import-Csv -LiteralPath (Join-Path $matrix 'matrix-benchmark.csv'))
    if ($matrixRows.Count -ne 72 -or @(Get-ChildItem -LiteralPath $matrix -Filter '*.png' -File).Count -ne 24) { throw 'Incomplete matrix comparison.' }
    $matrixHashes = Read-Manifest (Join-Path $matrix 'SHA256SUMS.txt')
    Confirm-Hashes $matrixHashes $matrix
    $matrixFiles = @(Get-ChildItem -LiteralPath $matrix -File | Where-Object { $_.Name -ne 'SHA256SUMS.txt' })
    if ($matrixHashes.Count -ne 27 -or $matrixFiles.Count -ne 27) { throw 'Incomplete matrix evidence manifest.' }
    foreach ($file in $matrixFiles) { if (-not $matrixHashes.ContainsKey($file.Name)) { throw "Untracked matrix evidence: $($file.Name)" } }
    if (-not (Get-Content -LiteralPath (Join-Path $matrix 'status.txt') -Raw).StartsWith('COMPLETE -')) { throw 'Matrix comparison status incomplete.' }
    $matrixEnvironment = Get-Content -LiteralPath (Join-Path $matrix 'environment.txt')
    if ($matrixEnvironment -notcontains "library_sha256=$($LibraryHash.ToLowerInvariant())" -or $matrixEnvironment -notcontains "demo_sha256=$($DemoHash.ToLowerInvariant())") { throw 'Matrix benchmark assembly mismatch.' }
    foreach ($dpi in @(96,120,144,192)) {
        foreach ($displayCount in @(1,10,50)) {
            foreach ($scenario in @('cached','digit','marquee')) {
                foreach ($mode in @('raster','vector')) {
                    $rows = @($matrixRows | Where-Object { $_.dpi -eq "$dpi" -and $_.displays -eq "$displayCount" -and $_.scenario -eq $scenario -and $_.mode -eq $mode })
                    if ($rows.Count -ne 1 -or $rows[0].frames -ne '60') { throw "Missing matrix case: $dpi/$displayCount/$scenario/$mode" }
                    $row = $rows[0]
                    foreach ($metric in @('mean_ms','median_ms','p95_ms','max_ms','process_cpu_ms','thread_alloc_bytes','bitmap_updates','bitmap_copy_bytes')) {
                        $number = [double]::Parse($row.$metric, [Globalization.CultureInfo]::InvariantCulture)
                        if ([double]::IsNaN($number) -or [double]::IsInfinity($number) -or $number -lt 0) { throw "Invalid matrix metric: $metric" }
                    }
                    if (($mode -eq 'vector' -or $scenario -eq 'cached') -and ([long]$row.bitmap_updates -ne 0 -or [long]$row.bitmap_copy_bytes -ne 0)) { throw 'Unexpected matrix bitmap copy.' }
                    if ($mode -eq 'raster' -and $scenario -ne 'cached') {
                        $updates = [long]$row.bitmap_updates
                        if ($updates -le 0 -or $updates -gt (60*$displayCount) -or $updates % $displayCount -ne 0 -or [long]$row.bitmap_copy_bytes -le 0) { throw 'Unexpected dynamic matrix bitmap updates.' }
                        if ($scenario -eq 'digit' -and $updates -ne (60*$displayCount)) { throw 'Digit update count changed.' }
                    }
                    if ($displayCount -eq 1) { Confirm-Png (Join-Path $matrix "matrix-${dpi}dpi-$scenario-$mode.png") ([int](320*$dpi/96)) ([int](32*$dpi/96)) }
                }
            }
        }
    }
    Write-Host "Matrix CSV and paired PNGs: $matrix"
}
function Invoke-CatalogAudit {
    param([string] $Destination)
    # Audit evidence only: raster density is not actual monitor scaling.
    $auditRoot = Join-Path $Destination 'industrial90-audit'
    New-Item -ItemType Directory -Path $auditRoot | Out-Null
    [xml] $catalogXml = Get-Content -LiteralPath 'src/IndustrialControls.Avalonia.Demo/MainWindow.axaml' -Raw -Encoding UTF8
    $leaves = @($catalogXml.SelectNodes('//*[local-name()="TabItem" and not(descendant::*[local-name()="TabItem"])]'))
    if ($leaves.Count -eq 0) { throw 'No catalog pages in source.' }
    $reviewRows = New-Object 'System.Collections.Generic.List[object]'
    foreach ($size in @(@{W=1520;H=980}, @{W=1180;H=760})) {
        foreach ($dpi in @(96,144,192)) {
            $case = "$($size.W)x$($size.H)-${dpi}dpi"
            $dir = Join-Path $auditRoot $case
            & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- --audit-catalog $dir $size.W $size.H $dpi 2>&1 |
                Tee-Object -FilePath (Join-Path $auditRoot "$case.log") | Out-Host
            if ($LASTEXITCODE -ne 0) { throw "Catalog audit capture failed: $case" }
            $rows = @(Import-Csv -LiteralPath (Join-Path $dir 'pages.tsv') -Delimiter "`t" -Encoding UTF8)
            $parts = @(Import-Csv -LiteralPath (Join-Path $dir 'parts.tsv') -Delimiter "`t" -Encoding UTF8)
            $expected = @{}
            for ($i=0; $i -lt $leaves.Count; $i++) {
                $id = '{0:00}' -f ($i+1)
                $heading = $leaves[$i].GetAttribute('Header')
                $expected.Add("$id-viewport.png", $heading)
                if (@($leaves[$i].SelectNodes('./*[local-name()="ScrollViewer"]')).Count -eq 1) {
                    $expected.Add("$id-content.png", $heading)
                }
            }
            if ($rows.Count -ne $expected.Count -or $parts.Count -eq 0) { throw "Incomplete catalog audit: $case" }
            $seen = @{}
            foreach ($row in $rows) {
                if (-not $expected.ContainsKey($row.file) -or $seen.ContainsKey($row.file) -or $row.heading -cne $expected[$row.file] -or $row.raster_dpi -ne "$dpi" -or $row.file -notlike "$($row.id)-*") { throw "Unexpected catalog row: $case/$($row.file)" }
                $seen.Add($row.file, $true)
                $culture = [Globalization.CultureInfo]::InvariantCulture
                foreach ($field in @('width_dip','height_dip','window_width','window_height','monitor_scale')) {
                    $n = [double]::Parse($row.$field, $culture)
                    if ([double]::IsNaN($n) -or [double]::IsInfinity($n) -or $n -le 0) { throw "Invalid catalog dimension: $case/$field" }
                }
                $w = [int]$row.pixel_width; $h = [int]$row.pixel_height
                if ($w -le 0 -or $h -le 0) { throw "Invalid PNG dimensions: $case" }
                Confirm-Png (Join-Path $dir $row.file) $w $h
            }
            if (@(Get-ChildItem -LiteralPath $dir -Filter '*.png' -File).Count -ne $expected.Count) { throw "Unexpected PNG count: $case" }
            foreach ($part in $parts) {
                if (-not $expected.ContainsKey("$($part.id)-viewport.png")) { throw "Unmapped catalog part: $case" }
            }
            # One pending manual review per verified viewport, with its optional full scroll content.
            foreach ($row in @($rows | Where-Object { $_.file -like '*-viewport.png' })) {
                $content = "$($row.id)-content.png"
                $reviewRows.Add([pscustomobject][ordered]@{
                    configuration = $case; page = $row.id; heading = $row.heading
                    viewport = "$case/$($row.file)"
                    content = $(if ($expected.ContainsKey($content)) { "$case/$content" } else { '' })
                    window_width = $row.window_width; window_height = $row.window_height
                    monitor_scale = $row.monitor_scale; raster_dpi = $row.raster_dpi
                    contrast = 'OPEN'; clipping_overlap = 'OPEN'; hierarchy = 'OPEN'
                    glyphs_fallback = 'OPEN'; parity = 'OPEN'
                    focus_visibility_live = 'OPEN'; action_reachability_live = 'OPEN'; host_narrow_live = 'OPEN'
                    state_without_color = 'OPEN'; live_evidence = ''; reviewer = ''; notes = ''
                })
            }
        }
    }
    if ($reviewRows.Count -ne (6 * $leaves.Count)) { throw 'Incomplete manual review index.' }
    $reviewRows | Export-Csv -LiteralPath (Join-Path $auditRoot 'review.tsv') -Delimiter "`t" -NoTypeInformation -Encoding UTF8
    Write-Text (Join-Path $auditRoot 'review.txt') 'OPEN: compare viewport and scroll content with historical R5/FIX1; actual window size and monitor scale recorded separately. Review clipping, overlap, contrast, numeric states, host fallbacks and DPI on real Windows monitors. G3B: focus_visibility_live, action_reachability_live and host_narrow_live require a separate activated desktop session; state_without_color requires state comparison. Record live evidence and actual DPI in notes, or justified N/A per criterion. Offscreen PNG integrity is not graphic acceptance.'
}
function Initialize-InteractionReview {
    param([string] $Destination, [string] $SourceHash, [string] $LibraryHash, [string] $DemoHash)
    $plan = @(Import-Csv -LiteralPath (Join-Path $root 'docs/M12G_INTERACTION_REVIEW.tsv') -Delimiter "`t" -Encoding UTF8)
    $required = @(foreach ($group in @('G1','G2','G3')) { foreach ($i in 1..6) { '{0}-{1:00}' -f $group,$i } })
    if ($plan.Count -ne $required.Count) { throw 'Incomplete M12G interaction review plan.' }
    foreach ($id in $required) {
        $match = @($plan | Where-Object { $_.id -ceq $id })
        if ($match.Count -ne 1 -or [string]::IsNullOrWhiteSpace($match[0].scope) -or [string]::IsNullOrWhiteSpace($match[0].procedure) -or [string]::IsNullOrWhiteSpace($match[0].expected)) { throw "Invalid interaction review case: $id" }
    }
    $dir = Join-Path $Destination 'interaction-review'
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    $plan | ForEach-Object {
        [pscustomobject][ordered]@{
            id = $_.id; scope = $_.scope; procedure = $_.procedure; expected = $_.expected
            status = 'OPEN'; actual = ''; evidence = ''; reviewer = ''; reviewed_at = ''
            environment = ''; monitor_scale = ''; host_size = ''; notes = ''
            source_manifest_sha256 = $SourceHash; library_sha256 = $LibraryHash; demo_sha256 = $DemoHash
        }
    } | Export-Csv -LiteralPath (Join-Path $dir 'review.tsv') -Delimiter "`t" -NoTypeInformation -Encoding UTF8
    Write-Text (Join-Path $dir 'review.txt') 'OPEN: 18 manual scenario groups; repeat every applicable variant, record actual behavior and evidence. Review a copy; do not edit the original evidence archive. A successful automated gate does not close these rows. PASS requires actual evidence; N/A requires justification. See docs/ACCESSIBILITY.md and industrial90-audit/review.tsv.'
}
function Complete-Evidence {
    param([string] $Message, [string] $ArchiveName)
    Write-Text $status ($Message + "`n")
    $files = @(Get-ChildItem -LiteralPath $output -Recurse -File | ForEach-Object { $_.FullName.Substring($output.Length + 1).Replace('\','/') })
    [Array]::Sort($files, [StringComparer]::Ordinal)
    Write-Text (Join-Path $output 'SHA256SUMS.txt') ((($files | ForEach-Object { "$(Hash (Join-Path $output $_))  $_" }) -join "`n") + "`n")
    $archive = Join-Path $output $ArchiveName
    $paths = @(Get-ChildItem -LiteralPath $output | ForEach-Object { $_.FullName })
    Compress-Archive -LiteralPath $paths -DestinationPath $archive
    Write-Host $Message
    Write-Host "Evidence ZIP: $archive"
}
function Invoke-MatrixOnly {
    & dotnet --info 2>&1 | Tee-Object -FilePath (Join-Path $output 'environment.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'dotnet --info failed.' }
    & dotnet build IndustrialControls.Avalonia.sln -c Release --no-incremental 2>&1 | Tee-Object -FilePath (Join-Path $output 'build.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'Matrix diagnostic build failed.' }
    $testLog = Join-Path $output 'tests.log'
    & dotnet test --project tests/IndustrialControls.Avalonia.Tests/IndustrialControls.Avalonia.Tests.csproj -c Release --no-build --filter-class IndustrialControls.Avalonia.Tests.MatrixRenderingTests --minimum-expected-tests 6 --output Detailed 2>&1 |
        Tee-Object -FilePath $testLog | Out-Host
    $code = $LASTEXITCODE
    Write-Text (Join-Path $output 'tests.exitcode.txt') "$code`n"
    if ($code -ne 0) { throw "Matrix tests failed: $code" }
    $summary = @{}
    foreach ($line in (Get-Content -LiteralPath $testLog)) {
        if ($line -match '^\s*(total|failed|succeeded|skipped):\s*(\d+)\s*$') { $summary[$Matches[1]] = [int]$Matches[2] }
    }
    foreach ($key in @('total','failed','succeeded','skipped')) { if (-not $summary.ContainsKey($key)) { throw "Missing matrix test summary field: $key" } }
    if ($summary.total -lt 6 -or $summary.succeeded -ne $summary.total -or $summary.failed -ne 0 -or $summary.skipped -ne 0) { throw 'Incomplete or unsuccessful MatrixRenderingTests summary.' }
    $library = Join-Path $root 'src/IndustrialControls.Avalonia/bin/Release/net10.0/IndustrialControls.Avalonia.dll'
    $demo = Join-Path $root 'src/IndustrialControls.Avalonia.Demo/bin/Release/net10.0/IndustrialControls.Avalonia.Demo.dll'
    $libraryHash = Hash $library; $demoHash = Hash $demo
    Invoke-MatrixComparison -Destination $output -LibraryHash $libraryHash -DemoHash $demoHash
    if ((Hash $library) -ne $libraryHash -or (Hash $demo) -ne $demoHash) { throw 'Assemblies changed during matrix comparison.' }
    Confirm-Source
    Write-Text (Join-Path $output 'manual-review.txt') 'OPEN: paired PNG review, resize, real monitor DPI, pixel-limit fallback, live UI/compositor performance. No threshold or release acceptance.'
    Complete-Evidence -Message "MATRIX C1 AUTOMATED PASS - $($summary.total) targeted tests, 0 failed, 0 skipped; 72 measurements and 24 paired PNGs. Manual review pending; cumulative gate not executed." -ArchiveName 'matrix-evidence.zip'
}
Write-Text $status 'INCOMPLETE - CRT11 FIX1 C1'
$oldLanguage = $env:DOTNET_CLI_UI_LANGUAGE
Push-Location $root
try {
    $sourceHash = Hash $manifest
    $sourceEntries = Read-Manifest $manifest
    if ($sourceEntries.ContainsKey('SHA256SUMS.txt') -or -not $sourceEntries.ContainsKey('scripts/internal/validate-evidence.ps1')) { throw 'Unexpected source manifest.' }
    Confirm-Source
    Write-Text (Join-Path $output 'input-manifest.sha256') ($sourceHash + "`n")
    $env:DOTNET_CLI_UI_LANGUAGE = 'en-US'
    Add-Type -AssemblyName System.Drawing
    if ($MatrixOnly) { Invoke-MatrixOnly; return }
    Invoke-ReferenceChecks -Destination (Join-Path $output 'reference')
    Confirm-Source

    # Registration is all-or-nothing. C1 can be validated before the real PNG is imported,
    # but a staged run cannot be mistaken for the final catalog acceptance.
    [xml] $demo = Get-Content -LiteralPath 'src/IndustrialControls.Avalonia.Demo/MainWindow.axaml' -Raw -Encoding UTF8
    $tags = @($demo.SelectNodes('//*[@Tag]') | ForEach-Object { $_.GetAttribute('Tag') })
    if (($tags | Sort-Object -Unique).Count -ne $tags.Count -or $tags -contains 'Catalog') { throw 'Duplicate or reserved catalog tags.' }
    $guide = Get-Content -LiteralPath 'docs/CONTROL_GUIDE.md' -Raw -Encoding UTF8
    $registration = [ordered]@{}
    foreach ($item in @(@{Name='CommandConfirmButton'; Panel='ConfirmDemoPanel'}, @{Name='KeySwitch'; Panel='KeySwitchDemoPanel'}, @{Name='StackLight'; Panel='StackLightDemoPanel'}, @{Name='EquipmentIndicator'; Panel='EquipmentDemoPanel'}, @{Name='CrtTerminal'; Panel='CrtDemoPanel'})) {
        $name = $item.Name; $panel = $item.Panel
        $registered = $tags -contains $name
        $panels = @($demo.SelectNodes('//*[@*[local-name()="Name"]="' + $panel + '"]'))
        if ($panels.Count -ne 1 -or ($registered -ne ($panels[0].GetAttribute('Tag') -eq $name))) { throw "Unexpected panel registration: $name" }
        $pngRelative = "screenshot/controls/$name.png"
        if ($registered -ne $guide.Contains("](../$pngRelative)") -or $registered -ne $sourceEntries.ContainsKey($pngRelative) -or $registered -ne (Test-Path -LiteralPath $pngRelative -PathType Leaf)) { throw "Incomplete catalog registration: $name" }
        $registration.Add($name, $(if ($registered) { 'REGISTERED' } else { 'STAGED' }))
    }
    $registeredCount = @($registration.Values | Where-Object { $_ -eq 'REGISTERED' }).Count
    if ($tags.Count -ne (46 + $registeredCount)) { throw 'Unexpected M17 catalog size.' }
    $catalogState = ($registration.Keys | ForEach-Object { "$_=$($registration[$_])" }) -join '; '
    Write-Text (Join-Path $output 'catalog-state.txt') ($catalogState + "`n")

    # Same full Release package/consumer pipeline as earlier milestones. No publication.
    $packageRuns = Join-Path $root 'artifacts/m10-package-validation'
    $previousRuns = @(Get-ChildItem -LiteralPath $packageRuns -Directory -ErrorAction SilentlyContinue | ForEach-Object { $_.Name })
    $gateLog = Join-Path $output 'cumulative.log'
    & (Join-Path $PSHOME 'powershell.exe') -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'validate.ps1') -DetailedTests 2>&1 |
        Tee-Object -FilePath $gateLog | Where-Object { $_ -notmatch '^\s*(passed |  from )' } | Out-Host
    $code = $LASTEXITCODE
    Write-Text (Join-Path $output 'cumulative.exitcode.txt') "$code`n"
    if ($code -ne 0) { throw "Cumulative gate failed: $code. See $gateLog." }
    Confirm-Source
    $newRuns = @(Get-ChildItem -LiteralPath $packageRuns -Directory | Where-Object { $previousRuns -notcontains $_.Name })
    if ($newRuns.Count -ne 1) { throw 'Expected exactly one new package validation run.' }
    $packageRun = $newRuns[0].FullName
    if ((Get-Content -LiteralPath (Join-Path $packageRun 'source-manifest.sha256') -Raw).Trim() -ne $sourceHash) { throw 'Package gate source mismatch.' }
    if (-not (Get-Content -LiteralPath (Join-Path $packageRun 'status.txt') -Raw).StartsWith('PASSED -')) { throw 'Package gate not passed.' }
    Copy-Item -LiteralPath (Join-Path $packageRun 'packages.sha256') -Destination $output
    Copy-Item -LiteralPath (Join-Path $packageRun 'environment.log') -Destination $output
    foreach ($logName in @('tests.log','build.log','package.log','consumer.log')) {
        Copy-Item -LiteralPath (Join-Path $packageRun $logName) -Destination $output
    }
    $packageHashes = Read-Manifest (Join-Path $output 'packages.sha256')
    if ($packageHashes.Count -ne 2 -or -not $packageHashes.ContainsKey('IndustrialControls.Avalonia.1.2.0-dev.1.nupkg') -or -not $packageHashes.ContainsKey('IndustrialControls.Avalonia.1.2.0-dev.1.snupkg')) { throw 'Unexpected package evidence set.' }
    Confirm-Hashes $packageHashes (Join-Path $root 'artifacts/packages')

    # Read the actual MTP result, not the expected test count. Verify the complete
    # focused coverage against C1's existing launcher as well as cumulative total.
    $log = Get-Content -LiteralPath (Join-Path $packageRun 'tests.log')
    $summary = @{}
    foreach ($line in $log) {
        if ($line -match '^\s*(total|failed|succeeded|skipped):\s*(\d+)\s*$') { $summary[$Matches[1]] = [int]$Matches[2] }
    }
    foreach ($key in @('total','failed','succeeded','skipped')) { if (-not $summary.ContainsKey($key)) { throw "Missing MTP summary field: $key" } }
    if ($summary.total -lt 2860 -or $summary.succeeded -ne $summary.total -or $summary.failed -ne 0 -or $summary.skipped -ne 0) { throw 'Incomplete or unsuccessful cumulative MTP summary.' }
    # Canonical focused minima (not measured results). Update here as new classes are added.
    $expected = [ordered]@{
        M12F4CGaugeReadoutTests = 31
        M12A5DeviationGaugeTests = 26
        M12A6GaugeAvailabilityTests = 10
        M12C1VisualContractTests = 8
        M12C2GaugeTests = 20
        M4GaugeContractTests = 13
        M12F4BSevenSegmentTests = 27
        M9SevenSegmentTests = 39
        M12C4SevenSegmentTests = 29
        M12F4APaletteTests = 19
        M12F3AutomationMetadataTests = 13
        M10PidFaceplatePresentationTests = 15
        M11IndustrialKnobPresentationTests = 19
        M11IndustrialKnobFeedbackTests = 24
        M9LedMatrixFontTests = 17
        IndustrialDiagramTests = 16
        M12G1ADiagramInputTests = 34
        M12G2AOperatorIncrementTests = 38
        M12G2COperatorLifecycleTests = 8
        M12G3AAccessibilityTests = 13
        M10CounterDisplayTests = 25
        M12C5TechnicalGlyphTests = 16
        M8ReleaseContractTests = 10
        M12F4DRadialReadoutTests = 9
        M12A2RadialGaugeBandsTests = 33
        M12F4EPushButtonLensTests = 20
        M12B4IlluminatedPushButtonTests = 10
        M12A1IndustrialLampTests = 11
        OperatorAndLifecycleTests = 8
        M8LampsAndLedVisualContractTests = 8
        M9TankDisplayTests = 38
        M9ValveIndicatorTests = 38
        M12C7OptionalTankThresholdTests = 32
        M12F4F1VesselReadoutTests = 15
        M9IndustrialSliderTests = 37
        M9IndustrialSliderCommandTests = 47
        M12B2OperatorCoercionTests = 27
        M5OperatorControlContractTests = 14
        M12F4F2OperatorReadoutTests = 16
        M12A4IndicatorAvailabilityTests = 14
        M10PermissivePanelTests = 24
        M6TrendAndScreenContractTests = 17
        M12F4F3StatusReadoutTests = 22
        M12F4F3StandardMatrixTests = 12
        M12F4F4ReadoutProtectionTests = 5
        M9IndustrialSwitchTests = 49
        M12B5BistableSwitchTests = 34
        M12F2SharedAlarmStateTests = 12
        M12A3BacklitAlarmTests = 5
        M12B3AlarmOwnershipTests = 5
        M7AlarmAndStaticPanelContractTests = 26
        M12F4F5SwitchAlarmReadoutTests = 8
        M12C8IndustrialScreenTests = 15
        M12F4F6ScreenReadoutTests = 4
        M12F4G1ReadoutResourcesTests = 11
        M12F4G2AVesselResourcesTests = 13
        M12F4G2BPermissiveResourcesTests = 12
        M12F4G2CPidResourcesTests = 15
        M12F4G2DOperatorResourcesTests = 24
        M12F4G3AMatrixResourceAuditTests = 34
        M12F5B1GraphicsOwnershipTests = 16
        M12F5B2GraphicsOwnershipTests = 14
        M13A2CommandConfirmModelTests = 38
        M13B1CommandConfirmFaceTests = 13
        StableReleaseContractTests = 6
        M13B2CommandConfirmButtonTests = 22
        M13C1CommandConfirmDemoTests = 5
        M14A2KeySwitchModelTests = 59
        M14B1KeySwitchFaceTests = 39
        M14B2KeySwitchTests = 24
        M14C1KeySwitchDemoTests = 6
        M15A2StackLightModelTests = 59
        M15B1StackLightFaceTests = 38
        M15B2StackLightTests = 38
        M15C1StackLightDemoTests = 8
        M16A2EquipmentModelTests = 84
        M16B1EquipmentFaceTests = 85
        M16B2EquipmentIndicatorTests = 12
        M16C1EquipmentDemoTests = 7
        CRT02TerminalBufferTests = 63
        CRT03TextRendererTests = 27
        CRT04FaceTests = 15
        CRT05ShaderProbeTests = 9
        CRT06OpticsTests = 22
        CRT06AOpticalPlanTests = 13
        CRT09TerminalTests = 9
        CRT10PublicTerminalTests = 8
        CRT11CatalogTests = 3
        HorizontalSelectorTests = 8
        M12H1LiveProbeTests = 6
        MatrixRenderingTests = 6
    }
    if ( $expected.Count -ne 91 -or ($expected.Values | Measure-Object -Sum).Sum -ne 1956) { throw 'Unexpected M12H1B focused coverage baseline.' }
    $results = foreach ($class in $expected.Keys) {
        $pattern = '^\s*passed IndustrialControls\.Avalonia\.Tests\.' + [regex]::Escape($class) + '\.'
        $count = @($log -match $pattern).Count
        if ($count -lt $expected[$class]) { throw "$class coverage incomplete: $count passed, expected $($expected[$class])." }
        "$class : $count passed (minimum $($expected[$class]))"
    }
    $markers = @('M12B6 PUBLIC API SMOKE PASSED: PID local cancellation',
        'M12D3 PUBLIC API SMOKE PASSED: TrendChart cursor window and explicit clock origin',
        'M12E5 PUBLIC API SMOKE PASSED: Oscilloscope timed Single and legacy',
        'M13C2 PUBLIC API SMOKE PASSED: CommandConfirmButton',
        'M14C2 PUBLIC API SMOKE PASSED: KeySwitch',
        'M15C2 PUBLIC API SMOKE PASSED: StackLight',
        'M16C2 PUBLIC API SMOKE PASSED: EquipmentIndicator',
        'CRT11 PUBLIC API SMOKE PASSED: CrtTerminal',
        'PACKAGE CONTENT PASSED: IndustrialControls.Avalonia.1.2.0-dev.1.nupkg',
        'SYMBOL PACKAGE PASSED: IndustrialControls.Avalonia.1.2.0-dev.1.snupkg',
        'PACKAGE CONSUMER PASSED: 1.2.0-dev.1','1.2.0-dev.1 VALIDATION PASSED')
    $fullLog = Get-Content -LiteralPath $gateLog -Raw
    foreach ($marker in $markers) { if (-not $fullLog.Contains($marker)) { throw "Missing gate marker: $marker" } }
    Write-Text (Join-Path $output 'tests-summary.txt') ((@("total: $($summary.total)","succeeded: $($summary.succeeded)","failed: $($summary.failed)","skipped: $($summary.skipped)") + $results) -join "`n")

    # All five macros use the same validated Release assemblies. No second build.
    $libraryHash = Hash (Join-Path $root 'src/IndustrialControls.Avalonia/bin/Release/net10.0/IndustrialControls.Avalonia.dll')
    $demoHash = Hash (Join-Path $root 'src/IndustrialControls.Avalonia.Demo/bin/Release/net10.0/IndustrialControls.Avalonia.Demo.dll')
    $catalog = Join-Path $output 'catalog'
    New-Item -ItemType Directory -Path $catalog | Out-Null
    $plans = @(
        @{Name='CommandConfirmButton'; Preview='--render-m13b1'; Live='--render-m13c1'; Widths=@(280,360,480); Scenarios=@('ready','armed','unavailable','dispatching','blocked','long-reason')},
        @{Name='KeySwitch'; Preview='--render-m14b1'; Live='--render-m14c1'; Widths=@(340,360,480); Scenarios=@('two-local','two-remote','three-local','three-maint','three-remote','blocked','no-auth','key-out','key-unknown','no-data','bad-signal','invalid-cfg','unavailable','long-reason','custom-label')},
        @{Name='StackLight'; Preview='--render-m15b1'; Live='--render-m15c1'; Orientations=@('Vertical','Horizontal'); Scenarios=@('one','two','approved-three','four','five','long-label','no-legend')},
        @{Name='EquipmentIndicator'; Preview='--render-m16b1'; Live='--render-m16c1'; Scenarios=@('motor-running','pump-stopped','fan-starting','motor-fault','pump-uncertain','fan-unavailable','overflow','hidden-speed','long-title')}
    )
    foreach ($plan in $plans) {
        $name = $plan.Name
        $previewRoot = Join-Path $output "preview-$name"
        & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- $plan.Preview $previewRoot 2>&1 |
            Tee-Object -FilePath (Join-Path $output "preview-$name.log") | Out-Host
        $code = $LASTEXITCODE
        if ($code -ne 0) { throw "Preview capture failed: $name ($code)" }
        $previewRuns = @(Get-ChildItem -LiteralPath $previewRoot -Directory)
        if ($previewRuns.Count -ne 1) { throw "Expected exactly one preview run: $name" }
        $preview = $previewRuns[0].FullName
        $previewHashes = Read-Manifest (Join-Path $preview 'SHA256SUMS.txt')
        $previewFiles = @(Get-ChildItem -LiteralPath $preview -File | Where-Object { $_.Name -ne 'SHA256SUMS.txt' } | ForEach-Object { $_.Name })
        $expectedFiles = if ($name -eq 'EquipmentIndicator') { 6 } elseif ($name -eq 'StackLight') { 9 } else { 12 }
        if ($previewHashes.Count -ne $expectedFiles -or $previewFiles.Count -ne $expectedFiles) { throw "Incomplete preview evidence: $name" }
        foreach ($file in $previewFiles) { if (-not $previewHashes.ContainsKey($file)) { throw "Untracked preview file: $file" } }
        Confirm-Hashes $previewHashes $preview
        $previewSummary = Get-Content -LiteralPath (Join-Path $preview 'summary.txt') -Raw
        if ($previewSummary -notmatch "(?m)^library_sha256=$libraryHash\r?$" -or $previewSummary -notmatch "(?m)^demo_sha256=$demoHash\r?$") { throw "Preview assembly hashes differ: $name" }
        $geometry = @(Import-Csv -LiteralPath (Join-Path $preview 'geometry.tsv') -Delimiter "`t")
        $captures = @(Import-Csv -LiteralPath (Join-Path $preview 'captures.tsv') -Delimiter "`t")
        if ($name -eq 'EquipmentIndicator') {
            if ($geometry.Count -ne 9 -or $captures.Count -ne 3 -or $previewSummary -notmatch '(?m)^geometry_pass=True\r?$') { throw 'Incomplete EquipmentIndicator preview matrix.' }
            $kinds = @{'motor-running'='Motor'; 'pump-stopped'='Pump'; 'fan-starting'='Fan'; 'motor-fault'='Motor'; 'pump-uncertain'='Pump'; 'fan-unavailable'='Fan'; overflow='Motor'; 'hidden-speed'='Pump'; 'long-title'='Fan'}
            foreach ($scenario in $plan.Scenarios) {
                $rows = @($geometry | Where-Object { $_.scenario -eq $scenario })
                if ($rows.Count -ne 1) { throw "Missing or duplicate equipment geometry: $scenario" }
                $row = $rows[0]
                $w = [double]::Parse($row.width, [Globalization.CultureInfo]::InvariantCulture)
                $h = [double]::Parse($row.height, [Globalization.CultureInfo]::InvariantCulture)
                if ($row.kind -ne $kinds[$scenario] -or $w -le 0 -or $h -le 0 -or $row.contained -ne 'True' -or $row.matrix_capacity -ne 'True' -or $row.passive -ne 'True' -or $row.semantic -ne 'True') { throw "Equipment geometry failure: $scenario" }
            }
            foreach ($dpi in @(96,144,192)) {
                $file = "EquipmentIndicator-${dpi}dpi.png"
                $rows = @($captures | Where-Object { $_.dpi -eq "$dpi" -and $_.file -eq $file })
                if ($rows.Count -ne 1 -or -not $previewHashes.ContainsKey($file)) { throw "Missing capture: $file" }
                $w = [int]$rows[0].pixel_width; $h = [int]$rows[0].pixel_height
                if ($w -le 0 -or $h -le 0) { throw "Invalid raster size: $file" }
                Confirm-Png (Join-Path $preview $file) $w $h
            }
        } elseif ($name -eq 'StackLight') {
            if ($geometry.Count -ne 14 -or $captures.Count -ne 6) { throw 'Incomplete StackLight preview matrix.' }
            $counts = @{one=1; two=2; 'approved-three'=3; four=4; five=5; 'long-label'=1; 'no-legend'=2}
            foreach ($orientation in $plan.Orientations) {
                foreach ($scenario in $plan.Scenarios) {
                    $rows = @($geometry | Where-Object { $_.orientation -eq $orientation -and $_.scenario -eq $scenario })
                    if ($rows.Count -ne 1) { throw "Missing or duplicate StackLight geometry: $orientation/$scenario" }
                    $row = $rows[0]
                    if ([int]$row.count -ne $counts[$scenario] -or $row.contained -ne 'True' -or $row.legend_complete -ne 'True' -or $row.passive -ne 'True' -or $row.mechanical_size -ne 'True') { throw "StackLight geometry failure: $orientation/$scenario" }
                }
                foreach ($dpi in @(96,144,192)) {
                    $file = "StackLight-$($orientation.ToLowerInvariant())-${dpi}dpi.png"
                    $rows = @($captures | Where-Object { $_.orientation -eq $orientation -and $_.dpi -eq "$dpi" -and $_.file -eq $file })
                    if ($rows.Count -ne 1 -or -not $previewHashes.ContainsKey($file)) { throw "Missing capture: $file" }
                    $w = [int]$rows[0].pixel_width; $h = [int]$rows[0].pixel_height
                    if ($w -le 0 -or $h -le 0) { throw "Invalid raster size: $file" }
                    Confirm-Png (Join-Path $preview $file) $w $h
                }
            }
        } else {
            if ($geometry.Count -ne ($plan.Widths.Count * $plan.Scenarios.Count) -or $captures.Count -ne 9) { throw "Incomplete preview geometry/capture matrix: $name" }
            foreach ($width in $plan.Widths) {
                foreach ($scenario in $plan.Scenarios) {
                    $rows = @($geometry | Where-Object { $_.width_dip -eq "$width" -and $_.scenario -eq $scenario })
                    if ($rows.Count -ne 1) { throw "Missing or duplicate geometry: $name/$width/$scenario" }
                    $row = $rows[0]
                    if ($row.contained -ne 'True' -or $row.nonoverlap -ne 'True') { throw "Preview containment failure: $name/$width/$scenario" }
                    if ($name -eq 'CommandConfirmButton') {
                        if ($row.status_mode -ne 'matrix' -or $row.full_status -ne 'True') { throw "Confirmation matrix failure: $width/$scenario" }
                    } else {
                        $mode = if ($scenario -eq 'custom-label') { 'text' } else { 'matrix' }
                        if ($row.position_mode -ne $mode -or $row.position_full -ne 'True' -or $row.status_full -ne 'True' -or $row.passive -ne 'True') { throw "KeySwitch matrix/passivity failure: $width/$scenario" }
                    }
                }
                foreach ($dpi in @(96,144,192)) {
                    $file = "$name-${width}dip-${dpi}dpi.png"
                    $rows = @($captures | Where-Object { $_.width_dip -eq "$width" -and $_.dpi -eq "$dpi" -and $_.file -eq $file })
                    if ($rows.Count -ne 1 -or -not $previewHashes.ContainsKey($file)) { throw "Missing capture: $file" }
                    $w = [int]$rows[0].pixel_width; $h = [int]$rows[0].pixel_height
                    if ($w -le 0 -or $h -le 0) { throw "Invalid raster size: $file" }
                    Confirm-Png (Join-Path $preview $file) $w $h
                }
            }
        }
        $liveRoot = Join-Path $output "live-$name"
        New-Item -ItemType Directory -Path $liveRoot | Out-Null
        & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- $plan.Live $liveRoot 2>&1 |
            Tee-Object -FilePath (Join-Path $output "live-$name.log") | Out-Host
        $code = $LASTEXITCODE
        if ($code -ne 0) { throw "Live catalog capture failed: $name ($code)" }
        $png = Join-Path $liveRoot "$name.png"
        if (@(Get-ChildItem -LiteralPath $liveRoot -File).Count -ne 1) { throw "Unexpected live catalog file set: $name" }
        Confirm-Png $png
        Move-Item -LiteralPath $png -Destination $catalog
        Remove-Item -LiteralPath $liveRoot
    }
    # Real CRT09 regression frames plus the actual new MainWindow page; no second build.
    $crtPreview = Join-Path $output 'crt-preview'
    & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- --render-crt09 $crtPreview 2>&1 |
        Tee-Object -FilePath (Join-Path $output 'crt-preview.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'CRT regression capture failed.' }
    if (@(Get-ChildItem -LiteralPath $crtPreview -Filter '*.png' -File).Count -ne 2) { throw 'Expected two CRT regression PNGs.' }
    foreach ($name in @('terminal.png','typed.png')) { Confirm-Png (Join-Path $crtPreview $name) 712 576 }
    $crtLive = Join-Path $output 'live-CrtTerminal'
    & dotnet run --project src/IndustrialControls.Avalonia.Demo -c Release --no-build -- --render-crt11 $crtLive 2>&1 |
        Tee-Object -FilePath (Join-Path $output 'live-CrtTerminal.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'CRT catalog capture failed.' }
    if (@(Get-ChildItem -LiteralPath $crtLive -File).Count -ne 1) { throw 'Unexpected CRT live capture set.' }
    Confirm-Png (Join-Path $crtLive 'CrtTerminal.png')
    Move-Item -LiteralPath (Join-Path $crtLive 'CrtTerminal.png') -Destination $catalog
    Remove-Item -LiteralPath $crtLive

    # Managed benchmark: same validated Release library, no GPU performance claim.
    $bench = Join-Path $output 'crt-benchmark'
    & dotnet run --project benchmarks/IndustrialControls.Avalonia.Benchmarks -c Release --no-build -- --crt06a $bench 2>&1 |
        Tee-Object -FilePath (Join-Path $output 'crt-benchmark.log') | Out-Host
    if ($LASTEXITCODE -ne 0) { throw 'CRT managed benchmark failed.' }
    $benchRows = @(Import-Csv -LiteralPath (Join-Path $bench 'benchmark.csv'))
    $setups = @(Import-Csv -LiteralPath (Join-Path $bench 'setup.csv'))
    if ($benchRows.Count -ne 24 -or $setups.Count -ne 3) { throw 'Incomplete CRT benchmark matrix.' }
    foreach ($profile in @('Neutral','Fast','Vignette')) {
        if (@($setups | Where-Object { $_.profile -eq $profile }).Count -ne 1) { throw "Missing CRT benchmark setup: $profile" }
        foreach ($backend in @('CRT06','Plan')) {
            foreach ($rate in @(0,10,30,60)) {
                $scenario = if ($rate -eq 0) { 'compose' } else { 'scroll_pipeline' }
                $rows = @($benchRows | Where-Object { $_.profile -eq $profile -and $_.backend -eq $backend -and $_.scenario -eq $scenario -and $_.target_lines_s -eq "$rate" })
                if ($rows.Count -ne 1) { throw "Missing CRT benchmark measurement: $profile/$backend/$rate" }
                $p95 = [double]::Parse($rows[0].p95_ms, [Globalization.CultureInfo]::InvariantCulture)
                if ([double]::IsNaN($p95) -or [double]::IsInfinity($p95) -or $p95 -lt 0) { throw 'Invalid CRT benchmark p95.' }
            }
        }
    }
    $benchEnvironment = Get-Content -LiteralPath (Join-Path $bench 'environment.txt')
    if ($benchEnvironment -notcontains "library_sha256=$($libraryHash.ToLowerInvariant())") { throw 'CRT benchmark library hash mismatch.' }
    Invoke-MatrixComparison -Destination $output -LibraryHash $libraryHash -DemoHash $demoHash
    Invoke-CatalogAudit -Destination $output
    Initialize-InteractionReview -Destination $output -SourceHash $sourceHash -LibraryHash $libraryHash -DemoHash $demoHash
    Write-Text (Join-Path $output 'manual-review.txt') "OPEN: interaction-review/review.tsv (18 G1/G2/G3 manual scenario groups); F5 runtime graphics ownership, pixel parity and allocation review; B7/G3B review.tsv (all page/configuration rows, live focus/action/host evidence open); visual acceptance of five live panels; Windows UI Automation/Inspect (name and HelpText, scrollback, input opt-in); live performance, matrix paired PNG review, resize, real monitor DPI and pixel-limit fallback; registration of genuine catalog screenshots; no publication or release. Review benchmark p95/allocations/late updates separately; 5 ms is a candidate target, not an automatic pass threshold."
    if ((Hash (Join-Path $root 'src/IndustrialControls.Avalonia/bin/Release/net10.0/IndustrialControls.Avalonia.dll')) -ne $libraryHash -or (Hash (Join-Path $root 'src/IndustrialControls.Avalonia.Demo/bin/Release/net10.0/IndustrialControls.Avalonia.Demo.dll')) -ne $demoHash) { throw 'Release assemblies changed during capture.' }
    Write-Text (Join-Path $catalog 'input-manifest.sha256') ($sourceHash + "`n")
    Write-Text (Join-Path $catalog 'captures.sha256') ((@('CommandConfirmButton.png','KeySwitch.png','StackLight.png','EquipmentIndicator.png','CrtTerminal.png') | ForEach-Object { "$(Hash (Join-Path $catalog $_))  $_" }) -join "`n")
    Confirm-Source

    $message = "CRT11 AUTOMATED PASS - $($summary.total) passed, 0 failed, 0 skipped; $catalogState; 86 geometry rows (M13-M16), 34 real PNGs, 24 managed CRT benchmark measurements, 72 matrix measurements and 24 paired matrix PNGs. Python reference checks passed; six catalog audit configurations captured; 18 manual interaction scenario groups OPEN, F5 rendering/ownership/performance review and visual acceptance pending (B7 OPEN)."
    if ($registeredCount -ne 5) { $message += ' Catalog import and final registered-source gate also pending.' }
    Complete-Evidence -Message $message -ArchiveName 'crt11-evidence.zip'
} catch {
    foreach ($name in @('crt11-evidence.zip','matrix-evidence.zip','SHA256SUMS.txt')) {
        $incomplete = Join-Path $output $name
        if (Test-Path -LiteralPath $incomplete) { Remove-Item -LiteralPath $incomplete -Force }
    }
    Write-Text $status "FAILED OR INCOMPLETE - $($_.Exception.Message)`n"
    throw
} finally {
    $env:DOTNET_CLI_UI_LANGUAGE = $oldLanguage
    Pop-Location
    Write-Host "Evidence: $output"
}
