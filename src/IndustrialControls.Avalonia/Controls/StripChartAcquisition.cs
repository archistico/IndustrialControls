namespace IndustrialControls.Avalonia.Controls;

/// <summary>Timestamp in microseconds relative to an application-defined common origin.</summary>
public readonly record struct MicrosecondSignalSample(
    long TimestampMicroseconds, double Value, SignalQuality Quality = SignalQuality.Good);

public enum StripChartBatchStatus
{
    Accepted, Paused, UnknownSeries, InvalidTimestamp, InvalidValue, InvalidQuality, OutOfOrder
}

/// <summary>Result of a single-series all-or-nothing append. Rejected blocks do not mutate history.</summary>
public readonly record struct StripChartBatchResult(
    StripChartBatchStatus Status, int AcceptedCount, long EvictedCount,
    int RetainedCount, int RejectedIndex)
{
    public bool IsAccepted => Status == StripChartBatchStatus.Accepted;
}

/// <summary>Extents of retained acquisition timestamps, not a guarantee of uninterrupted data.</summary>
public readonly record struct StripChartSeriesCoverage(int RetainedCount, double? MinimumTimeSeconds,
    double? MaximumTimeSeconds)
{
    public double SpanSeconds => MaximumTimeSeconds - MinimumTimeSeconds ?? 0;
}

internal static class StripChartAcquisition
{
    // At +/- 2^51 microseconds the binary64 seconds spacing is below 0.5 us.
    // The guard keeps adjacent integer microseconds distinguishable after conversion.
    internal const long MaxAbsoluteMicroseconds = 1L << 51;

    internal static bool TrySeconds(long microseconds, out double seconds)
    {
        seconds = 0;
        if (microseconds < -MaxAbsoluteMicroseconds || microseconds > MaxAbsoluteMicroseconds)
            return false;
        seconds = microseconds / 1_000_000.0;
        return true;
    }

    internal static StripChartBatchStatus Validate(SignalSample sample, double previous,
        bool allowNonFiniteDropouts)
    {
        if (!double.IsFinite(sample.TimestampSeconds)) return StripChartBatchStatus.InvalidTimestamp;
        if (sample.Quality is not (SignalQuality.Good or SignalQuality.Uncertain or
            SignalQuality.Bad or SignalQuality.Unavailable)) return StripChartBatchStatus.InvalidQuality;
        if (!double.IsFinite(sample.Value) && !(allowNonFiniteDropouts &&
            sample.Quality is (SignalQuality.Bad or SignalQuality.Unavailable)))
            return StripChartBatchStatus.InvalidValue;
        if (sample.TimestampSeconds < previous) return StripChartBatchStatus.OutOfOrder;
        return StripChartBatchStatus.Accepted;
    }
}
