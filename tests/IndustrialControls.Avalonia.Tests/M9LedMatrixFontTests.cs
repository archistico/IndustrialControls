using System.Xml.Linq;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9LedMatrixFontTests
{
    [Fact]
    public void PrintableAsciiIsCoveredAndRemainingUppercaseAliasesAreStable()
    {
        var fallback = LedMatrixFont.Glyph('?');
        for (var code = 32; code <= 126; code++)
        {
            var character = (char)code;
            var glyph = LedMatrixFont.Glyph(character);
            if ("mknsh".Contains(character))
                Assert.NotEqual(LedMatrixFont.Glyph(char.ToUpperInvariant(character)), glyph);
            else
                Assert.Equal(LedMatrixFont.Glyph(char.ToUpperInvariant(character)), glyph);
            Assert.True(glyph < (1UL << 35));
            if (character != '?') Assert.NotEqual(fallback, glyph);
            if (character != ' ') Assert.NotEqual(0UL, glyph);
        }
        Assert.Equal(0UL, LedMatrixFont.Glyph(' '));
    }

    [Theory]
    [InlineData('O', '0')]
    [InlineData('I', '1')]
    [InlineData('S', '5')]
    [InlineData('B', '8')]
    [InlineData('Z', '2')]
    public void SimilarLookingCharactersHaveDistinctMasks(char left, char right) =>
        Assert.NotEqual(LedMatrixFont.Glyph(left), LedMatrixFont.Glyph(right));

    [Fact]
    public void LetterAUsesExpectedPhysicalDots()
    {
        var rows = new[] { "01110", "10001", "10001", "11111", "10001", "10001", "10001" };
        for (var row = 0; row < 7; row++)
            for (var column = 0; column < 5; column++)
                Assert.Equal(rows[row][column] == '1',
                    LedMatrixFont.IsLit(LedMatrixFont.Glyph('A'), LedMatrixSize.Font5x7, column, row));
    }

    [Fact]
    public void SevenByNineCellPreservesGlyphAndUnlitBorder()
    {
        foreach (var character in "AZ019?±°ΩµΔÀÈÉÌÒÙ")
        {
            var glyph = LedMatrixFont.Glyph(character);
            for (var row = 0; row < 9; row++)
                for (var column = 0; column < 7; column++)
                    Assert.Equal(LedMatrixFont.IsLit(glyph, LedMatrixSize.Font5x7, column - 1, row - 1),
                        LedMatrixFont.IsLit(glyph, LedMatrixSize.Font7x9, column, row));
        }
    }

    [Fact]
    public void EngineeringSymbolsAreDistinctAndTypographicAliasesAreExplicit()
    {
        var symbols = "°±×÷ΩµΔ←→↑↓≤≥≠ÀÈÉÌÒÙ";
        var masks = symbols.Select(LedMatrixFont.Glyph).ToArray();
        Assert.Equal(symbols.Length, masks.Distinct().Count());
        Assert.DoesNotContain(LedMatrixFont.Glyph('?'), masks);
        Assert.Equal(LedMatrixFont.Glyph('-'), LedMatrixFont.Glyph('—'));
        Assert.Equal(LedMatrixFont.Glyph('µ'), LedMatrixFont.Glyph('μ'));
        Assert.Equal(LedMatrixFont.Glyph('È'), LedMatrixFont.Glyph('è'));
        Assert.Equal(LedMatrixFont.Glyph('?'), LedMatrixFont.Glyph('中'));
    }

    [Fact]
    public void AllUppercaseDigitsAndPunctuationHaveDistinctMasks()
    {
        var masks = Enumerable.Range(32, 95).Select(x => (char)x)
            .Where(x => !char.IsLower(x)).Select(LedMatrixFont.Glyph).ToArray();
        Assert.Equal(masks.Length, masks.Distinct().Count());
    }

    [Theory]
    [InlineData(LedMatrixSize.Font5x7, 0)]
    [InlineData(LedMatrixSize.Font5x7, 1)]
    [InlineData(LedMatrixSize.Font7x9, 8)]
    public void LayoutFitsAndKeepsSquareDotPitch(LedMatrixSize size, int spacing)
    {
        var layout = LedMatrixLayout.Create(16, size, spacing, 400, 50);
        Assert.Equal(16, layout.Cells);
        Assert.False(layout.IsTruncated);
        Assert.InRange(layout.Pitch, LedMatrixLayout.MinimumPitch, LedMatrixLayout.NominalPitch);
        Assert.True(layout.GridColumns * layout.Pitch <= 400 + 1e-8);
        Assert.True(layout.Rows * layout.Pitch <= 50);
    }

    [Fact]
    public void SmallLayoutTruncatesOnlyWholeCellsWithDots()
    {
        const string text = "VALIDATION PENDING";
        var layout = LedMatrixLayout.Create(text.Length, LedMatrixSize.Font5x7, 1, 50, 25);
        Assert.True(layout.IsTruncated);
        Assert.InRange(layout.Cells, 3, 5);
        Assert.Equal('.', layout.CharacterAt(text, layout.Cells - 1));
        Assert.Equal('V', layout.CharacterAt(text, 0));
    }

    [Fact]
    public void PathologicalLengthAndBoundsAreBounded()
    {
        var layout = LedMatrixLayout.Create(int.MaxValue, LedMatrixSize.Font7x9, 8, 1e100, 1e100);
        Assert.Equal(LedMatrixLayout.MaximumCells, layout.Cells);
        Assert.True(layout.IsTruncated);
        Assert.Equal(LedMatrixLayout.ContentColumns(200, 7, 8), layout.GridColumns);
        Assert.Equal(0, LedMatrixLayout.Create(10, LedMatrixSize.Font5x7, 1, 0, 20).Cells);
        Assert.Equal(0, LedMatrixLayout.Create(10, LedMatrixSize.Font5x7, 1, 100, double.NaN).Cells);
    }

    [Fact]
    public void BothThemesUseDotRendererAndMarqueeUsesDisplayWindow()
    {
        var theme = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "Industrial90.axaml"));
        XNamespace avalonia = "https://github.com/avaloniaui";
        foreach (var name in new[] { "LedMatrixDisplay", "LedMarqueeDisplay" })
        {
            var block = Assert.Single(theme.Descendants(avalonia + "ControlTheme"),
                x => (string?)x.Attribute("TargetType") == "controls:" + name);
            var dial = Assert.Single(block.Descendants(), x => x.Name.LocalName == "LedMatrixDial");
            Assert.Equal(name == "LedMatrixDisplay" ? "{TemplateBinding Text}" : "{TemplateBinding DisplayText}",
                (string?)dial.Attribute("Text"));
            Assert.Equal("{TemplateBinding MatrixSize}", (string?)dial.Attribute("MatrixSize"));
            Assert.Equal("{TemplateBinding CharacterSpacing}", (string?)dial.Attribute("CharacterSpacing"));
            Assert.Equal("{TemplateBinding EffectiveOpacity}", (string?)dial.Attribute("Brightness"));
            Assert.Empty(block.Descendants(avalonia + "TextBlock"));
        }
    }

    [Fact]
    public void ReleasePanelUsesGreenAndRedMatrixDisplays()
    {
        var demo = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "Assets", "DemoMainWindow.axaml"));
        var panel = Assert.Single(demo.Descendants(), x => x.Name.LocalName == "IndustrialPanel" &&
            (string?)x.Attribute("Header") == "M10 DEVELOPMENT BUILD");
        var displays = panel.Descendants().Where(x => x.Name.LocalName == "LedMatrixDisplay").ToArray();
        Assert.Equal(2, displays.Length);
        Assert.Equal("Green", (string?)displays[0].Attribute("LedColor"));
        Assert.Equal("Red", (string?)displays[1].Attribute("LedColor"));
        Assert.Equal("VALIDATION PENDING", (string?)displays[1].Attribute("Text"));
    }
}
