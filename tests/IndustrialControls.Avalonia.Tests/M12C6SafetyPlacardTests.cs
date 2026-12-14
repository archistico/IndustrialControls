using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12C6SafetyPlacardTests
{
    [Theory]
    [InlineData(SafetyPlacardIcon.Information)]
    [InlineData(SafetyPlacardIcon.Warning)]
    [InlineData(SafetyPlacardIcon.ElectricalHazard)]
    [InlineData(SafetyPlacardIcon.Radiation)]
    [InlineData(SafetyPlacardIcon.HotSurface)]
    [InlineData(SafetyPlacardIcon.Mandatory)]
    public Task AllIconsUseVectorTemplateRatherThanFontGlyph(SafetyPlacardIcon icon) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var placard = new SafetyPlacard { Icon = icon, Title = "TEST HEADER", Text = "TEST MESSAGE", Width = 300 };
        host.Children.Add(placard);
        window.UpdateLayout();
        var dial = Assert.Single(placard.GetVisualDescendants().OfType<SafetyPlacardPictogram>());
        Assert.Equal(icon, dial.Icon);
        Assert.Equal(icon, SafetyPlacardPictogram.EffectiveIcon(dial.Icon));
        Assert.False(dial.IsHitTestVisible);
        Assert.Equal(62d, dial.Bounds.Width);
        Assert.Equal(62d, dial.Bounds.Height);
        var labels = placard.GetVisualDescendants().OfType<TextBlock>().ToArray();
        Assert.Single(labels, label => label.Text == placard.Title);
        Assert.Single(labels, label => label.Text == placard.Text);
        Assert.DoesNotContain(labels, label => label.Text == placard.IconGlyph);
    });

    [Theory]
    [InlineData(SafetyPlacardLevel.Information, "#2878A8")]
    [InlineData(SafetyPlacardLevel.Notice, "#1D5A8A")]
    [InlineData(SafetyPlacardLevel.Caution, "#F2DD4B")]
    [InlineData(SafetyPlacardLevel.Warning, "#E67E22")]
    [InlineData(SafetyPlacardLevel.Danger, "#B91F28")]
    public void HeaderPaletteRetainsContrast(SafetyPlacardLevel level, string expected)
    {
        var placard = new SafetyPlacard { Level = level };
        var background = Assert.IsAssignableFrom<ISolidColorBrush>(placard.HeaderBrush).Color;
        var foreground = Assert.IsAssignableFrom<ISolidColorBrush>(placard.HeaderForegroundBrush).Color;
        Assert.Equal(Color.Parse(expected), background);
        Assert.True(Contrast(background, foreground) >= 4.5);
    }

    [Fact]
    public Task LevelAndIconRemainIndependentAndReactive() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var placard = new SafetyPlacard { Width = 300, Title = "CUSTOM", Text = "Message", Icon = SafetyPlacardIcon.HotSurface };
        host.Children.Add(placard);
        window.UpdateLayout();
        var title = Assert.Single(placard.GetVisualDescendants().OfType<TextBlock>(), x => x.Name == "PART_PlacardTitle");
        var dial = Assert.Single(placard.GetVisualDescendants().OfType<SafetyPlacardPictogram>());
        var screws = placard.GetVisualDescendants().OfType<Ellipse>().ToArray();
        Assert.Equal(2, screws.Length);
        Assert.All(screws, screw => Assert.True(screw.IsVisible));
        Assert.Equal(FontStyle.Normal, title.FontStyle);
        placard.Level = SafetyPlacardLevel.Notice;
        placard.ShowFasteners = false;
        window.UpdateLayout();
        Assert.Equal(FontStyle.Italic, title.FontStyle);
        Assert.Equal(SafetyPlacardIcon.HotSurface, dial.Icon);
        Assert.All(screws, screw => Assert.False(screw.IsVisible));
        placard.Icon = SafetyPlacardIcon.Information;
        placard.Level = SafetyPlacardLevel.Danger;
        window.UpdateLayout();
        Assert.Equal(FontStyle.Normal, title.FontStyle);
        Assert.Equal(SafetyPlacardIcon.Information, dial.Icon);
        Assert.Equal("i", placard.IconGlyph);
        Assert.Equal("CUSTOM", title.Text);
        Assert.Equal("Message", placard.Text);
    });

    [Fact]
    public void UnknownIconKeepsLegacyGeneralWarningFallback()
    {
        var invalid = (SafetyPlacardIcon)999;
        var placard = new SafetyPlacard { Icon = invalid };
        Assert.Equal(invalid, placard.Icon);
        Assert.Equal("!", placard.IconGlyph);
        Assert.Equal(SafetyPlacardIcon.Warning, SafetyPlacardPictogram.EffectiveIcon(invalid));
    }

    private static double Contrast(Color first, Color second)
    {
        static double Linear(byte value)
        {
            var s = value / 255d;
            return s <= .04045 ? s / 12.92 : Math.Pow((s + .055) / 1.055, 2.4);
        }
        static double Luminance(Color color) => .2126 * Linear(color.R) + .7152 * Linear(color.G) + .0722 * Linear(color.B);
        var a = Luminance(first);
        var b = Luminance(second);
        return (Math.Max(a, b) + .05) / (Math.Min(a, b) + .05);
    }
}
