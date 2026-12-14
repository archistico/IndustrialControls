using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C5TechnicalGlyphTests
{
    [Theory]
    [InlineData('m', "00000/00000/11010/10101/10101/10101/10101")]
    [InlineData('k', "10000/10000/10010/10100/11000/10100/10010")]
    [InlineData('n', "00000/00000/11110/10001/10001/10001/10001")]
    [InlineData('s', "00000/00000/01111/10000/01110/00001/11110")]
    [InlineData('h', "10000/10000/11110/10001/10001/10001/10001")]
    [InlineData('²', "01110/00010/01110/01000/01110/00000/00000")]
    [InlineData('³', "01110/00010/01110/00010/01110/00000/00000")]
    [InlineData('‰', "11000/11001/00010/00100/01000/11011/11011")]
    [InlineData('€', "00111/01000/11110/01000/11110/01000/00111")]
    public void TechnicalGlyphUsesExpectedDotsInBothCellSizes(char character, string expected)
    {
        var glyph = LedMatrixFont.Glyph(character);
        var rows = expected.Split('/');
        Assert.NotEqual(0UL, glyph);
        Assert.True(glyph < (1UL << 35));
        for (var row = 0; row < 7; row++)
            for (var column = 0; column < 5; column++)
                Assert.Equal(rows[row][column] == '1',
                    LedMatrixFont.IsLit(glyph, LedMatrixSize.Font5x7, column, row));
        for (var row = 0; row < 9; row++)
            for (var column = 0; column < 7; column++)
                Assert.Equal(LedMatrixFont.IsLit(glyph, LedMatrixSize.Font5x7, column - 1, row - 1),
                    LedMatrixFont.IsLit(glyph, LedMatrixSize.Font7x9, column, row));
    }

    [Fact]
    public void AllOriginalCanonicalMasksRemainExact()
    {
        // Frozen from M12C4: the original alphabet is the visual baseline.
        (char Character, ulong Mask)[] original =
        [
            ('A', 0x4631FC62EUL),
            ('B', 0x7A31F463EUL),
            ('C', 0x3A308422EUL),
            ('D', 0x7A318C63EUL),
            ('E', 0x7E10F421FUL),
            ('F', 0x4210F421FUL),
            ('G', 0x3E31BC22EUL),
            ('H', 0x4631FC631UL),
            ('I', 0x38842108EUL),
            ('J', 0x324210847UL),
            ('K', 0x4654C5251UL),
            ('L', 0x7E1084210UL),
            ('M', 0x4631AD771UL),
            ('N', 0x46319D731UL),
            ('O', 0x3A318C62EUL),
            ('P', 0x4210F463EUL),
            ('Q', 0x36558C62EUL),
            ('R', 0x4654F463EUL),
            ('S', 0x78217420FUL),
            ('T', 0x10842109FUL),
            ('U', 0x3A318C631UL),
            ('V', 0x11518C631UL),
            ('W', 0x4775AC631UL),
            ('X', 0x462A22A31UL),
            ('Y', 0x108422A31UL),
            ('Z', 0x7E082083FUL),
            ('0', 0x3A39ACE2EUL),
            ('1', 0x388421184UL),
            ('2', 0x7D041062EUL),
            ('3', 0x78217043EUL),
            ('4', 0x085F928C2UL),
            ('5', 0x7821F421FUL),
            ('6', 0x3A31F420EUL),
            ('7', 0x21082083FUL),
            ('8', 0x3A317462EUL),
            ('9', 0x38217C62EUL),
            (' ', 0x000000000UL),
            ('!', 0x100421084UL),
            ('"', 0x00000294AUL),
            ('#', 0x295F57D4AUL),
            ('$', 0x13C5751E4UL),
            ('%', 0x4E6820B39UL),
            ('&', 0x36554524CUL),
            ('\'', 0x000002084UL),
            ('(', 0x088842082UL),
            (')', 0x208210888UL),
            ('*', 0x02AEFBAA0UL),
            ('+', 0x0084F9080UL),
            (',', 0x208000000UL),
            ('-', 0x0000F8000UL),
            ('.', 0x100000000UL),
            ('/', 0x420820821UL),
            (':', 0x008401080UL),
            (';', 0x208401080UL),
            ('<', 0x044441041UL),
            ('=', 0x001F07C00UL),
            ('>', 0x410411110UL),
            ('?', 0x10041062EUL),
            ('@', 0x3A17ADE2EUL),
            ('[', 0x39084210EUL),
            ('\\', 0x042222210UL),
            (']', 0x38421084EUL),
            ('^', 0x000004544UL),
            ('_', 0x7C0000000UL),
            ('`', 0x000000888UL),
            ('{', 0x0C8441083UL),
            ('|', 0x108421084UL),
            ('}', 0x608411098UL),
            ('~', 0x0000B2400UL),
            ('°', 0x000032526UL),
            ('±', 0x7C0427C84UL),
            ('×', 0x022A22A20UL),
            ('÷', 0x0080F8080UL),
            ('Ω', 0x6D4A8C62EUL),
            ('µ', 0x43D18C400UL),
            ('Δ', 0x7E3152884UL),
            ('←', 0x0088FA080UL),
            ('→', 0x0082F8880UL),
            ('↑', 0x1084255C4UL),
            ('↓', 0x11D521084UL),
            ('≤', 0x7C0222082UL),
            ('≥', 0x7C0820888UL),
            ('≠', 0x411F27C41UL),
            ('À', 0x463F8B888UL),
            ('È', 0x7E1E87C88UL),
            ('É', 0x7E1E87C82UL),
            ('Ì', 0x388423888UL),
            ('Ò', 0x3A318B888UL),
            ('Ù', 0x3A318C488UL),
        ];
        foreach (var (character, mask) in original)
            Assert.Equal(mask, LedMatrixFont.Glyph(character));
    }

    [Fact]
    public void NewMasksAreDistinctFromAllLegacyMasksAndEachOther()
    {
        var original = Enumerable.Range(32, 95).Select(i => (char)i)
            .Where(c => !char.IsLower(c)).Concat("°±×÷ΩµΔ←→↑↓≤≥≠ÀÈÉÌÒÙ")
            .Select(LedMatrixFont.Glyph).ToHashSet();
        foreach (var character in "mknsh²³‰€")
            Assert.True(original.Add(LedMatrixFont.Glyph(character)), $"Duplicate glyph: {character}");
    }

    [Theory]
    [InlineData("mA", "MA")]
    [InlineData("mW", "MW")]
    [InlineData("m³/h", "M³/H")]
    public void EngineeringUnitsHaveDifferentRasterMasks(string first, string second)
    {
        Assert.NotEqual(first.Select(LedMatrixFont.Glyph).ToArray(), second.Select(LedMatrixFont.Glyph).ToArray());
    }

    [Theory]
    [InlineData(LedMatrixSize.Font5x7)]
    [InlineData(LedMatrixSize.Font7x9)]
    public Task StaticAndScrollingTemplatesPreserveTechnicalText(LedMatrixSize size) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        const string text = "mA MA mW MW m³/h µs ²‰€";
        var display = new LedMatrixDisplay { Text = text, MatrixSize = size, Height = 54 };
        var marquee = new LedMarqueeDisplay { Text = text, MatrixSize = size, Height = 54,
            IsRunning = false, AutoFitVisibleCharacters = false, VisibleCharacters = text.Length };
        host.Children.Add(display);
        host.Children.Add(marquee);
        window.UpdateLayout();
        var staticDial = Assert.Single(display.GetVisualDescendants().OfType<LedMatrixDial>());
        var scrollingDial = Assert.Single(marquee.GetVisualDescendants().OfType<LedMatrixDial>());
        Assert.Equal(text, display.Text);
        Assert.Equal(text, staticDial.Text);
        Assert.Equal(LedMatrixSize.Font7x9, staticDial.MatrixSize);
        Assert.Equal(text.Length, marquee.EffectiveVisibleCharacters);
        for (var i = 0; i < text.Length; i++) marquee.AdvanceForDiagnostics();
        window.UpdateLayout();
        Assert.Equal(text, marquee.Text);
        Assert.Equal(text, marquee.DisplayText);
        Assert.Equal(text, scrollingDial.Text);
        Assert.Equal(LedMatrixSize.Font7x9, scrollingDial.MatrixSize);
    }, width: 800, height: 240);
}
