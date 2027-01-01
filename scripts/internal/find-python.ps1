# Shared by the reference suite and both H1 collectors. Skip Store aliases.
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
