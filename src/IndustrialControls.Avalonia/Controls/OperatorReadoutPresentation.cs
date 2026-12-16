using System;
using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

internal static class OperatorReadoutPresentation
{
    internal static string RotaryNumber(string? text) => text switch
    {
        null or "" => string.Empty,
        "—" => "Err",
        _ => text
    };

    internal static (string Readout, string Text) SliderFeedback(SliderFeedbackReading reading, int decimals, string? unit)
    {
        var available = reading.RawValue is double raw && double.IsFinite(raw) &&
            (reading.NormalizedFeedback.HasValue || reading.State == SliderFeedbackState.InvalidScale);
        var number = available ? reading.RawValue!.Value.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) +
            (string.IsNullOrWhiteSpace(unit) ? string.Empty : " " + unit) : "—";
        return (available ? number : "----", ReadoutStrings.Text("Slider.PvPrefix") + number);
    }

    internal static string SliderStatus(SliderFeedbackState state, CultureInfo? culture = null) =>
        state == SliderFeedbackState.Hidden ? string.Empty : ReadoutStrings.Text("Slider.Feedback." +
            (Enum.IsDefined(state) ? state : SliderFeedbackState.Normal), culture);

    // Legacy adapter retained for existing callers and regressions; no production template uses it.
    internal static string FeedbackNumber(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        if (!text.StartsWith("PV ", StringComparison.Ordinal)) return "Err";
        return text == "PV —" ? "----" : text[3..];
    }
}
