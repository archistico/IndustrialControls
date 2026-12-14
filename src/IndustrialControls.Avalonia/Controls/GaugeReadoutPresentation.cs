using System;

namespace IndustrialControls.Avalonia.Controls;

// F4C/F4D gauges and F4F1 tank/valve readouts share the fixed numeric capacity.
internal static class GaugeReadoutPresentation
{
    internal static int Digits(int decimals) => Math.Clamp(decimals + 5, 7, 13);

    internal static string Number(string formatted, bool available, string? unit = null)
    {
        if (!available) return "----";
        if (formatted == "—") return "Err";
        if (!string.IsNullOrWhiteSpace(unit) && formatted.EndsWith(" " + unit, StringComparison.Ordinal))
            return formatted[..^(unit.Length + 1)];
        return formatted;
    }

    internal static string MatrixStatus(GaugeStatus status) => (status switch
    {
        GaugeStatus.Normal => "NORMAL",
        GaugeStatus.Caution => "CAUTION",
        GaugeStatus.Warning => "WARNING",
        GaugeStatus.OutOfRange => "OUT OF RANGE",
        _ => "UNAVAILABLE"
    }).PadRight(12);

    internal static double ReservedWidth(int digits, double slant, int spacing) =>
        digits * SevenSegmentModel.CellWidth(slant, false) +
        Math.Max(0, digits - 1) * SevenSegmentModel.Gap(spacing);
}
