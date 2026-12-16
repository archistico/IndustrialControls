param([switch] $DetailedTests)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'file-sha256.ps1')
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$project = Join-Path $root 'src\IndustrialControls.Avalonia\IndustrialControls.Avalonia.csproj'
$version = (Select-Xml -Path $project -XPath '/Project/PropertyGroup/Version').Node.InnerText
$packageId = (Select-Xml -Path $project -XPath '/Project/PropertyGroup/PackageId').Node.InnerText
if ($version -ne '1.2.0-dev.1' -or $packageId -ne 'IndustrialControls.Avalonia') {
    throw 'Unexpected release candidate identity. Review the gate before packing.'
}
$run = (Get-Date -Format 'yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8)
$output = Join-Path $root "artifacts\m10-package-validation\$run"
New-Item -ItemType Directory -Path $output -Force | Out-Null
$status = Join-Path $output 'status.txt'
Set-Content -LiteralPath $status -Value "INCOMPLETE - $version candidate gate" -Encoding UTF8

function Invoke-DotNet {
    param([string] $Name, [string[]] $Arguments)
    & dotnet @Arguments 2>&1 | Tee-Object -FilePath (Join-Path $output "$Name.log")
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
}

Push-Location $root
try {
    # The catalog contract requires a genuine Avalonia capture for the new control.
    if (-not (Test-Path -LiteralPath (Join-Path $root 'screenshot\controls\IndustrialKnob.png')) -or
        (Get-Content -LiteralPath (Join-Path $root 'docs/CONTROL_GUIDE.md') -Raw -Encoding UTF8).Contains('<!-- M11A5_CAPTURE_PENDING -->')) {
        throw 'IndustrialKnob catalog capture missing. Recover the genuine IndustrialKnob capture using scripts\run.cmd refresh and review the catalog.'
    }
    $sourceManifest = Join-Path $root 'SHA256SUMS.txt'
    foreach ($line in (Get-Content -LiteralPath $sourceManifest -Encoding UTF8)) {
        if ($line -notmatch '^([a-fA-F0-9]{64})  (.+)$') { throw "Invalid source manifest line: $line" }
        $expected = $Matches[1]; $relative = $Matches[2]
        if ((Get-IndustrialFileSha256 -LiteralPath (Join-Path $root $relative)) -ne $expected) {
            throw "Source manifest mismatch: $relative"
        }
    }
    Set-Content -LiteralPath (Join-Path $output 'source-manifest.sha256') -Value (Get-IndustrialFileSha256 -LiteralPath $sourceManifest) -Encoding UTF8
    Invoke-DotNet -Name 'environment' -Arguments @('--info')
    Invoke-DotNet -Name 'restore' -Arguments @('restore','IndustrialControls.Avalonia.sln','--force-evaluate')
    Invoke-DotNet -Name 'build' -Arguments @('build','IndustrialControls.Avalonia.sln','-c','Release','--no-restore','--no-incremental')
    $testArguments = @('test','--project','tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj','-c','Release','--no-build')
    if ($DetailedTests) { $testArguments += @('--output', 'Detailed') }
    Invoke-DotNet -Name 'tests' -Arguments $testArguments

    # Replace only the current candidate outputs; preserve previous evidence and versions.
    $packageDirectory = Join-Path $root 'artifacts\packages'
    foreach ($extension in @('nupkg','snupkg')) {
        $candidate = Join-Path $packageDirectory "$packageId.$version.$extension"
        if (Test-Path -LiteralPath $candidate) { Remove-Item -LiteralPath $candidate -Force }
    }
    Invoke-DotNet -Name 'pack' -Arguments @('pack',$project,'-c','Release','--no-build','-o',$packageDirectory)
    & "$PSScriptRoot\validate-package.ps1" 2>&1 | Tee-Object -FilePath (Join-Path $output 'package.log')
    & "$PSScriptRoot\validate-package-consumer.ps1" 2>&1 | Tee-Object -FilePath (Join-Path $output 'consumer.log')
    $checksums = foreach ($extension in @('nupkg','snupkg')) {
        $fileName = "$packageId.$version.$extension"
        $candidate = Join-Path $packageDirectory $fileName
        $hex = (Get-IndustrialFileSha256 -LiteralPath $candidate).ToUpperInvariant()
        "$hex  $fileName"
    }
    Set-Content -LiteralPath (Join-Path $output 'packages.sha256') -Value $checksums -Encoding UTF8
    Set-Content -LiteralPath $status -Value "PASSED - $version automated package gate only; benchmark, UI and release approval pending" -Encoding UTF8
    Write-Host '1.2.0-dev.1 VALIDATION PASSED'
} catch {
    Set-Content -LiteralPath $status -Value "FAILED - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "Evidence: $output"
}
