using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

public enum TankShape { Circle, RoundedRectangle }
public enum TankMaterial { Liquid, Granular }
public enum TankLevelState { Unknown, Normal, LowLow, Low, High, HighHigh, BelowRange, AboveRange, InvalidConfiguration }

/// <summary>Optional level thresholds in engineering units. Replace the entire record to update atomically.</summary>
public sealed record TankThresholds
{
    private double? _lowLow, _low, _high, _highHigh;

    /// <summary>Legacy constructor: all four thresholds are configured, including invalid non-finite inputs.</summary>
    public TankThresholds(double LowLow, double Low, double High, double HighHigh, double Hysteresis = 0)
        : this((double?)LowLow, Low, High, HighHigh, Hysteresis) { }

    private TankThresholds(double? lowLow, double? low, double? high, double? highHigh, double hysteresis)
    {
        _lowLow = lowLow; _low = low; _high = high; _highHigh = highHigh;
        Hysteresis = hysteresis;
    }

    /// <summary>Creates independent optional thresholds. Null disables the corresponding threshold; NaN is invalid.</summary>
    public static TankThresholds CreateOptional(double? lowLow = null, double? low = null,
        double? high = null, double? highHigh = null, double hysteresis = 0)
        => new(lowLow, low, high, highHigh, hysteresis);

    /// <summary>Legacy projection; NaN when LL is absent. Assigning a value enables LL.</summary>
    public double LowLow { get => _lowLow ?? double.NaN; init => _lowLow = value; }
    /// <summary>Legacy projection; NaN when L is absent. Assigning a value enables L.</summary>
    public double Low { get => _low ?? double.NaN; init => _low = value; }
    /// <summary>Legacy projection; NaN when H is absent. Assigning a value enables H.</summary>
    public double High { get => _high ?? double.NaN; init => _high = value; }
    /// <summary>Legacy projection; NaN when HH is absent. Assigning a value enables HH.</summary>
    public double HighHigh { get => _highHigh ?? double.NaN; init => _highHigh = value; }
    /// <summary>Configured LL threshold, or null when disabled.</summary>
    public double? LowLowLimit { get => _lowLow; init => _lowLow = value; }
    /// <summary>Configured L threshold, or null when disabled.</summary>
    public double? LowLimit { get => _low; init => _low = value; }
    /// <summary>Configured H threshold, or null when disabled.</summary>
    public double? HighLimit { get => _high; init => _high = value; }
    /// <summary>Configured HH threshold, or null when disabled.</summary>
    public double? HighHighLimit { get => _highHigh; init => _highHigh = value; }
    /// <summary>Shared non-negative hysteresis in engineering units.</summary>
    public double Hysteresis { get; init; }

    /// <summary>Legacy five-value deconstruction; absent limits project to NaN.</summary>
    public void Deconstruct(out double LowLow, out double Low, out double High, out double HighHigh, out double Hysteresis)
    {
        LowLow = this.LowLow; Low = this.Low; High = this.High; HighHigh = this.HighHigh;
        Hysteresis = this.Hysteresis;
    }
}

/// <summary>Coherent read-only snapshot for bindings and template rendering. Level is height, not volume.</summary>
public sealed record TankReading(double Minimum, double Maximum, double Value, SignalQuality Quality,
    double NormalizedLevel, TankLevelState State, bool RangeValid, TankThresholds? VisibleThresholds)
{
    public bool HasLevel => double.IsFinite(NormalizedLevel);
}

[Flags]
internal enum TankAlarmBits { None = 0, LowLow = 1, Low = 2, High = 4, HighHigh = 8 }

internal static class TankLevelModel
{
    internal static bool ValidRange(double min, double max) => double.IsFinite(min) && double.IsFinite(max)
        && max > min && double.IsFinite(max - min);

    internal static bool ValidThresholds(double min, double max, TankThresholds t)
    {
        if (!ValidRange(min, max) || !double.IsFinite(t.Hysteresis) || t.Hysteresis < 0) return false;
        double? previous = null;
        bool Check(double? candidate)
        {
            if (candidate is not { } limit) return true;
            if (!double.IsFinite(limit) || limit < min || limit > max) return false;
            if (previous is { } p && (limit <= p || t.Hysteresis > (limit - p) / 2)) return false;
            previous = limit;
            return true;
        }
        return Check(t.LowLowLimit) && Check(t.LowLimit) && Check(t.HighLimit) && Check(t.HighHighLimit);
    }

    internal static TankReading Evaluate(double min, double max, double value, SignalQuality quality,
        TankThresholds? thresholds, ref TankAlarmBits active)
    {
        var range = ValidRange(min, max);
        var config = range && (thresholds is null || ValidThresholds(min, max, thresholds));
        var measured = double.IsFinite(value) && quality is SignalQuality.Good or SignalQuality.Uncertain;
        var level = range && measured ? Normalize(min, max, value) : double.NaN;
        var state = TankLevelState.Unknown;
        if (!config) { active = TankAlarmBits.None; state = TankLevelState.InvalidConfiguration; }
        else if (!measured || quality != SignalQuality.Good) { active = TankAlarmBits.None; }
        else
        {
            if (thresholds is { } t)
            {
                var previous = active;
                active = TankAlarmBits.None;
                if (t.LowLowLimit is { } lowLowLimit && Low(value, lowLowLimit, t.Hysteresis, previous.HasFlag(TankAlarmBits.LowLow))) active |= TankAlarmBits.LowLow;
                if (t.LowLimit is { } lowLimit && Low(value, lowLimit, t.Hysteresis, previous.HasFlag(TankAlarmBits.Low))) active |= TankAlarmBits.Low;
                if (t.HighLimit is { } highLimit && High(value, highLimit, t.Hysteresis, previous.HasFlag(TankAlarmBits.High))) active |= TankAlarmBits.High;
                if (t.HighHighLimit is { } highHighLimit && High(value, highHighLimit, t.Hysteresis, previous.HasFlag(TankAlarmBits.HighHigh))) active |= TankAlarmBits.HighHigh;
            }
            else active = TankAlarmBits.None;
            state = value < min ? TankLevelState.BelowRange : value > max ? TankLevelState.AboveRange :
                active.HasFlag(TankAlarmBits.LowLow) ? TankLevelState.LowLow :
                active.HasFlag(TankAlarmBits.HighHigh) ? TankLevelState.HighHigh :
                active.HasFlag(TankAlarmBits.Low) ? TankLevelState.Low :
                active.HasFlag(TankAlarmBits.High) ? TankLevelState.High : TankLevelState.Normal;
        }
        return new(min, max, value, quality, level, state, range, config ? thresholds : null);
    }

    // Enter at equality; exit at the hysteresis boundary, except zero hysteresis retains equality.
    private static bool Low(double value, double limit, double h, bool active) => value <= limit || (active && value - limit < h);
    private static bool High(double value, double limit, double h, bool active) => value >= limit || (active && limit - value < h);

    internal static double Normalize(double min, double max, double value) => (Math.Clamp(value, min, max) - min) / (max - min);

    internal static Rect Body(Rect area, TankShape shape, double aspectRatio)
    {
        var ratio = shape == TankShape.Circle ? 1 : aspectRatio;
        var width = Math.Min(area.Width, area.Height * ratio);
        var height = width / ratio;
        return new Rect(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2, width, height);
    }

    internal static double SurfaceY(Rect body, double level) => body.Bottom - body.Height * Math.Clamp(level, 0, 1);
    internal static double CornerRadius(Rect body, double fraction) => Math.Min(body.Width, body.Height) * fraction;
}
