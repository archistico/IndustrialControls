using System;

namespace IndustrialControls.Avalonia.Controls;

internal static class OperatorReadoutPresentation
{
    internal static string RotaryNumber(string? text) => text switch
    {
        null or "" => string.Empty,
        "—" => "Err",
        _ => text
    };

    // FeedbackText is produced by IndustrialSlider.RefreshState. PV is a fixed
    // legend outside the display; preserve the complete numeric suffix for parsing.
    internal static string FeedbackNumber(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        if (!text.StartsWith("PV ", StringComparison.Ordinal)) return "Err";
        return text == "PV —" ? "----" : text[3..];
    }
}
