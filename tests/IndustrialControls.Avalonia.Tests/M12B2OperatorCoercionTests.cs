using Avalonia;
using Avalonia.Data;
using Avalonia.Threading;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12B2OperatorCoercionTests
{
    // Test both CLR setters and the styled-property assignment path used by XAML.
    [Theory]
    [InlineData("Vmn", false)]
    [InlineData("Vnm", false)]
    [InlineData("mVn", false)]
    [InlineData("mnV", false)]
    [InlineData("nVm", false)]
    [InlineData("nmV", false)]
    [InlineData("Vmn", true)]
    [InlineData("Vnm", true)]
    [InlineData("mVn", true)]
    [InlineData("mnV", true)]
    [InlineData("nVm", true)]
    [InlineData("nmV", true)]
    public Task RotaryRangeAndValueOrderIsIndependent(string order, bool styled) =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var knob = new RotaryKnob();
            host.Children.Add(knob);
            foreach (var item in order)
            {
                switch (item)
                {
                    case 'V':
                        if (styled) knob.SetValue(RotaryKnob.ValueProperty, 300.0);
                        else knob.Value = 300;
                        break;
                    case 'm':
                        if (styled) knob.SetValue(RotaryKnob.MinimumProperty, 200.0);
                        else knob.Minimum = 200;
                        break;
                    case 'n':
                        if (styled) knob.SetValue(RotaryKnob.MaximumProperty, 500.0);
                        else knob.Maximum = 500;
                        break;
                }
            }
            Assert.Equal(300.0, knob.Value);
            Assert.Equal(-45.0, knob.IndicatorAngle, 10);
            Assert.Equal("300.0", knob.FormattedValue);
        });

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public Task SelectorOrderIsIndependent(bool positionFirst, bool styled) =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var selector = new SelectorSwitch { PositionLabels = "OFF|LOCAL|AUTO|REMOTE|TEST" };
            host.Children.Add(selector);
            void SetPosition()
            {
                if (styled) selector.SetValue(SelectorSwitch.PositionProperty, 4);
                else selector.Position = 4;
            }
            void SetCount()
            {
                if (styled) selector.SetValue(SelectorSwitch.PositionCountProperty, 5);
                else selector.PositionCount = 5;
            }
            if (positionFirst) { SetPosition(); SetCount(); }
            else { SetCount(); SetPosition(); }
            Assert.Equal(4, selector.Position);
            Assert.Equal("TEST", selector.SelectedLabel);
            Assert.Equal(60.0, selector.HandleAngle, 10);
        });

    [Fact]
    public Task RotaryRestoresHostValueAfterTemporaryConstraints() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var knob = new RotaryKnob { Value = 80 };
            host.Children.Add(knob);
            knob.Maximum = 50;
            Assert.Equal(50.0, knob.Value);
            knob.Maximum = 100;
            Assert.Equal(80.0, knob.Value);
            knob.Minimum = 90;
            Assert.Equal(90.0, knob.Value);
            knob.Minimum = 110;
            Assert.Equal("INVALID SCALE", knob.StatusText);
            Assert.Equal("—", knob.FormattedValue);
            knob.Minimum = 0;
            Assert.Equal(80.0, knob.Value);
            Assert.Equal(81.0, knob.IndicatorAngle, 10);
        });

    [Fact]
    public Task SelectorRestoresHostPositionAndUpdatesAngleWhenCountChanges() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var selector = new SelectorSwitch { PositionCount = 5, Position = 4 };
            host.Children.Add(selector);
            selector.PositionCount = 3;
            Assert.Equal(2, selector.Position);
            Assert.Equal("MANUAL", selector.SelectedLabel);
            selector.PositionCount = 5;
            Assert.Equal(4, selector.Position);
            Assert.Equal("POSITION 5", selector.SelectedLabel);
            selector.Position = 1;
            Assert.Equal(-30.0, selector.HandleAngle, 10);
            selector.PositionCount = 3;
            Assert.Equal(1, selector.Position);
            Assert.Equal(0.0, selector.HandleAngle, 10);
        });

    [Fact]
    public Task RotaryCoercesDefaultWithoutDestroyingIt() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var knob = new RotaryKnob();
            host.Children.Add(knob);
            knob.Minimum = 20;
            Assert.Equal(20.0, knob.Value);
            knob.Minimum = 0;
            Assert.Equal(0.0, knob.Value);
            Assert.Equal(-135.0, knob.IndicatorAngle, 10);
        });

    [Fact]
    public Task RotaryOneWayBindingSurvivesLateRangeAndHostUpdates() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var source = new RotaryKnob { Maximum = 500, Minimum = 200, Value = 300 };
            var target = new RotaryKnob();
            host.Children.Add(target);
            using var binding = target.Bind(RotaryKnob.ValueProperty, source.GetObservable(RotaryKnob.ValueProperty));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(100.0, target.Value);
            target.Minimum = 200;
            target.Maximum = 500;
            Assert.Equal(300.0, target.Value);
            Assert.Equal(300.0, source.Value);
            target.Maximum = 350;
            source.Value = 400;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(350.0, target.Value);
            Assert.Equal(400.0, source.Value);
            target.Maximum = 500;
            Assert.Equal(400.0, target.Value);
        });

    [Fact]
    public Task SelectorOneWayBindingSurvivesLateCountAndHostUpdates() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var source = new SelectorSwitch { PositionCount = 5, Position = 4 };
            var target = new SelectorSwitch();
            host.Children.Add(target);
            using var binding = target.Bind(SelectorSwitch.PositionProperty, source.GetObservable(SelectorSwitch.PositionProperty));
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, target.Position);
            target.PositionCount = 5;
            Assert.Equal(4, target.Position);
            target.PositionCount = 2;
            source.Position = 3;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(1, target.Position);
            Assert.Equal(3, source.Position);
            target.PositionCount = 5;
            Assert.Equal(3, target.Position);
        });

    [Fact]
    public Task RotaryTwoWayBindingRetainsOperatorAndHostUpdates() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var source = new RotaryKnob { Value = 20 };
            var target = new RotaryKnob { SmallChange = 5 };
            host.Children.Add(target);
            using var binding = target.Bind(RotaryKnob.ValueProperty,
                new ReflectionBinding(nameof(RotaryKnob.Value)) { Source = source, Mode = BindingMode.TwoWay });
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(20.0, target.Value);
            Assert.True(target.Increase());
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(25.0, source.Value);
            source.Value = 40;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(40.0, target.Value);
            Assert.Equal("40.0", target.FormattedValue);
        });

    [Fact]
    public Task SelectorTwoWayBindingRetainsOperatorAndHostUpdates() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var source = new SelectorSwitch { Position = 1 };
            var target = new SelectorSwitch();
            host.Children.Add(target);
            using var binding = target.Bind(SelectorSwitch.PositionProperty,
                new ReflectionBinding(nameof(SelectorSwitch.Position)) { Source = source, Mode = BindingMode.TwoWay });
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(1, target.Position);
            Assert.True(target.SelectNext());
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(2, source.Position);
            source.Position = 0;
            Dispatcher.UIThread.RunJobs();
            Assert.Equal(0, target.Position);
            Assert.Equal("OFF", target.SelectedLabel);
        });

    [Fact]
    public Task RotaryOperatorEndStopDoesNotStoreHiddenIncrement() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var knob = new RotaryKnob { Maximum = 50, Value = 50, SmallChange = 2 };
            host.Children.Add(knob);
            Assert.True(knob.Increase());
            Assert.Equal(50.0, knob.Value);
            knob.Maximum = 100;
            Assert.Equal(50.0, knob.Value);
            knob.Value = 90;
            knob.Maximum = 50;
            Assert.True(knob.TrySetValue(80));
            knob.Maximum = 100;
            Assert.Equal(50.0, knob.Value);
        });

    [Fact]
    public Task SelectorOperatorCommitsReachableSlotOnly() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var selector = new SelectorSwitch { PositionCount = 3, Position = 4 };
            host.Children.Add(selector);
            Assert.Equal(2, selector.Position);
            Assert.True(selector.Select(4));
            selector.PositionCount = 5;
            Assert.Equal(2, selector.Position);
            selector.PositionCount = 3;
            Assert.True(selector.SelectNext());
            selector.PositionCount = 5;
            Assert.Equal(2, selector.Position);
        });

    [Fact]
    public Task InterlockRejectsOperatorInputButNotHostUpdates() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var knob = new RotaryKnob { IsInterlocked = true, Value = 80 };
            var selector = new SelectorSwitch { IsInterlocked = true, Position = 4 };
            host.Children.AddRange([knob, selector]);
            Assert.False(knob.Increase());
            Assert.False(selector.SelectPrevious());
            knob.Maximum = 50;
            selector.PositionCount = 5;
            Assert.Equal(50.0, knob.Value);
            Assert.Equal(4, selector.Position);
            knob.Maximum = 100;
            Assert.Equal(80.0, knob.Value);
        });

    [Fact]
    public Task SelectorClrSetterStillAcceptsOutOfDomainIntegers() =>
        OperatorAndLifecycleTests.InWindow((_, host) =>
        {
            var selector = new SelectorSwitch();
            host.Children.Add(selector);
            selector.Position = -5;
            Assert.Equal(0, selector.Position);
            selector.Position = 99;
            Assert.Equal(2, selector.Position);
            selector.PositionCount = 5;
            Assert.Equal(4, selector.Position);
        });
}
