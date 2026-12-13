namespace IndustrialControls.Avalonia.Controls;

internal static class InstrumentScale
{
    public static bool IsValid(double minimum, double maximum) =>
        maximum > minimum && double.IsFinite(maximum - minimum);

    public static bool TryNormalize(double value, double minimum, double maximum, out double fraction)
    {
        fraction = 0;
        if (!double.IsFinite(value) || !IsValid(minimum, maximum))
            return false;

        // Clamp before subtraction so even extreme out-of-range readings remain finite.
        fraction = (Math.Clamp(value, minimum, maximum) - minimum) / (maximum - minimum);
        return true;
    }
}
