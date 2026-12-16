$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$projectPath = Join-Path $root 'src\IndustrialControls.Avalonia\IndustrialControls.Avalonia.csproj'
$packageDirectory = Join-Path $root 'artifacts\packages'

$versionNode = Select-Xml `
    -Path $projectPath `
    -XPath '/Project/PropertyGroup/Version' |
    Select-Object -First 1

$packageIdNode = Select-Xml `
    -Path $projectPath `
    -XPath '/Project/PropertyGroup/PackageId' |
    Select-Object -First 1

if ($null -eq $versionNode -or
    $null -eq $packageIdNode) {
    throw 'Package metadata not found in the library project.'
}

$expectedVersion = $versionNode.Node.InnerText
$packageId = $packageIdNode.Node.InnerText
$packageName = "$packageId.$expectedVersion.nupkg"
$packagePath = Join-Path $packageDirectory $packageName

if (-not (Test-Path -LiteralPath $packagePath)) {
    throw "Expected NuGet package not found: $packageName"
}

Add-Type -AssemblyName System.IO.Compression.FileSystem

$archive = [System.IO.Compression.ZipFile]::OpenRead($packagePath)

try {
    $entries = @(
        $archive.Entries |
        ForEach-Object {
            $_.FullName.Replace('\', '/')
        }
    )

    $requiredEntries = @(
        "$packageId.nuspec",
        'README.md',
        'CHANGELOG.md',
        'docs/PACKAGE_USAGE.md',
        'docs/CONTROL_GUIDE.md',
        'docs/VALIDATION_STATUS.md',
        'docs/M12F4B_SEVEN_SEGMENT.md',
        'docs/M12F4C_GAUGE_COMPARISON.md',
        'docs/M12F4D_RADIAL_READOUT.md',
        'docs/M12F4E_PUSHBUTTON_LENS.md',
        'docs/M12F4F1_VESSEL_READOUT.md',
        'docs/M12F4F2_OPERATOR_READOUT.md',
        'docs/M12F4F3_STATUS_READOUT.md',
        'docs/M12F4G1_READOUT_RESOURCES.md',
        'docs/M12F4G2A_VESSEL_RESOURCES.md',
        'docs/M13C1_COMMAND_CONFIRM_DEMO.md',
        'docs/M12E_OSCILLOSCOPE_SPEC.md',
        'docs/PUBLIC_API.md',
        'docs/ACCESSIBILITY.md',
        'docs/DEMO_CATALOG.md',
        'docs/CONTROL_CATALOG.md',
        'docs/PERFORMANCE.md',
        'docs/PROCESS_DIAGRAM.md',
        'docs/RELEASE_CHECKLIST.md',
        'docs/LED_MATRIX_FONT.md',
        'docs/LED_MATRIX_FONT.png',
        'docs/M9_INSTRUMENTS.md',
        'docs/M9_VALIDATION.md',
        'docs/M10_BIT_FIELD.md',
        'docs/M10_STATE_TIMELINE.md',
        'docs/M10_PERMISSIVE_PANEL.md',
        'docs/M10_COUNTER_DISPLAY.md',
        'docs/M10_ANALYSIS_CHART.md',
        'docs/M10_PID_FACEPLATE.md',
        'docs/M10_VALIDATION.md',
        'docs/M11_INDUSTRIAL_KNOB.md',
        'screenshot/01-foundation.png',
        'screenshot/02-lamps-and-led.png',
        'screenshot/03-gauges.png',
        'screenshot/04-operator-controls.png',
        'screenshot/05-trends-and-screens.png',
        'screenshot/06-alarm-indicators.png',
        'screenshot/07-static-and-release.png',
        'screenshot/08-architecture-diagram.png',
        'lib/net10.0/IndustrialControls.Avalonia.dll',
        'lib/net10.0/IndustrialControls.Avalonia.xml'
    )

    $readme = Get-Content -LiteralPath (Join-Path $root 'README.md') -Raw -Encoding UTF8
    $images = [regex]::Matches($readme, '!\[[^\]]*\]\((screenshot/controls/[^)]+\.png)\)')
    foreach ($image in $images) {
        $requiredEntries += $image.Groups[1].Value
    }

    # Full gallery moved to docs/CONTROL_GUIDE.md; retain complete package coverage.
    $gallery = Get-Content -LiteralPath (Join-Path $root 'docs/CONTROL_GUIDE.md') -Raw -Encoding UTF8
    $galleryImages = [regex]::Matches($gallery, '!\[[^\]]*\]\(\.\./(screenshot/controls/[^)]+\.png)\)')
    if ($galleryImages.Count -eq 0) { throw 'Control guide has no catalog PNG references.' }
    foreach ($image in $galleryImages) {
        $requiredEntries += $image.Groups[1].Value
    }
    [xml] $demo = Get-Content -LiteralPath (Join-Path $root 'src/IndustrialControls.Avalonia.Demo/MainWindow.axaml') -Raw -Encoding UTF8
    $tags = @($demo.SelectNodes('//*[@Tag]') | ForEach-Object { $_.GetAttribute('Tag') })
    if (($tags | Sort-Object -Unique).Count -ne $tags.Count) { throw 'Duplicate catalog capture tags.' }
    foreach ($tag in @($tags + 'Catalog')) {
        $imagePath = "screenshot/controls/$tag.png"
        if (-not $gallery.Contains("](../$imagePath)")) { throw "Control guide missing catalog image: $imagePath" }
        $requiredEntries += $imagePath
    }

    foreach ($entry in $requiredEntries) {
        if ($entries -notcontains $entry) {
            throw "Package entry missing: $entry"
        }
    }

    $nuspecEntry = $archive.GetEntry(
        "$packageId.nuspec"
    )

    if ($null -eq $nuspecEntry) {
        throw 'NuSpec entry not found.'
    }

    $stream = $nuspecEntry.Open()
    $reader = New-Object System.IO.StreamReader($stream)

    try {
        [xml] $nuspec = $reader.ReadToEnd()
    }
    finally {
        $reader.Dispose()
        $stream.Dispose()
    }

    $actualVersion =
        [string] $nuspec.package.metadata.version

    if ($actualVersion -ne $expectedVersion) {
        throw "NuSpec version mismatch: expected $expectedVersion, actual $actualVersion"
    }

    Write-Output "PACKAGE CONTENT PASSED: $packageName"
}
finally {
    $archive.Dispose()
}

$symbolName = "$packageId.$expectedVersion.snupkg"
$symbolPath = Join-Path $packageDirectory $symbolName
if (-not (Test-Path -LiteralPath $symbolPath)) {
    throw "Expected symbol package not found: $symbolName"
}
$symbols = [System.IO.Compression.ZipFile]::OpenRead($symbolPath)
try {
    if ($null -eq $symbols.GetEntry('lib/net10.0/IndustrialControls.Avalonia.pdb')) {
        throw 'Portable PDB missing from symbol package.'
    }
    Write-Output "SYMBOL PACKAGE PASSED: $symbolName"
} finally {
    $symbols.Dispose()
}
