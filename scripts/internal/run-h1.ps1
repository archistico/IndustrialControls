param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('h1_charts.py','h1_series.py')]
    [string] $ScriptName,
    [ValidateSet('quick','FHD','UHD','check')]
    [string] $Mode = 'quick'
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'find-python.ps1')
$python = Find-ReferencePython
Write-Host "Python: $python"
$program = Join-Path $PSScriptRoot $ScriptName
if ($ScriptName -eq 'h1_series.py') {
    & $python -E -B $program
} elseif ($Mode -eq 'check') {
    & $python -E -B $program --help
} else {
    & $python -E -B $program $Mode
}
exit $LASTEXITCODE
