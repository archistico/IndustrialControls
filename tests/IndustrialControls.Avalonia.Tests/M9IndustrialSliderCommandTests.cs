using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9IndustrialSliderCommandTests
{
    [Theory]
    [InlineData(null, null, 0, 100)]
    [InlineData(20d, 80d, 20, 80)]
    [InlineData(-5d, 120d, 0, 100)]
    [InlineData(null, 80d, 0, 80)]
    [InlineData(20d, null, 20, 100)]
    [InlineData(50d, 50d, 50, 50)]
    public void EffectiveLimitsIntersectProcessRange(double? lo, double? hi, double expectedLo, double expectedHi)
    {
        var r = IndustrialSliderCommandModel.GetRange(0, 100, lo, hi);
        Assert.Equal(new SliderOperatorRange(expectedLo, expectedHi), r);
    }

    [Theory]
    [InlineData(80d, 20d)]
    [InlineData(110d, null)]
    [InlineData(null, -5d)]
    [InlineData(double.NaN, 80d)]
    [InlineData(0d, double.PositiveInfinity)]
    public void InvalidOperatorLimitsFailClosed(double? lo, double? hi)
        => Assert.Null(IndustrialSliderCommandModel.GetRange(0, 100, lo, hi));

    [Theory]
    [InlineData(50, 10, 20)]
    [InlineData(50, 90, 80)]
    [InlineData(50, 55, 55)]
    [InlineData(95, 96, 95)]
    [InlineData(95, 94, 80)]
    [InlineData(5, 4, 5)]
    [InlineData(5, 6, 20)]
    [InlineData(95, 10, 20)]
    public void RecoveryMovesTowardsAllowedInterval(double current, double request, double expected)
        => Assert.Equal(expected, IndustrialSliderCommandModel.Constrain(current, request, new(20, 80)));

    [Theory]
    [InlineData(false, false, 25)]
    [InlineData(false, true, 75)]
    [InlineData(true, false, 75)]
    [InlineData(true, true, 25)]
    public void PointerGeometryUsesThumbCenters(bool vertical, bool reversed, double expected)
        => Assert.Equal(expected, IndustrialSliderCommandModel.FromAxis(35, 120, 20, 0, 100, vertical, reversed));

    [Fact]
    public void DegenerateTrackCannotProduceCommand()
        => Assert.Null(IndustrialSliderCommandModel.FromAxis(10, 20, 20, 0, 100, false, false));

    [Theory]
    [InlineData(43, 40)]
    [InlineData(45, 50)]
    [InlineData(97, 100)]
    public void SnapToUniformTicks(double requested, double expected)
        => Assert.Equal(expected, IndustrialSliderCommandModel.Snap(requested, 0, 100, true, 10, null));

    [Fact]
    public void ExplicitTicksMayBeUnsorted()
        => Assert.Equal(60, IndustrialSliderCommandModel.Snap(57, 0, 100, true, 1, new double[] { 90, 10, 60, 25 }));

    [Fact]
    public void SmallKeyboardStepStillReachesNextTick()
    {
        Assert.Equal(60, IndustrialSliderCommandModel.Step(50, 51, 0, 100, true, 10, null));
        Assert.Equal(40, IndustrialSliderCommandModel.Step(50, 49, 0, 100, true, 10, null));
    }

    [Fact]
    public void GestureCommitsExactlyOnce()
    {
        var g = new SliderOperatorGesture(50);
        g.Update(55); g.Update(60); g.Update(65);
        Assert.Equal(50, g.Initial);
        Assert.Equal(65, g.Preview);
        Assert.Equal(65, g.Finish(50, new(20, 80), true));
        Assert.Null(g.Finish(50, new(20, 80), true));
    }

    [Fact]
    public void CancelledGestureCannotCommit()
    {
        var g = new SliderOperatorGesture(50);
        g.Update(70); g.Cancel(); g.Update(80);
        Assert.False(g.Active);
        Assert.Equal(70, g.Preview);
        Assert.Null(g.Finish(50, new(20, 80), true));
    }

    [Theory]
    [InlineData(50, 50, true)]
    [InlineData(51, 70, true)]
    [InlineData(50, 90, true)]
    [InlineData(50, 70, false)]
    public void NoOpSupersededOutsideLimitsOrUnauthorizedCannotCommit(double current, double preview, bool authorized)
    {
        var g = new SliderOperatorGesture(50);
        g.Update(preview);
        Assert.Null(g.Finish(current, new(20, 80), authorized));
    }

    [Fact]
    public void LegacyModeAndApplicationValuesAreUnchanged()
    {
        var s = new IndustrialSlider { Value = 50 };
        Assert.False(s.HasManagedInput);
        Assert.Equal(50, s.PreviewValue);
        s.OperatorMinimum = 20;
        s.OperatorMaximum = 80;
        Assert.True(s.HasManagedInput);
        s.Value = 95;
        Assert.Equal(95, s.Value);
        Assert.Equal(95, s.PreviewValue);
        Assert.Contains("OUTSIDE", s.OperatorStatusText);
        s.OperatorMinimum = null;
        s.OperatorMaximum = null;
        Assert.False(s.HasManagedInput);
        Assert.Equal(string.Empty, s.OperatorStatusText);
    }

    [Fact]
    public void ExplicitOperatorCommitRaisesOnlyForEffectiveAuthorizedChange()
    {
        var s = new IndustrialSlider { Value = 50, OperatorMinimum = 20, OperatorMaximum = 80 };
        var events = new List<SliderValueCommittedEventArgs>();
        s.ValueCommitted += (_, e) => events.Add(e);
        s.Value = 95;
        s.FeedbackValue = 40;
        Assert.Empty(events);
        Assert.False(s.TryCommitOperatorValue(90));
        Assert.True(s.TryCommitOperatorValue(80));
        Assert.False(s.TryCommitOperatorValue(80));
        var ev = Assert.Single(events);
        Assert.Equal(95, ev.PreviousValue);
        Assert.Equal(80, ev.Value);
        Assert.Equal(SliderCommitOrigin.Explicit, ev.Origin);
        Assert.Equal(80, s.PreviewValue);
    }

    [Theory]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, false)]
    public void BlocksNeverPreventHostUpdate(bool interlock, bool readOnly, bool enabled)
    {
        var s = new IndustrialSlider { Value = 50, DeferOperatorCommit = true, IsInterlocked = interlock, IsReadOnly = readOnly, IsEnabled = enabled };
        Assert.False(s.TryCommitOperatorValue(60));
        s.Value = 70;
        Assert.Equal(70, s.Value);
    }

    [Fact]
    public void InvalidLimitsRejectCommandsWithoutChangingHostValue()
    {
        var s = new IndustrialSlider { Value = 50, OperatorMinimum = 80, OperatorMaximum = 20 };
        Assert.Contains("INVALID", s.OperatorStatusText);
        Assert.False(s.TryCommitOperatorValue(60));
        Assert.Equal(50, s.Value);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void NonFiniteOperatorRequestRejected(double invalid)
    {
        var s = new IndustrialSlider { Value = 50, DeferOperatorCommit = true };
        Assert.False(s.TryCommitOperatorValue(invalid));
        Assert.Equal(50, s.Value);
    }

    [Fact]
    public void DeferIsOptInWithoutLimits()
    {
        var s = new IndustrialSlider { DeferOperatorCommit = true };
        Assert.True(s.HasManagedInput);
        Assert.False(s.IsOperatorGestureActive);
        s.CancelOperatorGesture();
        Assert.False(s.IsOperatorGestureActive);
        s.DeferOperatorCommit = false;
        Assert.False(s.HasManagedInput);
    }

    [Fact]
    public void ManagedAutomationUsesOperatorGateAndCommitOrigin()
    {
        var s = new IndustrialSlider { Value = 50, OperatorMinimum = 20, OperatorMaximum = 80 };
        var provider = Assert.IsAssignableFrom<IRangeValueProvider>(
            ControlAutomationPeer.CreatePeerForElement(s));
        var events = new List<SliderValueCommittedEventArgs>();
        s.ValueCommitted += (_, e) => events.Add(e);
        provider.SetValue(60);
        Assert.Equal(60, s.Value);
        Assert.Equal(SliderCommitOrigin.Automation, Assert.Single(events).Origin);
        Assert.Throws<ArgumentOutOfRangeException>(() => provider.SetValue(95));
        s.IsInterlocked = true;
        Assert.True(provider.IsReadOnly);
        Assert.Throws<InvalidOperationException>(() => provider.SetValue(70));
        Assert.Equal(60, s.Value);
        Assert.Single(events);
    }

    [Fact]
    public void LegacyAutomationDoesNotEmitManagedCommit()
    {
        var s = new IndustrialSlider { Value = 50 };
        var provider = Assert.IsAssignableFrom<IRangeValueProvider>(
            ControlAutomationPeer.CreatePeerForElement(s));
        var events = 0;
        s.ValueCommitted += (_, _) => events++;
        provider.SetValue(60);
        Assert.Equal(60, s.Value);
        Assert.Equal(0, events);
    }
}
