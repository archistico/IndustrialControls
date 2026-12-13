using System;
using System.Globalization;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

public sealed class SevenSegmentDisplay : LedMatrixDisplay
{
    public static readonly StyledProperty<double> ValueProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, double>(nameof(Value));

    public static readonly StyledProperty<int> DigitsProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, int>(
            nameof(Digits), 6, validate: value => value is >= 1 and <= 16);

    public static readonly StyledProperty<int> DecimalPlacesProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, int>(
            nameof(DecimalPlaces), 1, validate: value => value is >= 0 and <= 8);

    public static readonly StyledProperty<bool> ShowLeadingZerosProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, bool>(nameof(ShowLeadingZeros));

    public static readonly StyledProperty<string> UnitProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, string>(nameof(Unit), string.Empty);

    /// <summary>Show the unlit bars behind the active segments.</summary>
    public static readonly StyledProperty<bool> ShowInactiveSegmentsProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, bool>(nameof(ShowInactiveSegments), true);

    /// <summary>Bar thickness as a fraction of the nominal digit width.</summary>
    public static readonly StyledProperty<double> SegmentThicknessProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, double>(nameof(SegmentThickness), 0.18,
            validate: value => value is >= 0.10 and <= 0.25);

    /// <summary>Horizontal shear per unit of digit height.</summary>
    public static readonly StyledProperty<double> SegmentSlantProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, double>(nameof(SegmentSlant), 0.10,
            validate: value => value is >= 0 and <= 0.25);

    /// <summary>Opt in to a fixed formatted-character capacity, including sign and decimal point.</summary>
    public static readonly StyledProperty<bool> LimitToDigitsProperty =
        AvaloniaProperty.Register<SevenSegmentDisplay, bool>(nameof(LimitToDigits));

    /// <summary>Textual representation including invalid and overflow status for automation.</summary>
    public static readonly DirectProperty<SevenSegmentDisplay, string> AccessibleReadoutProperty =
        AvaloniaProperty.RegisterDirect<SevenSegmentDisplay, string>(nameof(AccessibleReadout), control => control.AccessibleReadout);

    private string _accessibleReadout = string.Empty;

    static SevenSegmentDisplay()
    {
        ValueProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshText());
        DigitsProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshText());
        DecimalPlacesProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshText());
        ShowLeadingZerosProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshText());
        UnitProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshText());
        TextProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshReadout());
        LimitToDigitsProperty.Changed.AddClassHandler<SevenSegmentDisplay>((control, _) => control.RefreshReadout());
    }

    public SevenSegmentDisplay() => RefreshText();

    public double Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public int Digits
    {
        get => GetValue(DigitsProperty);
        set => SetValue(DigitsProperty, value);
    }

    public int DecimalPlaces
    {
        get => GetValue(DecimalPlacesProperty);
        set => SetValue(DecimalPlacesProperty, value);
    }

    public bool ShowLeadingZeros
    {
        get => GetValue(ShowLeadingZerosProperty);
        set => SetValue(ShowLeadingZerosProperty, value);
    }

    public string Unit
    {
        get => GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public bool ShowInactiveSegments { get => GetValue(ShowInactiveSegmentsProperty); set => SetValue(ShowInactiveSegmentsProperty, value); }
    public double SegmentThickness { get => GetValue(SegmentThicknessProperty); set => SetValue(SegmentThicknessProperty, value); }
    public double SegmentSlant { get => GetValue(SegmentSlantProperty); set => SetValue(SegmentSlantProperty, value); }
    public bool LimitToDigits { get => GetValue(LimitToDigitsProperty); set => SetValue(LimitToDigitsProperty, value); }

    public string AccessibleReadout => _accessibleReadout;

    private void RefreshReadout()
    {
        var frame = SevenSegmentModel.Create(Text, Unit, Digits, LimitToDigits);
        var readout = frame.State switch
        {
            SevenSegmentState.Invalid => "Invalid numeric value: " + Text,
            SevenSegmentState.Overflow => "Display overflow: " + Text,
            _ => Text ?? string.Empty
        };
        SetAndRaise(AccessibleReadoutProperty, ref _accessibleReadout, readout);
    }

    private void RefreshText()
    {
        var format = ShowLeadingZeros
            ? new string('0', Math.Max(1, Digits - (DecimalPlaces > 0 ? DecimalPlaces + 1 : 0)))
              + (DecimalPlaces > 0 ? "." + new string('0', DecimalPlaces) : string.Empty)
            : "F" + DecimalPlaces.ToString(CultureInfo.InvariantCulture);

        SetCurrentValue(TextProperty, string.Concat(Value.ToString(format, CultureInfo.InvariantCulture),
            !string.IsNullOrEmpty(Unit) ? " " + Unit : string.Empty));
        RefreshReadout();
    }
}
