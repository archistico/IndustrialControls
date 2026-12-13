namespace IndustrialControls.Avalonia.Controls;

/// <summary>
/// Shared threshold semantics for gauge status and radial operating bands.
/// NaN disables a threshold; warning takes precedence over caution.
/// </summary>
internal readonly record struct GaugeThresholds(
    double CautionLow, double CautionHigh, double WarningLow, double WarningHigh)
{
    /// <summary>Evaluates an in-range reading, including threshold equality.</summary>
    public GaugeStatus Evaluate(double value) => EvaluateInterval(value, value);

    // For an open interval without internal thresholds, the upper endpoint
    // determines low-threshold membership and the lower endpoint high-threshold
    // membership. This also works for adjacent representable doubles.
    private GaugeStatus EvaluateInterval(double from, double to)
    {
        if ((!double.IsNaN(WarningLow) && to <= WarningLow) ||
            (!double.IsNaN(WarningHigh) && from >= WarningHigh))
            return GaugeStatus.Warning;

        if ((!double.IsNaN(CautionLow) && to <= CautionLow) ||
            (!double.IsNaN(CautionHigh) && from >= CautionHigh))
            return GaugeStatus.Caution;

        return GaugeStatus.Normal;
    }

    /// <summary>
    /// Partitions the engineering scale into nonempty intervals of uniform status.
    /// Coincident boundaries are skipped; adjacent intervals of equal status merge.
    /// Endpoint-only states have no angular extent and remain visible via gauge status.
    /// </summary>
    public IReadOnlyList<GaugeOperatingBand> GetOperatingBands(double minimum, double maximum)
    {
        if (!InstrumentScale.IsValid(minimum, maximum))
            return Array.Empty<GaugeOperatingBand>();

        Span<double> boundaries = stackalloc double[6];
        boundaries[0] = minimum;
        boundaries[1] = maximum;
        var count = 2;
        ReadOnlySpan<double> thresholds = stackalloc double[] { CautionLow, CautionHigh, WarningLow, WarningHigh };
        foreach (var threshold in thresholds)
        {
            // NaN and infinite/out-of-range thresholds cannot split the domain.
            // EvaluateInterval still applies their original comparison semantics.
            if (threshold > minimum && threshold < maximum)
                boundaries[count++] = threshold;
        }
        boundaries[..count].Sort();

        var bands = new List<GaugeOperatingBand>(5);
        for (var index = 1; index < count; index++)
        {
            var from = boundaries[index - 1];
            var to = boundaries[index];
            if (to <= from)
                continue;

            var status = EvaluateInterval(from, to);
            if (bands.Count > 0 && bands[^1].Status == status)
                bands[^1] = new GaugeOperatingBand(bands[^1].From, to, status);
            else
                bands.Add(new GaugeOperatingBand(from, to, status));
        }
        return bands;
    }
}

/// <summary>A positive-width interval on the engineering scale.</summary>
internal readonly record struct GaugeOperatingBand(double From, double To, GaugeStatus Status);
