using System.Collections;
using System.Globalization;
using System.Resources;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M12F4G3AMatrixResourceAuditTests
{
    private static int? Capacity(string key) => key switch
    {
        "Alarm.ReturnedDescription" or "Counter.State.Numeric" => null,
        "ValvePosition.Uncertain" or "ValvePosition.Mismatch" => 20,
        "Pid.Reading.Overflow" => 8,
        "Pid.Reading.Uncertain" => 9,
        _ => key.Split('.')[0] switch
        {
            "Gauge" => 12, "Quality" => 11, "Alarm" => 14, "Level" => 13,
            "Tank" => 14, "Valve" => 7, "ValvePosition" => 12,
            "Confirmation" or "KeySwitch" or "StackLight" or "Equipment" => 11,
            _ when key.StartsWith("Knob.Diagnostic.", StringComparison.Ordinal) => 11,
            _ when key.StartsWith("Counter.State.", StringComparison.Ordinal) => 12,
            _ when key.StartsWith("Pid.Reading.", StringComparison.Ordinal) => 13,
            _ when key.StartsWith("Pid.Summary.", StringComparison.Ordinal) => 14,
            _ when key.StartsWith("Pid.Outcome.", StringComparison.Ordinal) => 13,
            _ when key.StartsWith("Interlock.State.", StringComparison.Ordinal) => 11,
            _ when key.StartsWith("Interlock.Count.", StringComparison.Ordinal) => 18,
            _ when key.StartsWith("Interlock.Reason.", StringComparison.Ordinal) => 40,
            _ => null
        }
    };

    [Theory]
    [InlineData("en-US")]
    [InlineData("es-ES")]
    [InlineData("tr-TR")]
    [InlineData("ja-JP")]
    [InlineData("ar-SA")]
    public void AllNeutralKeysResolveWithoutSatellites(string name)
    {
        var culture = CultureInfo.GetCultureInfo(name);
        var manager = new ResourceManager("IndustrialControls.Avalonia.Resources.ReadoutStrings", typeof(ReadoutStrings).Assembly);
        var set = manager.GetResourceSet(CultureInfo.InvariantCulture, true, false)!;
        int count = 0, bounded = 0;
        foreach (DictionaryEntry entry in set)
        {
            var key = Assert.IsType<string>(entry.Key);
            var neutral = Assert.IsType<string>(entry.Value);
            Assert.False(string.IsNullOrWhiteSpace(neutral), key);
            Assert.Equal(neutral, ReadoutStrings.Text(key, culture));
            if (Capacity(key) is int cells)
            {
                Assert.True(StatusReadoutPresentation.Fits(neutral, cells), key);
                Assert.Equal(neutral, ReadoutStrings.Caption(key, cells, culture));
                bounded++;
            }
            count++;
        }
        Assert.Equal(224, count);
        Assert.Equal(110, bounded); // synchronized with static audit below
    }

    [Fact]
    public void ItalianSatelliteMatchesAllKeysAndDisplayCapacities()
    {
        var manager = new ResourceManager("IndustrialControls.Avalonia.Resources.ReadoutStrings", typeof(ReadoutStrings).Assembly);
        var neutral = manager.GetResourceSet(CultureInfo.InvariantCulture, true, false)!;
        var italian = Assert.IsAssignableFrom<ResourceSet>(manager.GetResourceSet(CultureInfo.GetCultureInfo("it"), true, false));
        var culture = CultureInfo.GetCultureInfo("it-IT");
        Assert.Equal(neutral.Cast<DictionaryEntry>().Count(), italian.Cast<DictionaryEntry>().Count());
        foreach (DictionaryEntry entry in neutral)
        {
            var key = (string)entry.Key;
            var text = italian.GetString(key);
            Assert.False(string.IsNullOrWhiteSpace(text), key);
            var original = (string)entry.Value!;
            Assert.Equal(original.StartsWith(' '), text.StartsWith(' '));
            Assert.Equal(original.EndsWith(' '), text.EndsWith(' '));
            Assert.Equal(text, ReadoutStrings.Text(key, culture));
            if (Capacity(key) is int cells)
            {
                Assert.True(StatusReadoutPresentation.Fits(text, cells), $"{key} [{text}] exceeds {cells} cells or uses an unsupported glyph");
                Assert.Equal(text, ReadoutStrings.Caption(key, cells, culture));
            }
        }
    }

    [Fact]
    public void MissingNeutralKeyIsAnExplicitError()
    {
        const string key = "G3A.Nonexistent";
        Assert.Throws<InvalidOperationException>(() => ReadoutStrings.Text(key));
        Assert.Throws<InvalidOperationException>(() => ReadoutStrings.Caption(key, 7, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(null, 7, false)]
    [InlineData("", 7, true)]
    [InlineData("1234567", 7, true)]
    [InlineData("12345678", 7, false)]
    [InlineData("?", 1, true)]
    [InlineData("位置", 7, false)]
    [InlineData("😀", 7, false)]
    [InlineData("A\nB", 7, false)]
    [InlineData("A\tB", 7, false)]
    [InlineData("m³/h", 4, true)]
    [InlineData("µs", 2, true)]
    [InlineData("e\u0301", 2, false)]
    public void MatrixFitRejectsLossAndOverflow(string? text, int cells, bool fits)
    {
        Assert.Equal(fits, StatusReadoutPresentation.Fits(text, cells));
        Assert.Equal(fits ? text!.PadRight(cells) : "", StatusReadoutPresentation.Pad(text, cells));
    }

    [Theory]
    [InlineData("mA", "MA", false)]
    [InlineData("kW", "KW", false)]
    [InlineData("m³/h", "M³/H", false)]
    [InlineData("pA", "PA", true)]
    [InlineData("Pa", "PA", true)]
    [InlineData("Hz", "HZ", true)]
    [InlineData("μ", "µ", true)]
    [InlineData("−", "-", true)]
    public void TechnicalCaseAndAliasesRemainExplicit(string a, string b, bool equal)
    {
        Assert.Equal(equal, a.Select(LedMatrixFont.Glyph).SequenceEqual(b.Select(LedMatrixFont.Glyph)));
    }

    [Theory]
    [InlineData("ONLINE", 360, true)]
    [InlineData("OFFLINE", 359, false)]
    [InlineData("OFFLINE", 360, true)]
    [InlineData("Service", 480, false)]
    [InlineData("位置", 480, false)]
    [InlineData("TOO LONG", 480, false)]
    [InlineData("", 480, false)]
    [InlineData("ONLINE", double.NaN, false)]
    public void ScreenFallbackIsComplementaryAndCultureIndependent(string text, double width, bool matrix)
    {
        foreach (var culture in new[] { CultureInfo.InvariantCulture, CultureInfo.GetCultureInfo("tr-TR") })
        {
            object?[] values = [text, width];
            Assert.Equal(matrix, Assert.IsType<bool>(ThemeConverters.ScreenStatusMatrix.Convert(values, typeof(bool), null, culture)));
            Assert.Equal(!matrix, Assert.IsType<bool>(ThemeConverters.ScreenStatusText.Convert(values, typeof(bool), null, culture)));
        }
    }
}
