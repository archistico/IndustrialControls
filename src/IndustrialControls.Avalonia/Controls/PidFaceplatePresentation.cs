using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Fixed precision presentation only. The original observation remains unchanged.</summary>
internal readonly record struct PidReadoutFrame(string Number, string Diagnostic, string Status, bool IsNormal)
{
    internal static PidReadoutFrame Create(PidReadingView view, int digits, int places)
    {
        var status = view.State switch
        {
            PidReadingState.Valid => "GOOD",
            PidReadingState.Uncertain => "UNCERTAIN",
            PidReadingState.Unavailable => "NO DATA",
            PidReadingState.InvalidQuality => "BAD QUALITY",
            PidReadingState.NonFinite => "NON FINITE",
            PidReadingState.InvalidScale => "INVALID SCALE",
            PidReadingState.OutsideScale => "OUT OF SCALE",
            _ => "INVALID"
        };
        if (view.Reading.Quality == SignalQuality.Uncertain && view.State != PidReadingState.Uncertain)
            status += " / UNCERTAIN";
        if (view.DisplayValue is not double value) return new("", status, status, false);
        var number = value.ToString($"F{places}", CultureInfo.InvariantCulture);
        // Capacity counts all formatted characters, including sign and decimal point.
        if (number.Length > digits) return new("", "OVERFLOW", status + " / OVERFLOW", false);
        return new(number, "", status, view.State == PidReadingState.Valid);
    }
}
