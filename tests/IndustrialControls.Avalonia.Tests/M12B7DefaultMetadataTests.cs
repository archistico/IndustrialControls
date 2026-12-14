using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B7DefaultMetadataTests
{
    private static Style FractionalStyle() => new(x => x.OfType<IndustrialSlider>())
    {
        Setters =
        {
            new Setter(IndustrialSlider.MinimumProperty, 0.0),
            new Setter(IndustrialSlider.MaximumProperty, 1.0),
            new Setter(IndustrialSlider.SmallChangeProperty, 0.1),
            new Setter(IndustrialSlider.LargeChangeProperty, 0.25),
            new Setter(IndustrialSlider.TickFrequencyProperty, 0.125),
            new Setter(IndustrialSlider.IsSnapToTickEnabledProperty, false)
        }
    };

    [Fact]
    public void DefaultsRemainCompatible()
    {
        var slider = new IndustrialSlider();
        Assert.Equal(0.0, slider.Minimum);
        Assert.Equal(100.0, slider.Maximum);
        Assert.Equal(1.0, slider.SmallChange);
        Assert.Equal(10.0, slider.LargeChange);
        Assert.Equal(1.0, slider.TickFrequency);
        Assert.True(slider.Focusable);
        Assert.True(slider.IsSnapToTickEnabled);
        Assert.False(slider.DeferOperatorCommit);
        Assert.False(slider.HasManagedInput);
        var gauge = new DeviationGauge();
        Assert.Equal(-100.0, gauge.Minimum);
        Assert.Equal(100.0, gauge.Maximum);
        Assert.Equal(0.5, gauge.NormalizedValue);
        Assert.Equal(0.0, new LinearGauge().Minimum);
    }

    [Fact]
    public Task DeviationStyleCanOverrideDefaultsAndLocalValuesWin() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var style = new Style(x => x.OfType<DeviationGauge>())
            {
                Setters =
                {
                    new Setter(GaugeBase.MinimumProperty, -20.0),
                    new Setter(GaugeBase.MaximumProperty, 80.0)
                }
            };
            host.Styles.Add(style);
            var gauge = new DeviationGauge { Value = 30 };
            host.Children.Add(gauge);
            window.UpdateLayout();
            Assert.Equal(-20.0, gauge.Minimum);
            Assert.Equal(80.0, gauge.Maximum);
            Assert.Equal(0.5, gauge.NormalizedValue, 10);
            gauge.Maximum = 180;
            Assert.Equal(180.0, gauge.Maximum);
            Assert.Equal(0.25, gauge.NormalizedValue, 10);
            gauge.ClearValue(GaugeBase.MaximumProperty);
            Assert.Equal(80.0, gauge.Maximum);
            Assert.Equal(0.5, gauge.NormalizedValue, 10);
            host.Styles.Remove(style);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(-100.0, gauge.Minimum);
            Assert.Equal(100.0, gauge.Maximum);
        });

    [Fact]
    public Task SliderStylesCanConfigureFractionalRangeAndLocalOverride() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var style = FractionalStyle();
            host.Styles.Add(style);
            var slider = new IndustrialSlider { Value = 0.375 };
            host.Children.Add(slider);
            window.UpdateLayout();
            Assert.Equal(0.0, slider.Minimum);
            Assert.Equal(1.0, slider.Maximum);
            Assert.Equal(0.1, slider.SmallChange);
            Assert.Equal(0.25, slider.LargeChange);
            Assert.Equal(0.125, slider.TickFrequency);
            Assert.False(slider.IsSnapToTickEnabled);
            slider.TickFrequency = 0.25;
            slider.IsSnapToTickEnabled = true;
            Assert.Equal(0.25, slider.TickFrequency);
            Assert.True(slider.IsSnapToTickEnabled);
            slider.ClearValue(IndustrialSlider.TickFrequencyProperty);
            slider.ClearValue(IndustrialSlider.IsSnapToTickEnabledProperty);
            Assert.Equal(0.125, slider.TickFrequency);
            Assert.False(slider.IsSnapToTickEnabled);
            host.Styles.Remove(style);
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(100.0, slider.Maximum);
            Assert.Equal(1.0, slider.TickFrequency);
            Assert.True(slider.IsSnapToTickEnabled);
        });

    [Fact]
    public Task BindingsOverrideStylesAndRemainLive() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            host.Styles.Add(FractionalStyle());
            var source = new IndustrialSlider { TickFrequency = 0.25, IsSnapToTickEnabled = true };
            var slider = new IndustrialSlider();
            host.Children.Add(slider);
            using var tick = slider.Bind(IndustrialSlider.TickFrequencyProperty,
                source.GetObservable(IndustrialSlider.TickFrequencyProperty));
            using var snap = slider.Bind(IndustrialSlider.IsSnapToTickEnabledProperty,
                source.GetObservable(IndustrialSlider.IsSnapToTickEnabledProperty));
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(0.25, slider.TickFrequency);
            Assert.True(slider.IsSnapToTickEnabled);
            source.TickFrequency = 0.0625;
            source.IsSnapToTickEnabled = false;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(0.0625, slider.TickFrequency);
            Assert.False(slider.IsSnapToTickEnabled);
            var gaugeSource = new DeviationGauge { Minimum = -5, Maximum = 5 };
            var gauge = new DeviationGauge();
            host.Children.Add(gauge);
            using var minimum = gauge.Bind(GaugeBase.MinimumProperty, gaugeSource.GetObservable(GaugeBase.MinimumProperty));
            using var maximum = gauge.Bind(GaugeBase.MaximumProperty, gaugeSource.GetObservable(GaugeBase.MaximumProperty));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(-5.0, gauge.Minimum);
            Assert.Equal(5.0, gauge.Maximum);
            gaugeSource.Maximum = 10;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(10.0, gauge.Maximum);
        });

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task FractionalKeyboardHonorsStyleAndCommitMode(bool deferred, bool snap) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            host.Styles.Add(FractionalStyle());
            var slider = new IndustrialSlider
            {
                Value = 0.25, DeferOperatorCommit = deferred,
                IsSnapToTickEnabled = snap, Height = 100
            };
            host.Children.Add(slider);
            window.UpdateLayout();
            Assert.Equal(1.0, slider.Maximum);
            Assert.Equal(0.125, slider.TickFrequency);
            Assert.Equal(0.1, slider.SmallChange);
            Assert.True(slider.Focus());
            int commits = 0;
            slider.ValueCommitted += (_, _) => commits++;
            var expected = snap ? 0.375 : 0.35;
            window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
            Assert.Equal(deferred ? 0.25 : expected, slider.Value, 10);
            if (deferred) Assert.Equal(expected, slider.PreviewValue, 10);
            window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
            Assert.Equal(expected, slider.Value, 10);
            Assert.Equal(deferred ? 1 : 0, commits);
        });

    [Theory]
    [InlineData(true, 1.0, 0.0)]
    [InlineData(true, 0.125, 0.375)]
    [InlineData(false, 1.0, 0.42)]
    public void ManagedSnapHonorsExplicitPolicy(bool snap, double frequency, double expected) =>
        Assert.Equal(expected, IndustrialSliderCommandModel.Snap(0.42, 0, 1, snap, frequency, null), 10);

    [Fact]
    public void HostValueAndExplicitCommitAreNotQuantizedBySnap()
    {
        var slider = new IndustrialSlider
        {
            Maximum = 1, TickFrequency = 0.125, DeferOperatorCommit = true, Value = 0.42
        };
        Assert.Equal(0.42, slider.Value, 10);
        var events = new List<SliderValueCommittedEventArgs>();
        slider.ValueCommitted += (_, e) => events.Add(e);
        Assert.True(slider.TryCommitOperatorValue(0.61));
        Assert.Equal(0.61, slider.Value, 10);
        Assert.Equal(SliderCommitOrigin.Explicit, Assert.Single(events).Origin);
    }
}
