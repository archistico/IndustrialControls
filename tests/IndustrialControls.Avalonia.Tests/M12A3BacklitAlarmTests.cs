using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12A3BacklitAlarmTests
{
    [Theory]
    [InlineData(AlarmPriority.Advisory)]
    [InlineData(AlarmPriority.Caution)]
    [InlineData(AlarmPriority.Warning)]
    [InlineData(AlarmPriority.Critical)]
    public Task AllAlarmPhasesKeepThreeLegendsReadable(AlarmPriority priority) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var alarm = new BacklitAlarmIndicator
        {
            Text = "PRESSURE", SecondaryText = "CHANNEL 01", Priority = priority,
            Width = 260, Height = 100, FlashIntervalMilliseconds = 5000
        };
        host.Children.Add(alarm);
        window.UpdateLayout();
        var lens = Assert.Single(alarm.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_AlarmLens");
        var legend = Assert.Single(alarm.GetVisualDescendants().OfType<Grid>(), g => g.Name == "PART_AlarmLegend");
        var labels = legend.GetVisualDescendants().OfType<TextBlock>().ToArray();
        Assert.Equal(3, labels.Length);
        Assert.Same(lens.GetVisualParent(), legend.GetVisualParent());
        var backing = Assert.IsType<Border>(legend.GetVisualParent()!.GetVisualParent());
        var backingColor = Assert.IsAssignableFrom<ISolidColorBrush>(backing.Background).Color;
        Assert.Equal(Color.Parse("#262B2E"), backingColor);
        void Check(AlarmIndicatorVisualState state, double opacity, bool illuminated, bool flash)
        {
            window.UpdateLayout();
            Assert.Equal(state, alarm.VisualState);
            Assert.Equal(flash, alarm.ShouldFlash);
            Assert.Equal(illuminated, alarm.IsIlluminated);
            Assert.Equal(opacity, alarm.EffectiveOpacity, 6);
            Assert.Equal(opacity, lens.Opacity, 6);
            Assert.Equal(1d, legend.Opacity);
            var lensColor = Assert.IsAssignableFrom<ISolidColorBrush>(lens.Background).Color;
            Assert.Equal(priority switch
            {
                AlarmPriority.Advisory => Color.Parse("#57A8E8"),
                AlarmPriority.Caution => Color.Parse("#F2DD4B"),
                AlarmPriority.Critical => Color.Parse("#F14C4C"),
                _ => Color.Parse("#FFB238")
            }, lensColor);
            Assert.Contains(labels, t => t.Text == alarm.Text);
            Assert.Contains(labels, t => t.Text == alarm.SecondaryText);
            Assert.Contains(labels, t => t.Text == alarm.StateText);
            foreach (var label in labels)
            {
                Assert.True(label.IsVisible);
                Assert.True(label.Bounds.Width > 0 && label.Bounds.Height > 0);
                for (global::Avalonia.Visual? visual = label; visual != alarm; visual = visual!.GetVisualParent())
                {
                    Assert.NotNull(visual);
                    Assert.Equal(1d, visual!.Opacity);
                    Assert.NotSame(lens, visual);
                }
                var ink = Assert.IsAssignableFrom<ISolidColorBrush>(label.Foreground);
                Assert.Equal(1d, ink.Opacity);
                Assert.Equal(byte.MaxValue, ink.Color.A);
                Assert.Equal(Assert.IsType<SolidColorBrush>(alarm.DisplayForegroundBrush).Color, ink.Color);
                Assert.True(Contrast(lensColor, backingColor, opacity, ink.Color) >= 4.5,
                    $"{priority}, {state}, opacity={opacity}: unreadable legend");
            }
        }
        Check(AlarmIndicatorVisualState.Clear, .18, false, false);
        alarm.Activate();
        // Activation joins the dispatcher phase, which may currently be dim.
        // Exercise the lit and dim presentations explicitly; shared phase is tested by F1.
        alarm.ApplyBlinkPhase(true);
        Check(AlarmIndicatorVisualState.NewAlarm, 1, true, true);
        alarm.ApplyBlinkPhase(false);
        Check(AlarmIndicatorVisualState.NewAlarm, .24, false, true);
        alarm.ApplyBlinkPhase(true);
        Check(AlarmIndicatorVisualState.NewAlarm, 1, true, true);
        alarm.ClearCondition();
        Check(AlarmIndicatorVisualState.ReturnedUnacknowledged, 1, true, true);
        alarm.ApplyBlinkPhase(false);
        Check(AlarmIndicatorVisualState.ReturnedUnacknowledged, .24, false, true);
        Assert.True(alarm.Acknowledge());
        Check(AlarmIndicatorVisualState.ReadyToReset, .52, true, false);
        Assert.True(alarm.Reset());
        Check(AlarmIndicatorVisualState.Clear, .18, false, false);
        alarm.Activate();
        Assert.True(alarm.Acknowledge());
        Check(AlarmIndicatorVisualState.AcknowledgedActive, .88, true, false);
        alarm.IsEnabled = false;
        Check(AlarmIndicatorVisualState.Disabled, .10, false, false);
        alarm.IsEnabled = true;
        Check(AlarmIndicatorVisualState.AcknowledgedActive, .88, true, false);
    });

    [Fact]
    public void ChangingPriorityAndLegendDuringDimPhasePreservesAlarmAndPhase()
    {
        var alarm = new BacklitAlarmIndicator();
        alarm.Activate();
        alarm.ApplyBlinkPhase(false);
        alarm.Priority = AlarmPriority.Critical;
        alarm.Text = "UPDATED";
        alarm.SecondaryText = "UPDATED CHANNEL";
        Assert.Equal(.24, alarm.EffectiveOpacity, 6);
        Assert.False(alarm.IsIlluminated);
        Assert.True(alarm.ShouldFlash);
        Assert.True(alarm.IsConditionActive);
        Assert.True(alarm.HasLatchedAlarm);
        Assert.False(alarm.IsAcknowledged);
        Assert.Equal(AlarmIndicatorVisualState.NewAlarm, alarm.VisualState);
        Assert.True(Contrast(Assert.IsType<SolidColorBrush>(alarm.DisplayBrush).Color,
            Color.Parse("#262B2E"), alarm.EffectiveOpacity,
            Assert.IsType<SolidColorBrush>(alarm.DisplayForegroundBrush).Color) >= 4.5);
    }

    private static double Contrast(Color lens, Color backing, double opacity, Color ink)
    {
        static double Linear(double channel) => channel <= .04045 ? channel / 12.92 : Math.Pow((channel + .055) / 1.055, 2.4);
        // Independent, conservatively rounded 8-bit composite.
        double Blend(byte a, byte b) => Linear(Math.Round(a * opacity + b * (1 - opacity)) / 255.0);
        var background = .2126 * Blend(lens.R, backing.R) + .7152 * Blend(lens.G, backing.G) + .0722 * Blend(lens.B, backing.B);
        var foreground = .2126 * Linear(ink.R / 255.0) + .7152 * Linear(ink.G / 255.0) + .0722 * Linear(ink.B / 255.0);
        return (Math.Max(background, foreground) + .05) / (Math.Min(background, foreground) + .05);
    }
}
