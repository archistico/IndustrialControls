namespace IndustrialControls.Avalonia.Controls;

/// <summary>Synchronization mode for indexed acquisition. Roll is the default.</summary>
public enum ScopeTriggerMode { Roll, Auto, Normal, Single }

/// <summary>Direction of the threshold crossing.</summary>
public enum ScopeTriggerEdge { Rising, Falling }

/// <summary>Acquisition synchronization status, independent of the renderer.</summary>
public enum ScopeCaptureState
{
    Legacy, Roll, Filling, Wait, Capturing, FreeRun, Triggered, SingleHold,
    Disarmed, Hold, Incomplete, BufferInsufficient, ConfigInvalid, QualityBlocked
}

/// <summary>Immutable snapshot of a completed synchronized window, including boundary samples.</summary>
public sealed class ScopeTriggerFrame
{
    internal ScopeTriggerFrame(ScopeCrossing crossing, ScopeTriggerSettings settings, ScopeSample[] samples)
    {
        TriggerIndex = crossing.Index;
        TriggerFraction = crossing.Fraction;
        TriggerLevel = settings.Level;
        TriggerEdge = settings.Edge;
        PretriggerFraction = settings.Pretrigger;
        Timebase = settings.Timebase;
        Samples = Array.AsReadOnly(samples);
        for (var i = 0; i < samples.Length; i++)
        {
            if (samples[i].Quality != SignalQuality.Good) HasNonGoodQuality = true;
            if (i > 0 && samples[i].Index - samples[i - 1].Index != 1) HasGaps = true;
        }
    }

    /// <summary>Index of the first sample of the crossing pair.</summary>
    public long TriggerIndex { get; }
    /// <summary>Fraction of one sample interval after TriggerIndex at which the crossing occurs.</summary>
    public double TriggerFraction { get; }
    public double TriggerLevel { get; }
    public ScopeTriggerEdge TriggerEdge { get; }
    public double PretriggerFraction { get; }
    public double SampleRateHz => Timebase.SampleRateHz;
    public double DurationSeconds => Timebase.DurationSeconds;
    public IReadOnlyList<ScopeSample> Samples { get; }
    public bool HasGaps { get; }
    public bool HasNonGoodQuality { get; }
    internal ScopeTimebase Timebase { get; }

    /// <summary>Maps a raw index to the horizontal fraction of this fixed window; boundary samples may lie outside 0–1.</summary>
    public bool TryGetFraction(long index, out double fraction)
    {
        fraction = double.NaN;
        if (index < 0) return false;
        fraction = ((index - TriggerIndex) - TriggerFraction) / Timebase.SampleSpan + PretriggerFraction;
        return double.IsFinite(fraction);
    }
}
