using System.Xml.Linq;
using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M10BitFieldTests
{
    [Theory]
    [InlineData(1, "0x1")]
    [InlineData(4, "0xF")]
    [InlineData(5, "0x1F")]
    [InlineData(8, "0xFF")]
    [InlineData(16, "0xFFFF")]
    [InlineData(32, "0xFFFFFFFF")]
    [InlineData(63, "0x7FFFFFFFFFFFFFFF")]
    [InlineData(64, "0xFFFFFFFFFFFFFFFF")]
    public void MaskIsExactAtEveryWordBoundary(int count, string expected)
    {
        var field = new BitFieldIndicator { BitCount = count, Value = ulong.MaxValue };
        Assert.Equal(expected, field.HexText);
        Assert.Equal(expected, field.RawHexText);
        Assert.Equal(new string('1', count), field.BinaryText);
        Assert.Equal(count, field.Readings.Count);
        Assert.Equal(ulong.MaxValue, field.Value);
        Assert.All(field.Readings, r => Assert.Equal(BitFieldState.On, r.State));
    }

    [Theory]
    [InlineData(BitFieldOrder.MsbFirst, 63, 0)]
    [InlineData(BitFieldOrder.LsbFirst, 0, 63)]
    public void EndpointBitsNeverAlias(BitFieldOrder order, int first, int last)
    {
        var field = new BitFieldIndicator { BitCount = 64, BitOrder = order, Value = (1UL << 63) | 1 };
        Assert.Equal(first, field.Readings[0].Index);
        Assert.Equal(last, field.Readings[^1].Index);
        Assert.Equal(BitFieldState.On, field.Readings[0].State);
        Assert.Equal(BitFieldState.On, field.Readings[^1].State);
        Assert.Equal(2, field.Readings.Count(r => r.State == BitFieldState.On));
        Assert.Equal("0x8000000000000001", field.HexText);
        Assert.Equal("1" + new string('0', 62) + "1", field.BinaryText);
    }

    [Theory]
    [InlineData(0, 0, "0x??", "????????")]
    [InlineData(0, 255, "0x00", "00000000")]
    [InlineData(255, 0, "0x??", "????????")]
    [InlineData(165, 239, "0x?5", "101?0101")]
    [InlineData(165, 254, "0xA?", "1010010?")]
    public void UnknownIsNeverInterpretedAsZero(int value, int mask, string hex, string binary)
    {
        var field = new BitFieldIndicator { BitCount = 8, Value = (ulong)value, ValidMask = (ulong)mask };
        Assert.Equal(hex, field.HexText);
        Assert.Equal(binary, field.BinaryText);
        Assert.Equal("0x" + value.ToString("X2"), field.RawHexText);
    }

    [Fact]
    public void UnusedBitsDoNotInvalidatePartialNibble()
    {
        var field = new BitFieldIndicator { BitCount = 5, Value = 31, ValidMask = 31 };
        Assert.Equal("0x1F", field.HexText);
        field.ValidMask = 15;
        Assert.Equal("0x?F", field.HexText);
    }

    [Fact]
    public void LabelsFollowIndexNotDisplayOrder()
    {
        var field = new BitFieldIndicator { BitCount = 3, BitLabels = " READY | RUN | FAULT " };
        Assert.Equal("FAULT", field.Readings[0].Label);
        var previous = field.Readings;
        field.BitOrder = BitFieldOrder.LsbFirst;
        Assert.Equal("READY", field.Readings[0].Label);
        Assert.Equal("FAULT", previous[0].Label);
        Assert.Equal("RUN", field.Readings[1].Label);
    }

    [Fact]
    public void WidthChangeDoesNotMutateRegisterOrValidity()
    {
        var field = new BitFieldIndicator { BitCount = 64, Value = ulong.MaxValue, ValidMask = ulong.MaxValue - 1 };
        field.BitCount = 8;
        Assert.Equal("0xF?", field.HexText);
        Assert.Equal(ulong.MaxValue, field.Value);
        Assert.Equal(ulong.MaxValue - 1, field.ValidMask);
        field.BitCount = 64;
        Assert.Equal("0xFFFFFFFFFFFFFFF?", field.HexText);
    }

    [Fact]
    public void PassiveAndAccessibleWithUnknownReading()
    {
        var field = new BitFieldIndicator { Title = "PLC 01", BitCount = 2, Value = 3, ValidMask = 1, BitLabels = "RUN|FAULT" };
        Assert.False(field.Focusable);
        Assert.Equal("PLC 01", AutomationProperties.GetName(field));
        var help = AutomationProperties.GetHelpText(field) ?? string.Empty;
        Assert.Contains("bit 1 FAULT: Unknown", help);
        Assert.Contains("bit 0 RUN: On", help);
        Assert.Contains("0x?", help);
    }

    [Fact]
    public void DefaultIsSixteenBitsAndFullyValid()
    {
        var field = new BitFieldIndicator();
        Assert.Equal(16, field.BitCount);
        Assert.Equal(8, field.Columns);
        Assert.Equal(ulong.MaxValue, field.ValidMask);
        Assert.Equal("0x0000", field.HexText);
        Assert.True(field.ShowHex);
        Assert.False(field.ShowBinary);
    }

    [Fact]
    public void PhysicalBitCellHasNoChangingNumericCaption()
    {
        var dial = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Assets", "BitFieldDial.cs"));
        Assert.DoesNotContain("BitFieldModel.Symbol(bit.State)", dial);
        Assert.Contains("bit.Index.ToString", dial);
        Assert.Contains("Label(context, bit.Label", dial);
        Assert.Contains("context.DrawEllipse(bit.State", dial);
        Assert.Contains("context.DrawLine(Cross", dial);
    }

    [Fact]
    public void CatalogUsesOriginalLedRendererAndHasSixExamples()
    {
        var theme = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var block = Assert.Single(theme.Descendants(), x => x.Name.LocalName == "ControlTheme" &&
            (string?)x.Attribute("TargetType") == "controls:BitFieldIndicator");
        var readout = Assert.Single(block.Descendants(), x => x.Name.LocalName == "LedMatrixDisplay");
        Assert.Equal("{TemplateBinding HexText}", (string?)readout.Attribute("Text"));
        Assert.Equal(6, demo.Descendants().Count(x => x.Name.LocalName == "BitFieldIndicator"));
    }
}

