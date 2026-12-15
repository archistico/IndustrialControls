using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace IndustrialControls.Avalonia.Controls;

internal static class ThemeConverters
{
    public static readonly FuncValueConverter<string?, bool> HasText =
        new(text => !string.IsNullOrWhiteSpace(text));

    // The pushbutton lens alone uses the full optical range at the lamp's nominal glow.
    // EffectiveOpacity still carries the shared blink and diagnostic semantics.
    public static readonly FuncValueConverter<double, double> PushButtonLightOpacity =
        new(value => Math.Clamp((value - .28) / (.9175 - .28), 0, 1));

    public static readonly FuncValueConverter<int, int> GaugeDigits = new(GaugeReadoutPresentation.Digits);
    public static readonly FuncValueConverter<GaugeStatus, string> GaugeMatrixStatus = new(GaugeReadoutPresentation.MatrixStatus);
    public static readonly IMultiValueConverter GaugeNumber = new GaugeNumberConverter();

    // Presentation only: keep the original process/command strings and metadata unchanged.
    public static readonly FuncValueConverter<string?, string> RotaryReadoutNumber = new(OperatorReadoutPresentation.RotaryNumber);
    public static readonly FuncValueConverter<string?, string> SliderFeedbackNumber = new(OperatorReadoutPresentation.FeedbackNumber);

    public static readonly FuncValueConverter<string?, string> TankStatusPrimary = new(text => VesselReadoutPresentation.Lines(text, 14).Primary);
    public static readonly FuncValueConverter<SignalQuality, string> TankStatusSecondary = new(quality => quality.ToString().ToUpperInvariant());
    public static readonly FuncValueConverter<string?, string> ValvePosition = new(text => text switch
    {
        "ENDPOINT MISMATCH" => "MISMATCH",
        "UNCERTAIN POSITION" => "UNCERTAIN",
        "NO POSITION / UNAVAILABLE" => "UNAVAILABLE",
        "NO POSITION / BAD" => "BAD",
        "BELOW RANGE / UNCERTAIN" => "LOW / UNC",
        "ABOVE RANGE / UNCERTAIN" => "HIGH / UNC",
        "NO POSITION / UNCERTAIN" => "NO POSITION",
        _ => text ?? string.Empty
    });
    public static readonly FuncValueConverter<string?, string> ValveState = new(text => (text ?? "").Split(" / ")[0]);
    public static readonly FuncValueConverter<string?, bool> StatusFits11 = new(text => StatusReadoutPresentation.Fits(text, 11));
    public static readonly FuncValueConverter<string?, string> StatusPad11 = new(text => StatusReadoutPresentation.Pad(text, 11));
    public static readonly FuncValueConverter<string?, bool> StatusFallback11 = new(text => !StatusReadoutPresentation.Fits(text, 11));
    public static readonly FuncValueConverter<string?, bool> StatusFits16 = new(text => StatusReadoutPresentation.Fits(text, 16));
    public static readonly FuncValueConverter<string?, string> StatusPad16 = new(text => StatusReadoutPresentation.Pad(text, 16));
    public static readonly FuncValueConverter<string?, bool> StatusFallback16 = new(text => !StatusReadoutPresentation.Fits(text, 16));
    public static readonly FuncValueConverter<string?, bool> StatusFitsReason = new(text => StatusReadoutPresentation.Fits(text, 40));
    public static readonly FuncValueConverter<string?, bool> StatusFallbackReason = new(text => !StatusReadoutPresentation.Fits(text, 40));
    public static readonly FuncValueConverter<string?, bool> StatusFits18 = new(text => StatusReadoutPresentation.Fits(text, 18));
    public static readonly FuncValueConverter<string?, string> StatusPad18 = new(text => StatusReadoutPresentation.Pad(text, 18));
    public static readonly FuncValueConverter<string?, bool> StatusFallback18 = new(text => !StatusReadoutPresentation.Fits(text, 18));
    public static readonly FuncValueConverter<string?, bool> PermissiveDetailFits = new(StatusReadoutPresentation.DetailFits);
    public static readonly FuncValueConverter<string?, bool> PermissiveDetailFallback = new(text => !StatusReadoutPresentation.DetailFits(text));
    public static readonly FuncValueConverter<string?, string> PermissiveDetail1 = new(text => StatusReadoutPresentation.Detail(text, 0));
    public static readonly FuncValueConverter<string?, string> PermissiveDetail2 = new(text => StatusReadoutPresentation.Detail(text, 1));
    public static readonly FuncValueConverter<string?, string> PermissiveDetail3 = new(text => StatusReadoutPresentation.Detail(text, 2));

    // Keep the screen header compact. Only short, representable status captions
    // use the matrix, with enough space left for the title. No layout compression.
    public static readonly IMultiValueConverter ScreenStatusMatrix = new ScreenStatusConverter(true);
    public static readonly IMultiValueConverter ScreenStatusText = new ScreenStatusConverter(false);

    private sealed class ScreenStatusConverter(bool matrix) : IMultiValueConverter
    {
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            var useMatrix = values.Count == 2 && values[0] is string text &&
                values[1] is double width && double.IsFinite(width) && width >= 360 &&
                !string.IsNullOrWhiteSpace(text) && text == text.ToUpperInvariant() &&
                StatusReadoutPresentation.Fits(text, 7);
            return matrix ? useMatrix : !useMatrix;
        }
    }

    private sealed class GaugeNumberConverter : IMultiValueConverter
    {
        public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
        {
            if (values.Count < 2 || values[0] is not string formatted || values[1] is not bool available)
                return string.Empty;
            return GaugeReadoutPresentation.Number(formatted, available,
                values.Count == 3 ? values[2] as string : null);
        }
    }
}
