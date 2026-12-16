using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Fixed precision presentation only. The original observation remains unchanged.</summary>
internal readonly record struct PidReadoutFrame(string Number, string Diagnostic, string Status, bool IsNormal)
{
    internal static PidReadoutFrame Create(PidReadingView view, int digits, int places)
    {
        var status = PidReadoutStrings.ReadingStatus(view);
        if (view.DisplayValue is not double value) return new("", status, status, false);
        var number = value.ToString($"F{places}", CultureInfo.InvariantCulture);
        // Capacity counts all formatted characters, including sign and decimal point.
        if (number.Length > digits)
        {
            var overflow = PidReadoutStrings.Overflow();
            return new("", overflow, status + " / " + overflow, false);
        }
        return new(number, "", status, view.State == PidReadingState.Valid);
    }
}
