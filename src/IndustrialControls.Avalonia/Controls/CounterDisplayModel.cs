using System.Globalization;
using System.Numerics;

namespace IndustrialControls.Avalonia.Controls;

public enum CounterChannel { Total, Partial }
public enum CounterPresentation { Drums, SevenSegment }
public enum CounterDisplayState { Numeric, Unavailable, InvalidQuality, Negative, Overflow, Precision, InvalidConfiguration }

/// <summary>One host-supplied counter reading; absence is distinct from zero.</summary>
public readonly record struct CounterReading(decimal? Value, SignalQuality Quality = SignalQuality.Good);

/// <summary>Independent total and partial readings from one host observation.</summary>
public sealed record CounterSnapshot(CounterReading Total, CounterReading Partial)
{
    public static CounterSnapshot Empty { get; } = new(new(null, SignalQuality.Unavailable), new(null, SignalQuality.Unavailable));

    /// <summary>Convert elapsed host time to completed decimal hours at the requested resolution. Never rounds up.</summary>
    public static decimal HoursFromElapsed(TimeSpan elapsed, int decimalPlaces)
    {
        if (elapsed < TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(elapsed));
        if (decimalPlaces is < 0 or > 15) throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        var scale = BigInteger.Pow(10, decimalPlaces);
        var units = (BigInteger)elapsed.Ticks * scale / TimeSpan.TicksPerHour;
        return (decimal)units / (decimal)scale;
    }
}

/// <summary>A request only. The receiver decides whether and how to reset the partial counter.</summary>
public sealed class CounterResetRequestedEventArgs(CounterSnapshot observation) : EventArgs
{
    public CounterSnapshot Observation { get; } = observation;
}

internal readonly record struct CounterFrame(CounterDisplayState State, string Text);

internal static class CounterDisplayModel
{
    internal static CounterFrame Format(CounterReading reading, int digits, int places, bool leadingZeros)
    {
        if (digits is < 1 or > 16 || places < 0 || places >= digits)
            return new(CounterDisplayState.InvalidConfiguration, ReadoutStrings.Caption("Counter.State.InvalidConfiguration", 12, null));
        if (reading.Quality == SignalQuality.Unavailable || reading.Value is null)
            return new(CounterDisplayState.Unavailable, ReadoutStrings.Caption("Counter.State.Unavailable", 12, null));
        if (reading.Quality != SignalQuality.Good)
            return new(CounterDisplayState.InvalidQuality, ReadoutStrings.Caption("Counter.State.InvalidQuality", 12, null));
        var value = reading.Value.Value;
        if (value < 0) return new(CounterDisplayState.Negative, ReadoutStrings.Caption("Counter.State.Negative", 12, null));
        decimal limit = 1;
        for (var i = 0; i < digits - places; i++) limit *= 10;
        if (value >= limit) return new(CounterDisplayState.Overflow, ReadoutStrings.Caption("Counter.State.Overflow", 12, null));
        // Never silently round an acquired count or multiply a potentially huge decimal.
        if (decimal.Round(value, places) != value) return new(CounterDisplayState.Precision, ReadoutStrings.Caption("Counter.State.Precision", 12, null));
        // Normalize negative decimal zero; decimal formatting stays invariant and exact.
        var text = (value == 0 ? 0m : value).ToString("F" + places, CultureInfo.InvariantCulture);
        if (leadingZeros) text = text.PadLeft(digits + (places == 0 ? 0 : 1), '0');
        return new(CounterDisplayState.Numeric, text);
    }
}
