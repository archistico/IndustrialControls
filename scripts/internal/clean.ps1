[CmdletBinding(SupportsShouldProcess)]
param()

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).ProviderPath
if (-not (Test-Path -LiteralPath (Join-Path $root 'IndustrialControls.Avalonia.sln') -PathType Leaf)) {
    throw "Soluzione non trovata in $root"
}

# Evita di seguire collegamenti, junction e directory di output durante la ricerca.
function Find-ProjectOutput {
    param([string]$Directory)
    $items = @(Get-ChildItem -LiteralPath $Directory -Force)
    $project = $items | Where-Object {
        -not $_.PSIsContainer -and $_.Extension -in '.csproj', '.vbproj', '.fsproj', '.vcxproj'
    } | Select-Object -First 1
    foreach ($item in $items) {
        if (-not $item.PSIsContainer -or $item.Name -in '.git', '.vs', 'node_modules') { continue }
        if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { continue }
        if ($item.Name -in 'bin', 'obj') {
            if ($project) { $item.FullName }
        } else {
            Find-ProjectOutput -Directory $item.FullName
        }
    }
}

$targets = @(Find-ProjectOutput -Directory $root)
Write-Host "Cartelle bin e obj trovate: $($targets.Count)"
$removed = 0
foreach ($target in $targets) {
    $path = (Resolve-Path -LiteralPath $target).ProviderPath
    if (-not $path.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase) -or
        (Split-Path -Leaf $path) -notin 'bin', 'obj' -or
        ((Get-Item -LiteralPath $path -Force).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "Percorso non valido: $path"
    }
    if ($PSCmdlet.ShouldProcess($path, 'Elimina cartella di compilazione')) {
        Remove-Item -LiteralPath $path -Recurse -Force
        Write-Host "Eliminata: $path"
        $removed++
    }
}
Write-Host "Cartelle eliminate: $removed"
