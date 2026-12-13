using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Requested acquisition times; independent of the displayed pixels and each channel's sampling rate.</summary>
public readonly record struct AnalysisCursorPair(long? A, long? B)
{
    public decimal? DeltaMicroseconds => A is long a && B is long b ? (decimal)b - a : null;
}

public enum AnalysisReadingStatus { NotSelected, OutsideWindow, OutsideAcquisition, Gap, OutsideVisibleSamples, Good, Uncertain, Bad, Unavailable }
public enum AnalysisDeltaStatus { NotAvailable, Good, Uncertain, Overflow }

/// <summary>Original sample if selected; invalid observations retain provenance but expose no usable numeric value.</summary>
public readonly record struct AnalysisCursorReading(long? RequestedMicroseconds, AnalysisReadingStatus Status,
    int? SampleIndex = null, MicrosecondSignalSample? Sample = null)
{
    public long? SampleMicroseconds => Sample?.TimestampMicroseconds;
    public decimal? OffsetMicroseconds => SampleMicroseconds is long t && RequestedMicroseconds is long r ? (decimal)t - r : null;
    public double? Value => Status is AnalysisReadingStatus.Good or AnalysisReadingStatus.Uncertain ? Sample?.Value : null;

    public override string ToString()
    {
        var time = SampleMicroseconds is long t ? $" @{t.ToString(CultureInfo.InvariantCulture)} us (offset {OffsetMicroseconds?.ToString(CultureInfo.InvariantCulture)} us)" : "";
        return $"{Status}{time}" + (Value is double v ? $" = {v.ToString("G", CultureInfo.InvariantCulture)}" : "");
    }
}

/// <summary>Differences B minus A from two original observations of the same channel.</summary>
public sealed record AnalysisChannelMeasurement(string ChannelId, string Label, string Unit,
    AnalysisCursorReading A, AnalysisCursorReading B)
{
    public decimal? SampleDeltaMicroseconds => A.SampleMicroseconds is long a && B.SampleMicroseconds is long b ? (decimal)b - a : null;
    public AnalysisDeltaStatus DeltaStatus => A.Value is not double a || B.Value is not double b ? AnalysisDeltaStatus.NotAvailable :
        !double.IsFinite(b - a) ? AnalysisDeltaStatus.Overflow :
        A.Status == AnalysisReadingStatus.Uncertain || B.Status == AnalysisReadingStatus.Uncertain ? AnalysisDeltaStatus.Uncertain : AnalysisDeltaStatus.Good;
    public double? DeltaValue => DeltaStatus is AnalysisDeltaStatus.Good or AnalysisDeltaStatus.Uncertain ? B.Value!.Value - A.Value!.Value : null;

    public string DisplayText => ToString();
    public override string ToString() => $"{Label} [{Unit}] | A: {A} | B: {B} | sample dt: {SampleDeltaMicroseconds?.ToString(CultureInfo.InvariantCulture) ?? "--"} us | dy: {DeltaValue?.ToString("G", CultureInfo.InvariantCulture) ?? "--"} {Unit} ({DeltaStatus})";
}

/// <summary>Immutable derived measurements for a single dataset, viewport and cursor pair.</summary>
public sealed class AnalysisMeasurementSnapshot
{
    public AnalysisCursorPair Cursors { get; }
    public IReadOnlyList<AnalysisChannelMeasurement> Channels { get; }
    internal AnalysisMeasurementSnapshot(AnalysisCursorPair cursors, AnalysisChannelMeasurement[] channels)
    { Cursors = cursors; Channels = Array.AsReadOnly(channels); }
    public string Summary => $"A: {Cursors.A?.ToString(CultureInfo.InvariantCulture) ?? "--"} us | B: {Cursors.B?.ToString(CultureInfo.InvariantCulture) ?? "--"} us | dt: {Cursors.DeltaMicroseconds?.ToString(CultureInfo.InvariantCulture) ?? "--"} us";
}

internal static class AnalysisMeasurements
{
    internal static long TimeAt(AnalysisChartWindow window, double fraction)
    {
        if (!window.IsValid || !double.IsFinite(fraction)) throw new ArgumentOutOfRangeException(nameof(fraction));
        // Unlike StateTimeline, the analog sample window includes its right endpoint.
        return (long)(window.StartMicroseconds + decimal.Round(window.DurationMicroseconds * (decimal)Math.Clamp(fraction, 0, 1), 0, MidpointRounding.AwayFromZero));
    }

    internal static AnalysisCursorReading Read(AnalysisChannelSnapshot channel, AnalysisChartWindow window, long? requested)
    {
        if (requested is not long t) return new(null, AnalysisReadingStatus.NotSelected);
        if (t < window.StartMicroseconds || t > window.EndMicroseconds) return new(t, AnalysisReadingStatus.OutsideWindow);
        var nearest = channel.FindNearestIndex(t);
        if (nearest is not int index) return new(t, AnalysisReadingStatus.OutsideAcquisition);
        var sample = channel.Samples[index];
        if (sample.TimestampMicroseconds != t)
        {
            // No snapping across a missing or invalid segment. Exact invalid samples are still inspectable.
            int right = channel.FindRange(t, t).StartIndex;
            if (channel.StartsNewSegment(right)) return new(t, AnalysisReadingStatus.Gap);
        }
        if (sample.TimestampMicroseconds < window.StartMicroseconds || sample.TimestampMicroseconds > window.EndMicroseconds)
            return new(t, AnalysisReadingStatus.OutsideVisibleSamples);
        var status = sample.Quality switch
        {
            SignalQuality.Good => AnalysisReadingStatus.Good,
            SignalQuality.Uncertain => AnalysisReadingStatus.Uncertain,
            SignalQuality.Bad => AnalysisReadingStatus.Bad,
            _ => AnalysisReadingStatus.Unavailable
        };
        return new(t, status, index, sample);
    }

    internal static AnalysisMeasurementSnapshot Measure(AnalysisChartData data, AnalysisChartWindow window, AnalysisCursorPair cursors) =>
        new(cursors, data.Channels.Select(c => new AnalysisChannelMeasurement(c.Id, c.Label, c.Unit,
            Read(c, window, cursors.A), Read(c, window, cursors.B))).ToArray());
}
