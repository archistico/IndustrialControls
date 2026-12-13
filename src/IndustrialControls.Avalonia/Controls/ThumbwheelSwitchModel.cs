using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Controls whether a digit edit is applied immediately or requires confirmation.</summary>
public enum ThumbwheelCommitMode { Immediate, Explicit }

/// <summary>Local operator commit, not confirmation by the plant.</summary>
public sealed class ThumbwheelValueCommittedEventArgs(decimal previous, decimal value) : EventArgs
{
    public decimal Previous { get; } = previous;
    public decimal Value { get; } = value;
}

/// <summary>Exact fixed-point domain. Digit indices run from most to least significant.</summary>
internal readonly record struct ThumbwheelDomain(int Digits, int DecimalPlaces, bool Signed, long Scale,
    long MaxMagnitude, long MinimumUnits, long MaximumUnits)
{
    public static bool TryCreate(int digits, int places, bool signed, decimal? minimum, decimal? maximum,
        out ThumbwheelDomain domain)
    {
        domain = default;
        if (digits is < 1 or > 9 || places < 0 || places >= digits) return false;
        var scale = Power10(places);
        var max = Power10(digits) - 1;
        var low = signed ? -max : 0;
        var lower = Math.Max(minimum ?? (decimal)low / scale, (decimal)low / scale);
        var upper = Math.Min(maximum ?? (decimal)max / scale, (decimal)max / scale);
        if (lower > upper) return false;
        var minUnits = (long)decimal.Ceiling(lower * scale);
        var maxUnits = (long)decimal.Floor(upper * scale);
        if (minUnits > maxUnits) return false;
        domain = new(digits, places, signed, scale, max, minUnits, maxUnits);
        return true;
    }

    public bool TryEncode(decimal value, out long units)
    {
        units = 0;
        if (value < (Signed ? -(decimal)MaxMagnitude / Scale : 0) || value > (decimal)MaxMagnitude / Scale)
            return false;
        var scaled = value * Scale;
        if (decimal.Truncate(scaled) != scaled) return false;
        units = (long)scaled;
        return true;
    }

    public decimal Decode(long units) => (decimal)units / Scale;
    public bool IsAllowed(long units) => units >= MinimumUnits && units <= MaximumUnits;
    public string Magnitude(long units) => Math.Abs(units).ToString("D" + Digits, CultureInfo.InvariantCulture);
    public string Format(long units)
    {
        var text = Magnitude(units);
        if (DecimalPlaces > 0) text = text.Insert(Digits - DecimalPlaces, ".");
        return (Signed ? (units < 0 ? "-" : "+") : "") + text;
    }

    public bool TrySetDigit(long units, int index, int digit, out long next)
    {
        next = units;
        if (index < 0 || index >= Digits || digit is < 0 or > 9 || units < -MaxMagnitude || units > MaxMagnitude || (!Signed && units < 0))
            return false;
        var factor = Power10(Digits - 1 - index);
        var magnitude = Math.Abs(units);
        var old = magnitude / factor % 10;
        if (old == digit) return false;
        var changed = magnitude + (digit - old) * factor;
        next = units < 0 ? -changed : changed;
        return true;
    }

    public bool TryStepDigit(long units, int index, int direction, out long next)
    {
        next = units;
        if (index < 0 || index >= Digits || direction is not (-1 or 1) || units < -MaxMagnitude || units > MaxMagnitude)
            return false;
        var digit = (int)(Math.Abs(units) / Power10(Digits - 1 - index) % 10);
        return TrySetDigit(units, index, digit + direction, out next);
    }

    public bool TryToggleSign(long units, out long next)
    {
        next = units;
        if (!Signed || units == 0 || units < -MaxMagnitude || units > MaxMagnitude) return false;
        next = -units;
        return true;
    }

    private static long Power10(int n)
    {
        long result = 1;
        for (var i = 0; i < n; i++) result *= 10;
        return result;
    }
}
