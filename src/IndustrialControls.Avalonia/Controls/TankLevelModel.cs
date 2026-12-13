using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

public enum TankShape { Circle, RoundedRectangle }
public enum TankMaterial { Liquid, Granular }
public enum TankLevelState { Unknown, Normal, LowLow, Low, High, HighHigh, BelowRange, AboveRange, InvalidConfiguration }

/// <summary>Four thresholds in engineering units. Replace the entire record to update atomically.</summary>
public sealed record TankThresholds(double LowLow, double Low, double High, double HighHigh, double Hysteresis = 0);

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

    internal static bool ValidThresholds(double min, double max, TankThresholds t) =>
        ValidRange(min, max) && double.IsFinite(t.LowLow) && double.IsFinite(t.Low) &&
        double.IsFinite(t.High) && double.IsFinite(t.HighHigh) && double.IsFinite(t.Hysteresis) &&
        min <= t.LowLow && t.LowLow < t.Low && t.Low < t.High && t.High < t.HighHigh && t.HighHigh <= max &&
        t.Hysteresis >= 0 && t.Hysteresis <= Math.Min(t.Low - t.LowLow,
            Math.Min(t.High - t.Low, t.HighHigh - t.High)) / 2;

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
                if (Low(value, t.LowLow, t.Hysteresis, previous.HasFlag(TankAlarmBits.LowLow))) active |= TankAlarmBits.LowLow;
                if (Low(value, t.Low, t.Hysteresis, previous.HasFlag(TankAlarmBits.Low))) active |= TankAlarmBits.Low;
                if (High(value, t.High, t.Hysteresis, previous.HasFlag(TankAlarmBits.High))) active |= TankAlarmBits.High;
                if (High(value, t.HighHigh, t.Hysteresis, previous.HasFlag(TankAlarmBits.HighHigh))) active |= TankAlarmBits.HighHigh;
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
