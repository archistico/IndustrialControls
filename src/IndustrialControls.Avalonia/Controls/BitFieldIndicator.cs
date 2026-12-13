using Avalonia;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive diagnostic display of up to 64 bits; does not write to the source register.</summary>
public sealed class BitFieldIndicator : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<BitFieldIndicator, string>(nameof(Title), "STATUS WORD");
    public static readonly StyledProperty<ulong> ValueProperty = AvaloniaProperty.Register<BitFieldIndicator, ulong>(nameof(Value));
    public static readonly StyledProperty<ulong> ValidMaskProperty = AvaloniaProperty.Register<BitFieldIndicator, ulong>(nameof(ValidMask), ulong.MaxValue);
    public static readonly StyledProperty<int> BitCountProperty = AvaloniaProperty.Register<BitFieldIndicator, int>(nameof(BitCount), 16, validate: v => v is >= 1 and <= 64);
    public static readonly StyledProperty<int> ColumnsProperty = AvaloniaProperty.Register<BitFieldIndicator, int>(nameof(Columns), 8, validate: v => v is >= 1 and <= 64);
    public static readonly StyledProperty<BitFieldOrder> BitOrderProperty = AvaloniaProperty.Register<BitFieldIndicator, BitFieldOrder>(nameof(BitOrder), BitFieldOrder.MsbFirst, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<string> BitLabelsProperty = AvaloniaProperty.Register<BitFieldIndicator, string>(nameof(BitLabels), string.Empty);
    public static readonly StyledProperty<LedDisplayColor> LedColorProperty = AvaloniaProperty.Register<BitFieldIndicator, LedDisplayColor>(nameof(LedColor), LedDisplayColor.Green, validate: v => Enum.IsDefined(v));
    public static readonly StyledProperty<bool> ShowHexProperty = AvaloniaProperty.Register<BitFieldIndicator, bool>(nameof(ShowHex), true);
    public static readonly StyledProperty<bool> ShowBinaryProperty = AvaloniaProperty.Register<BitFieldIndicator, bool>(nameof(ShowBinary), false);
    public static readonly DirectProperty<BitFieldIndicator, IReadOnlyList<BitFieldReading>> ReadingsProperty = AvaloniaProperty.RegisterDirect<BitFieldIndicator, IReadOnlyList<BitFieldReading>>(nameof(Readings), c => c.Readings);
    public static readonly DirectProperty<BitFieldIndicator, string> HexTextProperty = AvaloniaProperty.RegisterDirect<BitFieldIndicator, string>(nameof(HexText), c => c.HexText);
    public static readonly DirectProperty<BitFieldIndicator, string> RawHexTextProperty = AvaloniaProperty.RegisterDirect<BitFieldIndicator, string>(nameof(RawHexText), c => c.RawHexText);
    public static readonly DirectProperty<BitFieldIndicator, string> BinaryTextProperty = AvaloniaProperty.RegisterDirect<BitFieldIndicator, string>(nameof(BinaryText), c => c.BinaryText);
    private IReadOnlyList<BitFieldReading> _readings = Array.Empty<BitFieldReading>();
    private string _hexText = "", _rawHexText = "", _binaryText = "";

    static BitFieldIndicator()
    {
        ValueProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
        ValidMaskProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
        BitCountProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
        BitOrderProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
        BitLabelsProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
        TitleProperty.Changed.AddClassHandler<BitFieldIndicator>((c, _) => c.Refresh());
    }
    public BitFieldIndicator() { Focusable = false; Refresh(); }
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public ulong Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public ulong ValidMask { get => GetValue(ValidMaskProperty); set => SetValue(ValidMaskProperty, value); }
    public int BitCount { get => GetValue(BitCountProperty); set => SetValue(BitCountProperty, value); }
    public int Columns { get => GetValue(ColumnsProperty); set => SetValue(ColumnsProperty, value); }
    public BitFieldOrder BitOrder { get => GetValue(BitOrderProperty); set => SetValue(BitOrderProperty, value); }
    /// <summary>Pipe-separated labels, indexed from bit zero, regardless of visual order.</summary>
    public string BitLabels { get => GetValue(BitLabelsProperty); set => SetValue(BitLabelsProperty, value); }
    public LedDisplayColor LedColor { get => GetValue(LedColorProperty); set => SetValue(LedColorProperty, value); }
    public bool ShowHex { get => GetValue(ShowHexProperty); set => SetValue(ShowHexProperty, value); }
    public bool ShowBinary { get => GetValue(ShowBinaryProperty); set => SetValue(ShowBinaryProperty, value); }
    public IReadOnlyList<BitFieldReading> Readings => _readings;
    /// <summary>Hexadecimal display; each nibble containing an unknown bit is shown as '?'.</summary>
    public string HexText => _hexText;
    /// <summary>Raw register bits within BitCount, ignoring validity. Not a verified measurement.</summary>
    public string RawHexText => _rawHexText;
    /// <summary>Binary reading in canonical MSB-first order; unknown bits are '?'.</summary>
    public string BinaryText => _binaryText;
    private void Refresh()
    {
        var readings = BitFieldModel.Read(Value, ValidMask, BitCount, BitOrder, BitLabels);
        SetAndRaise(ReadingsProperty, ref _readings, readings);
        SetAndRaise(HexTextProperty, ref _hexText, BitFieldModel.Hex(Value, ValidMask, BitCount));
        SetAndRaise(RawHexTextProperty, ref _rawHexText, BitFieldModel.RawHex(Value, BitCount));
        SetAndRaise(BinaryTextProperty, ref _binaryText, BitFieldModel.Binary(readings));
        IndustrialAutomationMetadata.Apply(this, Title, $"{BitCount} bits, hexadecimal {HexText}; " + string.Join("; ", readings.Select(r => $"bit {r.Index} {r.Label}: {r.State}")), "BitFieldIndicator");
    }
}
