$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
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
    Invoke-DotNet -Name 'environment' -Arguments @('--info')
    Invoke-DotNet -Name 'restore' -Arguments @('restore','IndustrialControls.Avalonia.sln','--force-evaluate')
    Invoke-DotNet -Name 'build' -Arguments @('build','IndustrialControls.Avalonia.sln','-c','Release','--no-restore','--no-incremental')
    Invoke-DotNet -Name 'tests' -Arguments @('test','--project','tests\IndustrialControls.Avalonia.Tests\IndustrialControls.Avalonia.Tests.csproj','-c','Release','--no-build')

    # Replace only the current candidate outputs; preserve previous evidence and versions.
    $packageDirectory = Join-Path $root 'artifacts\packages'
    foreach ($extension in @('nupkg','snupkg')) {
        $candidate = Join-Path $packageDirectory "$packageId.$version.$extension"
        if (Test-Path -LiteralPath $candidate) { Remove-Item -LiteralPath $candidate -Force }
    }
    Invoke-DotNet -Name 'pack' -Arguments @('pack',$project,'-c','Release','--no-build','-o',$packageDirectory)
    & "$PSScriptRoot\validate-package.ps1" 2>&1 | Tee-Object -FilePath (Join-Path $output 'package.log')
    & "$PSScriptRoot\validate-package-consumer.ps1" 2>&1 | Tee-Object -FilePath (Join-Path $output 'consumer.log')
    $sha256 = [System.Security.Cryptography.SHA256]::Create()
    try {
        $checksums = foreach ($extension in @('nupkg','snupkg')) {
            $fileName = "$packageId.$version.$extension"
            $candidate = Join-Path $packageDirectory $fileName
            $digest = $sha256.ComputeHash([IO.File]::ReadAllBytes($candidate))
            $hex = [BitConverter]::ToString($digest).Replace('-', '')
            "$hex  $fileName"
        }
        Set-Content -LiteralPath (Join-Path $output 'packages.sha256') -Value $checksums -Encoding UTF8
    } finally {
        $sha256.Dispose()
    }
    Set-Content -LiteralPath $status -Value "PASSED - $version automated package gate only; benchmark, UI and release approval pending" -Encoding UTF8
    Write-Host '1.2.0-dev.1 VALIDATION PASSED'
} catch {
    Set-Content -LiteralPath $status -Value "FAILED - $($_.Exception.Message)" -Encoding UTF8
    throw
} finally {
    Pop-Location
    Write-Host "Evidence: $output"
}
