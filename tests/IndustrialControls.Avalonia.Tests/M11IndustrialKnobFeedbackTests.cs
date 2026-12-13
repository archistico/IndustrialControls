using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M11IndustrialKnobFeedbackTests
{
    private static IndustrialKnob Enabled() => new() { Value = 50, IsCommandEnabled = true, RequireSet = true };

    [Theory]
    [InlineData(12, 88, 25, 75)]
    [InlineData(25, 25, 25, 25)]
    [InlineData(0, 100, 0, 100)]
    public void DiscreteOperatorRangeUsesOriginalDetents(double lo, double hi, double expectedLo, double expectedHi)
    {
        var range = new KnobScale(0, 100, 5).OperatorRange(lo, hi);
        Assert.Equal((expectedLo, expectedHi), range!.Value);
    }

    [Theory]
    [InlineData(10, 20)]
    [InlineData(80, 10)]
    [InlineData(-1, 100)]
    [InlineData(0, 101)]
    [InlineData(double.NaN, 100)]
    [InlineData(0, double.PositiveInfinity)]
    public void InvalidOrEmptyDiscreteRangeBlocksCommands(double lo, double hi)
    {
        var knob = Enabled();
        knob.DetentCount = 5;
        knob.OperatorMinimum = lo;
        knob.OperatorMaximum = hi;
        Assert.Contains("INVALID OPERATOR LIMITS", knob.OperatorStatusText);
        Assert.False(knob.TryRequestValue(75));
        Assert.Equal(50, knob.Value);
        Assert.Equal(.5, knob.Presentation.Fraction);
    }

    [Fact]
    public void LimitsDoNotAlterAcquisitionAndRejectExactOutsideRequest()
    {
        var knob = Enabled();
        knob.Value = 95;
        knob.OperatorMinimum = 10;
        knob.OperatorMaximum = 90;
        Assert.Equal(.95, knob.Presentation.Fraction);
        Assert.Equal("95.0", knob.DisplayNumber);
        Assert.False(knob.TryRequestValue(91));
        Assert.True(knob.TryRequestValue(90));
        Assert.True(knob.CanConfirm);
        Assert.Equal(95, knob.Value);
    }

    [Theory]
    [InlineData(SignalQuality.Good, true, "58.4", "")]
    [InlineData(SignalQuality.Uncertain, true, "58.4", "")]
    [InlineData(SignalQuality.Bad, false, "", "BAD DATA")]
    [InlineData(SignalQuality.Unavailable, false, "", "NO DATA")]
    public void FeedbackQualityDoesNotChangeSetpoint(SignalQuality quality, bool hasAngle, string number, string diagnostic)
    {
        var knob = Enabled();
        knob.ShowFeedback = true;
        knob.FeedbackValue = 58.4;
        knob.FeedbackQuality = quality;
        Assert.Equal(hasAngle, knob.FeedbackPresentation!.Angle.HasValue);
        Assert.Equal(number, knob.FeedbackNumber);
        Assert.Equal(diagnostic, knob.FeedbackDiagnostic);
        Assert.Equal(50, knob.Value);
        Assert.True(knob.TryRequestValue(60)); // PV quality is diagnostic, not authorization.
    }

    [Theory]
    [InlineData(SignalQuality.Uncertain)]
    [InlineData(SignalQuality.Bad)]
    [InlineData(SignalQuality.Unavailable)]
    public void SetpointQualityLossClearsPreview(SignalQuality quality)
    {
        var knob = Enabled();
        Assert.True(knob.TryRequestValue(75));
        knob.ValueQuality = quality;
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.TryConfirm());
        Assert.False(knob.TryRequestValue(75));
        Assert.Equal(50, knob.Value);
        Assert.Equal(quality == SignalQuality.Uncertain, knob.Presentation.Angle.HasValue);
    }

    [Fact]
    public void FeedbackUpdatesKeepStagedCandidateAndScaleIdentity()
    {
        var knob = Enabled();
        knob.ShowFeedback = true;
        Assert.Equal("NO DATA", knob.FeedbackDiagnostic);
        Assert.True(knob.TryRequestValue(75));
        var frame = knob.Presentation;
        knob.FeedbackValue = 105;
        Assert.Null(knob.FeedbackPresentation!.Angle);
        Assert.Equal("105.0", knob.FeedbackNumber);
        knob.FeedbackValue = 0;
        Assert.Equal(0, knob.FeedbackPresentation!.Fraction);
        Assert.Equal("0.0", knob.FeedbackNumber);
        Assert.Same(frame, knob.Presentation);
        Assert.Same(frame.Scale, knob.FeedbackPresentation!.Scale);
        Assert.Equal(75, knob.PreviewValue);
        Assert.True(knob.CanConfirm);
        knob.ShowFeedback = false;
        Assert.Null(knob.FeedbackPresentation);
        Assert.Equal(75, knob.PreviewValue);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void InterlockAndLimitChangeCancelAndRequireFreshEdit(bool interlock)
    {
        var knob = Enabled();
        Assert.True(knob.TryRequestValue(75));
        if (interlock) knob.IsInterlocked = true;
        else knob.OperatorMaximum = 90;
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.TryConfirm());
        knob.IsInterlocked = false;
        Assert.False(knob.TryConfirm());
        Assert.True(knob.TryRequestValue(75));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RevocationDuringPreviewClearPreventsEmission(bool interlock)
    {
        var knob = Enabled();
        int requests = 0;
        knob.ValueRequested += (_, _) => requests++;
        Assert.True(knob.TryRequestValue(75));
        knob.PropertyChanged += (_, e) =>
        {
            if (e.Property != IndustrialKnob.PreviewValueProperty || knob.PreviewValue.HasValue) return;
            if (interlock) knob.IsInterlocked = true;
            else knob.OperatorMaximum = 60;
        };
        Assert.False(knob.TryConfirm());
        Assert.Equal(0, requests);
    }

    [Fact]
    public Task EndUsesLastAllowedDetentAndInterlockBlocksKeyboard() => InWindow((window, host) =>
    {
        window.Width = 500; window.Height = 800;
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = Enabled();
        knob.DetentCount = 5;
        knob.OperatorMinimum = 12;
        knob.OperatorMaximum = 88;
        host.Children.Add(knob);
        window.UpdateLayout();
        Assert.True(knob.Focus());
        window.KeyPressQwerty(PhysicalKey.End, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.End, RawInputModifiers.None);
        Assert.Equal(75, knob.PreviewValue);
        knob.IsInterlocked = true;
        Assert.Null(knob.PreviewValue);
        Assert.False(knob.TryConfirm());
    });

    [Fact]
    public Task SeparatePvReadoutAndMarkerFollowHost() => InWindow((window, host) =>
    {
        window.Width = 500; window.Height = 850;
        window.Styles.Add(new IndustrialControlsTheme());
        var knob = Enabled();
        knob.Width = 300;
        host.Children.Add(knob);
        window.UpdateLayout();
        var dial = Assert.Single(knob.GetVisualDescendants().OfType<IndustrialKnobDial>());
        var sp = Assert.Single(knob.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_Readout");
        var pv = Assert.Single(knob.GetVisualDescendants().OfType<Border>(), b => b.Name == "PART_FeedbackReadout");
        Assert.Null(dial.FeedbackPresentation);
        knob.ShowFeedback = true;
        knob.FeedbackValue = 40;
        window.UpdateLayout();
        Assert.Same(knob.FeedbackPresentation, dial.FeedbackPresentation);
        Assert.Equal(.4, dial.FeedbackPresentation!.Fraction);
        var spOrigin = sp.TranslatePoint(new Point(), knob)!.Value;
        var pvOrigin = pv.TranslatePoint(new Point(), knob)!.Value;
        Assert.True(pvOrigin.Y > spOrigin.Y + sp.Bounds.Height);
        Assert.Equal(spOrigin.X, pvOrigin.X, 1);
        Assert.True(sp.Bounds.Y - dial.Bounds.Bottom >= 19.9);
        knob.ShowFeedback = false;
        window.UpdateLayout();
        Assert.Null(dial.FeedbackPresentation);
        Assert.False(pv.GetVisualParent()!.IsVisible);
    });
}
