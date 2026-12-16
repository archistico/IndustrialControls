param([Parameter(Mandatory=$true)][string]$Directory)
$ErrorActionPreference = 'Stop'
$summary = foreach ($profile in 'fast','vignette') {
    $rows = @(Import-Csv -LiteralPath (Join-Path $Directory "$profile.csv"))
    if ($rows.Count -ne 24) { throw "Incomplete samples for $profile" }
    $seconds = $cpu = $paused = 0.0
    foreach ($row in $rows) {
        $duration = [double]$row.interval_s
        $seconds += $duration
        $cpu += $duration * [double]$row.cpu_core_pct
        $paused += [double]$row.paused_ms
    }
    $rss = $rows | Measure-Object working_set_bytes -Minimum -Maximum -Average
    $privateMemory = $rows | Measure-Object private_bytes -Minimum -Maximum
    $handles = $rows | Measure-Object handles -Minimum -Maximum
    [pscustomobject]@{
        profile = $profile
        seconds = [math]::Round($seconds, 3)
        lines = ($rows | Measure-Object lines -Sum).Sum
        updates = ($rows | Measure-Object updates -Sum).Sum
        bitmaps_s = [math]::Round(($rows | Measure-Object bitmaps -Sum).Sum / $seconds, 2)
        cpu_core_pct = [math]::Round($cpu / $seconds, 2)
        rss_min_mib = [math]::Round($rss.Minimum / 1MB, 1)
        rss_avg_mib = [math]::Round($rss.Average / 1MB, 1)
        rss_max_mib = [math]::Round($rss.Maximum / 1MB, 1)
        private_min_mib = [math]::Round($privateMemory.Minimum / 1MB, 1)
        private_max_mib = [math]::Round($privateMemory.Maximum / 1MB, 1)
        managed_max_mib = [math]::Round(($rows | Measure-Object managed_bytes -Maximum).Maximum / 1MB, 1)
        allocated_mib_s = [math]::Round(($rows | Measure-Object allocated_bytes -Sum).Sum / $seconds / 1MB, 2)
        gen0 = ($rows | Measure-Object gen0 -Sum).Sum
        gen1 = ($rows | Measure-Object gen1 -Sum).Sum
        gen2 = ($rows | Measure-Object gen2 -Sum).Sum
        paused_ms = [math]::Round($paused, 2)
        handles_min = $handles.Minimum
        handles_max = $handles.Maximum
    }
}
$summary | Export-Csv -LiteralPath (Join-Path $Directory 'summary.csv') -NoTypeInformation -Encoding UTF8
$summary | Format-List
