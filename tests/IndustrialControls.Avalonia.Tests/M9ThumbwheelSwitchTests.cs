using Avalonia.Automation;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M9ThumbwheelSwitchTests
{
    [Theory]
    [InlineData(1, 0, true)]
    [InlineData(9, 8, true)]
    [InlineData(0, 0, false)]
    [InlineData(10, 0, false)]
    [InlineData(2, 2, false)]
    [InlineData(2, -1, false)]
    public void DomainConfiguration(int digits, int places, bool valid) =>
        Assert.Equal(valid, ThumbwheelDomain.TryCreate(digits, places, false, null, null, out _));

    [Theory]
    [InlineData(0, "000.0")]
    [InlineData(1250, "125.0")]
    [InlineData(9999, "999.9")]
    public void ExactFormat(int units, string text)
    {
        Assert.True(ThumbwheelDomain.TryCreate(4, 1, false, null, null, out var domain));
        Assert.Equal(text, domain.Format(units));
        Assert.True(domain.TryEncode(domain.Decode(units), out var encoded));
        Assert.Equal((long)units, encoded);
    }

    [Fact]
    public void DomainRejectsOverflowAndExcessPrecision()
    {
        Assert.True(ThumbwheelDomain.TryCreate(9, 8, true, null, null, out var domain));
        Assert.True(domain.TryEncode(-9.99999999m, out var units));
        Assert.Equal(-999999999L, units);
        Assert.False(domain.TryEncode(decimal.MaxValue, out _));
        Assert.False(domain.TryEncode(decimal.MinValue, out _));
        Assert.False(domain.TryEncode(0.000000001m, out _));
        Assert.False(domain.TryEncode(10m, out _));
    }

    [Fact]
    public void LimitsIntersectExactLattice()
    {
        Assert.True(ThumbwheelDomain.TryCreate(3, 1, true, -1.25m, 1.25m, out var domain));
        Assert.Equal(-12L, domain.MinimumUnits);
        Assert.Equal(12L, domain.MaximumUnits);
        Assert.False(ThumbwheelDomain.TryCreate(3, 1, false, 1.01m, 1.09m, out _));
        Assert.False(ThumbwheelDomain.TryCreate(3, 1, false, 100m, null, out _));
        Assert.False(ThumbwheelDomain.TryCreate(3, 1, false, null, -1m, out _));
        Assert.False(ThumbwheelDomain.TryCreate(3, 1, true, 2m, 1m, out _));
        Assert.True(ThumbwheelDomain.TryCreate(3, 1, true, decimal.MinValue, decimal.MaxValue, out _));
    }

    [Theory]
    [InlineData(1250, 0, 1, 2250)]
    [InlineData(1250, 1, -1, 1150)]
    [InlineData(1250, 2, 1, 1260)]
    [InlineData(1250, 3, 1, 1251)]
    [InlineData(-1250, 3, 1, -1251)]
    public void OnlySelectedMagnitudeDigitMoves(int units, int index, int direction, int expected)
    {
        Assert.True(ThumbwheelDomain.TryCreate(4, 1, true, null, null, out var domain));
        Assert.True(domain.TryStepDigit(units, index, direction, out var next));
        Assert.Equal((long)expected, next);
    }

    [Theory]
    [InlineData(1299, 3, 1)]
    [InlineData(1200, 3, -1)]
    [InlineData(1200, -1, 1)]
    [InlineData(1200, 4, 1)]
    [InlineData(1200, 3, 2)]
    public void NoWrapCarryOrInvalidDirection(int units, int index, int direction)
    {
        Assert.True(ThumbwheelDomain.TryCreate(4, 1, true, null, null, out var domain));
        Assert.False(domain.TryStepDigit(units, index, direction, out var next));
        Assert.Equal((long)units, next);
    }

    [Fact]
    public void ExplicitModeOnlyCommitsOnce()
    {
        var control = new ThumbwheelSwitch { Value = 125.0m };
        var events = new List<ThumbwheelValueCommittedEventArgs>();
        control.ValueCommitted += (_, e) => events.Add(e);
        Assert.True(control.TryStepDigit(2, 1));
        Assert.True(control.TryStepDigit(3, 1));
        Assert.Equal(125.0m, control.Value);
        Assert.Equal(126.1m, control.PendingValue);
        Assert.Equal("125.0", control.CommittedText);
        Assert.True(control.IsDirty);
        Assert.Empty(events);
        Assert.True(control.TryCommit());
        Assert.Equal(126.1m, control.Value);
        Assert.Equal("126.1", control.CommittedText);
        Assert.False(control.IsDirty);
        Assert.False(control.TryCommit());
        var e = Assert.Single(events);
        Assert.Equal(125.0m, e.Previous);
        Assert.Equal(126.1m, e.Value);
    }

    [Fact]
    public void IntermediateOutsideLimitsCannotCommitButCanRecover()
    {
        var control = new ThumbwheelSwitch { Value = 125m, Maximum = 150m };
        Assert.True(control.TrySetDigit(1, 8));
        Assert.Equal(185m, control.PendingValue);
        Assert.False(control.CanCommit);
        Assert.False(control.TryCommit());
        Assert.True(control.TrySetDigit(1, 4));
        Assert.True(control.TryCommit());
        Assert.Equal(145m, control.Value);
    }

    [Fact]
    public void ImmediateModeRejectsOutsideLimitsWithoutMutation()
    {
        var control = new ThumbwheelSwitch { Value = 125m, Maximum = 150m, CommitMode = ThumbwheelCommitMode.Immediate };
        var events = 0;
        control.ValueCommitted += (_, _) => events++;
        Assert.False(control.TrySetDigit(1, 8));
        Assert.Equal(125m, control.PendingValue);
        Assert.True(control.TryStepDigit(3, 1));
        Assert.Equal(125.1m, control.Value);
        Assert.Equal(1, events);
        Assert.False(control.IsDirty);
        Assert.False(control.TryCommit());
    }

    [Fact]
    public void CancelAndExternalUpdateNeverCommit()
    {
        var control = new ThumbwheelSwitch { Value = 125m };
        var events = 0;
        control.ValueCommitted += (_, _) => events++;
        Assert.True(control.TryStepDigit(3, 1));
        Assert.True(control.CancelEdit());
        Assert.False(control.CancelEdit());
        Assert.Equal(125m, control.PendingValue);
        Assert.True(control.TryStepDigit(3, 1));
        control.Value = 100m;
        Assert.Equal(100m, control.PendingValue);
        Assert.False(control.IsDirty);
        Assert.False(control.TryCommit());
        Assert.Equal(0, events);
    }

    [Theory]
    [InlineData(false, false, false, true)]
    [InlineData(true, false, false, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(true, true, true, false)]
    public void AllOperatorPathsRespectGate(bool disabled, bool readOnly, bool interlocked, bool allowed)
    {
        var control = new ThumbwheelSwitch { Value = 12.5m, AllowNegative = true, IsEnabled = !disabled,
            IsReadOnly = readOnly, IsInterlocked = interlocked };
        Assert.Equal(allowed, control.CanEdit);
        Assert.Equal(allowed, control.TrySelectDigit(2));
        Assert.Equal(allowed, control.TryStepDigit(3, 1));
        Assert.Equal(allowed, control.TrySetDigit(0, 2));
        Assert.Equal(allowed, control.TryToggleSign());
        Assert.Equal(allowed, control.TryCommit());
    }

    [Fact]
    public void LockCancelsPendingEditAndUnlockDoesNotRestoreIt()
    {
        var control = new ThumbwheelSwitch { Value = 12.5m };
        Assert.True(control.TryStepDigit(3, 1));
        control.IsInterlocked = true;
        Assert.False(control.IsDirty);
        Assert.Equal(12.5m, control.PendingValue);
        control.IsInterlocked = false;
        Assert.False(control.TryCommit());
    }

    [Fact]
    public void InvalidRepresentationIsNotSilentlyRoundedOrClamped()
    {
        var control = new ThumbwheelSwitch { Value = 123.45m };
        Assert.False(control.CanEdit);
        Assert.Equal("--", control.DisplayText);
        Assert.Equal(123.45m, control.Value);
        Assert.Equal("123.45", control.CommittedText);
        control.DecimalPlaces = 2;
        Assert.False(control.CanEdit);
        control.Digits = 5;
        Assert.True(control.CanEdit);
        Assert.Equal("123.45", control.DisplayText);
    }

    [Fact]
    public void ConfigChangeResetsPendingAndSelection()
    {
        var control = new ThumbwheelSwitch { Value = 12.5m };
        Assert.True(control.TryStepDigit(3, 1));
        control.Digits = 3;
        Assert.False(control.IsDirty);
        Assert.Equal(2, control.SelectedDigit);
        Assert.Equal("12.5", control.DisplayText);
    }

    [Fact]
    public void NegativeSignIsSeparateAndNoNegativeZero()
    {
        var control = new ThumbwheelSwitch { AllowNegative = true, Value = 0.1m };
        Assert.True(control.TryToggleSign());
        Assert.Equal(-0.1m, control.PendingValue);
        Assert.True(control.TrySetDigit(3, 0));
        Assert.Equal(0m, control.PendingValue);
        Assert.Equal("+000.0", control.DisplayText);
        Assert.False(control.TryToggleSign());
    }

    [Fact]
    public void RepeatedDecimalStepsAreExact()
    {
        var control = new ThumbwheelSwitch { CommitMode = ThumbwheelCommitMode.Immediate };
        for (var i = 0; i < 100; i++)
        {
            for (var j = 0; j < 9; j++) Assert.True(control.TryStepDigit(3, 1));
            for (var j = 0; j < 9; j++) Assert.True(control.TryStepDigit(3, -1));
        }
        Assert.Equal(0m, control.Value);
    }

    [Fact]
    public void AccessibleMetadataIncludesPendingAndTitle()
    {
        var control = new ThumbwheelSwitch { Title = "Calibration", Value = 12.5m, Unit = "V" };
        Assert.True(control.TryStepDigit(3, 1));
        Assert.True(control.Focusable);
        Assert.Equal("Calibration", AutomationProperties.GetName(control));
        Assert.Contains("PENDING", AutomationProperties.GetHelpText(control) ?? "");
    }
    [Fact]
    public void ProgrammaticValueWhileLockedIsStillShown()
    {
        var control = new ThumbwheelSwitch { IsInterlocked = true };
        var events = 0;
        control.ValueCommitted += (_, _) => events++;
        control.Value = 42.5m;
        Assert.Equal("042.5", control.DisplayText);
        Assert.Equal(42.5m, control.PendingValue);
        Assert.False(control.CanEdit);
        Assert.Equal(0, events);
    }

    [Fact]
    public void ExternalOutOfRangeValueRetainedUntilValidExplicitCommit()
    {
        var control = new ThumbwheelSwitch { Digits = 3, DecimalPlaces = 0, Value = 999m, Maximum = 250m };
        Assert.True(control.CanEdit);
        Assert.Equal("OUTSIDE OPERATOR LIMITS", control.StatusText);
        Assert.True(control.TrySetDigit(0, 2));
        Assert.False(control.TryCommit());
        Assert.True(control.TrySetDigit(1, 4));
        Assert.True(control.TryCommit());
        Assert.Equal(249m, control.Value);
    }

    [Fact]
    public void InvalidConfigurationIsExplicitAndCanBeRepaired()
    {
        var control = new ThumbwheelSwitch { Digits = 1, DecimalPlaces = 1 };
        Assert.False(control.CanEdit);
        Assert.Equal("INVALID CONFIGURATION", control.StatusText);
        control.DecimalPlaces = 0;
        Assert.True(control.CanEdit);
        Assert.Equal("0", control.DisplayText);
    }

    [Fact]
    public void SameDigitAndReturningToOriginalDoNotCommit()
    {
        var control = new ThumbwheelSwitch { Value = 12.5m };
        var events = 0;
        control.ValueCommitted += (_, _) => events++;
        Assert.False(control.TrySetDigit(3, 5));
        Assert.True(control.TryStepDigit(3, 1));
        Assert.True(control.TryStepDigit(3, -1));
        Assert.False(control.IsDirty);
        Assert.False(control.TryCommit());
        Assert.Equal(0, events);
    }
}
