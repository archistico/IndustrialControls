using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace IndustrialControls.Avalonia.Controls;

internal static class ThemeConverters
{
    public static readonly FuncValueConverter<string?, bool> HasText =
        new(text => !string.IsNullOrWhiteSpace(text));

    public static readonly FuncValueConverter<int, int> GaugeDigits = new(GaugeReadoutPresentation.Digits);
    public static readonly FuncValueConverter<GaugeStatus, string> GaugeMatrixStatus = new(GaugeReadoutPresentation.MatrixStatus);
    public static readonly IMultiValueConverter GaugeNumber = new GaugeNumberConverter();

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
