using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

// Only for relative operator steps. Never used to round acquired values,
// explicit requests, drag projections or display formatting.
internal static class OperatorIncrement
{
    internal static double Add(double current, double delta)
    {
        var binary = current + delta;
        if (!double.IsFinite(binary) || binary == current ||
            !TryDecimal(current, out var a) || !TryDecimal(delta, out var b)) return binary;
        try
        {
            var sum = a + b;
            // Parse the decimal result with the normal correctly-rounded double parser.
            if (!TryDouble(sum, out var result) || result == current ||
                (delta > 0 ? result < current : result > current)) return binary;
            return result;
        }
        catch (OverflowException) { return binary; }
    }

    private static bool TryDecimal(double value, out decimal result)
    {
        result = 0;
        if (!double.IsFinite(value)) return false;
        Span<char> text = stackalloc char[32];
        return value.TryFormat(text, out var length, "R", CultureInfo.InvariantCulture) &&
            decimal.TryParse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture, out result) &&
            TryDouble(result, out var roundTrip) && roundTrip == value;
    }

    private static bool TryDouble(decimal value, out double result)
    {
        result = 0;
        Span<char> text = stackalloc char[64];
        return value.TryFormat(text, out var length, "G", CultureInfo.InvariantCulture) &&
            double.TryParse(text[..length], NumberStyles.Float, CultureInfo.InvariantCulture, out result);
    }
}
