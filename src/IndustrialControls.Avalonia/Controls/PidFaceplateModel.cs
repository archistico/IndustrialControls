namespace IndustrialControls.Avalonia.Controls;

/// <summary>Actual controller mode, supplied by the host. Unknown is represented by absent feedback.</summary>
public enum PidOperatingMode { Manual, Automatic, Cascade }

/// <summary>Destination modes explicitly authorized by the host; not controller feedback.</summary>
[Flags]
public enum PidAllowedModes { None = 0, Manual = 1, Automatic = 2, Cascade = 4, All = Manual | Automatic | Cascade }

/// <summary>Informational control location. It does not imply operator authorization.</summary>
public enum PidControlLocation { Unknown, Local, Remote }

/// <summary>A raw observation. Zero, absence and invalid quality are distinct.</summary>
public readonly record struct PidReading(double? Value, SignalQuality Quality = SignalQuality.Good);

/// <summary>Mode feedback is independent of PV, SP and OUT quality.</summary>
public readonly record struct PidModeReading(PidOperatingMode? Mode, SignalQuality Quality = SignalQuality.Good)
{
    public PidOperatingMode? EffectiveMode => Quality == SignalQuality.Good && Mode is { } mode && Enum.IsDefined(mode)
        ? mode : null;
}

/// <summary>Closed range in engineering units. A display scale additionally needs a positive finite span.</summary>
public readonly record struct PidRange(double Minimum, double Maximum)
{
    public bool IsOrdered => double.IsFinite(Minimum) && double.IsFinite(Maximum) && Minimum <= Maximum &&
        double.IsFinite(Maximum - Minimum);
    public bool IsScale => IsOrdered && Maximum > Minimum;
    public bool Contains(double value) => IsOrdered && double.IsFinite(value) && value >= Minimum && value <= Maximum;
}

/// <summary>Display scales and optional narrower operator ranges. Null operator range means the full display scale.</summary>
public sealed record PidFaceplateConfiguration(PidRange ProcessScale, PidRange OutputScale,
    string ProcessUnit = "", string OutputUnit = "%", PidRange? SetpointLimits = null, PidRange? OutputLimits = null)
{
    public static PidFaceplateConfiguration Default { get; } = new(new(0, 100), new(0, 100));
}

/// <summary>Host authorization for each request family. Default denies every request.</summary>
public readonly record struct PidOperatorAccess(bool AllowSetpoint = false, bool AllowOutput = false,
    PidAllowedModes AllowedModes = PidAllowedModes.None);

/// <summary>Immutable host snapshot. No field is calculated by a PID algorithm or written by the model.</summary>
public sealed record PidSnapshot(PidReading ProcessValue, PidReading Setpoint, PidReading Output,
    PidModeReading Mode, PidOperatorAccess Access = default, PidControlLocation Location = PidControlLocation.Unknown)
{
    public static PidSnapshot Empty { get; } = new(new(null, SignalQuality.Unavailable),
        new(null, SignalQuality.Unavailable), new(null, SignalQuality.Unavailable), new(null, SignalQuality.Unavailable));
}

/// <summary>Value presentation status. Raw quality remains independently available.</summary>
public enum PidReadingState { Unavailable, Valid, Uncertain, InvalidQuality, NonFinite, InvalidScale, OutsideScale }

/// <summary>Candidate assessment only; Allowed does not mean that a request was sent or accepted by the host.</summary>
public enum PidRequestStatus { Unauthorized, Allowed, UnknownMode, WrongMode, InvalidConfiguration,
    InvalidFeedback, InvalidTarget, OutsideLimits, NoChange }

/// <summary>Projection retains the raw reading, plus usable display value and normalized marker if representable.</summary>
public readonly record struct PidReadingView(PidReading Reading, PidReadingState State, double? DisplayValue, double? Fraction);

/// <summary>Pure PID faceplate presentation and request assessment. Does not dispatch requests or mutate feedback.</summary>
public static class PidFaceplateModel
{
    public static PidReadingView Read(PidReading reading, PidRange scale)
    {
        if (reading.Quality == SignalQuality.Unavailable || reading.Value is null)
            return new(reading, PidReadingState.Unavailable, null, null);
        if (reading.Quality is not (SignalQuality.Good or SignalQuality.Uncertain))
            return new(reading, PidReadingState.InvalidQuality, null, null);
        var value = reading.Value.Value;
        if (!double.IsFinite(value)) return new(reading, PidReadingState.NonFinite, null, null);
        if (!scale.IsScale) return new(reading, PidReadingState.InvalidScale, value, null);
        if (!scale.Contains(value)) return new(reading, PidReadingState.OutsideScale, value, null);
        return new(reading, reading.Quality == SignalQuality.Good ? PidReadingState.Valid : PidReadingState.Uncertain,
            value, Math.Clamp((value - scale.Minimum) / (scale.Maximum - scale.Minimum), 0, 1));
    }

    /// <summary>Closed intersection of display scale and optional operator range. Invalid or disjoint ranges fail closed.</summary>
    public static PidRange? GetOperatorRange(PidRange scale, PidRange? limits)
    {
        if (!scale.IsScale) return null;
        if (limits is not { } range) return scale;
        if (!range.IsOrdered) return null;
        var lower = Math.Max(scale.Minimum, range.Minimum);
        var upper = Math.Min(scale.Maximum, range.Maximum);
        return lower <= upper ? new PidRange(lower, upper) : null;
    }

    /// <summary>Local SP edits are allowed only in confirmed Automatic mode.</summary>
    public static PidRequestStatus AssessSetpoint(PidSnapshot snapshot, PidFaceplateConfiguration configuration, double target)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(configuration);
        return AssessNumeric(snapshot.Mode, PidOperatingMode.Automatic, snapshot.Access.AllowSetpoint,
            snapshot.Setpoint, configuration.ProcessScale, configuration.SetpointLimits, target);
    }

    /// <summary>Local OUT edits are allowed only in confirmed Manual mode.</summary>
    public static PidRequestStatus AssessOutput(PidSnapshot snapshot, PidFaceplateConfiguration configuration, double target)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(configuration);
        return AssessNumeric(snapshot.Mode, PidOperatingMode.Manual, snapshot.Access.AllowOutput,
            snapshot.Output, configuration.OutputScale, configuration.OutputLimits, target);
    }

    /// <summary>Only explicitly allowed destination modes may be requested; feedback remains unchanged.</summary>
    public static PidRequestStatus AssessMode(PidSnapshot snapshot, PidOperatingMode target)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var flag = target switch
        {
            PidOperatingMode.Manual => PidAllowedModes.Manual,
            PidOperatingMode.Automatic => PidAllowedModes.Automatic,
            PidOperatingMode.Cascade => PidAllowedModes.Cascade,
            _ => PidAllowedModes.None
        };
        if (flag == PidAllowedModes.None) return PidRequestStatus.InvalidTarget;
        var allowed = snapshot.Access.AllowedModes;
        if ((allowed & ~PidAllowedModes.All) != PidAllowedModes.None || (allowed & flag) == PidAllowedModes.None)
            return PidRequestStatus.Unauthorized;
        if (snapshot.Mode.EffectiveMode is not { } mode) return PidRequestStatus.UnknownMode;
        return mode == target ? PidRequestStatus.NoChange : PidRequestStatus.Allowed;
    }

    private static PidRequestStatus AssessNumeric(PidModeReading mode, PidOperatingMode requiredMode, bool authorized,
        PidReading feedback, PidRange scale, PidRange? limits, double target)
    {
        if (!authorized) return PidRequestStatus.Unauthorized;
        if (mode.EffectiveMode is not { } actual) return PidRequestStatus.UnknownMode;
        if (actual != requiredMode) return PidRequestStatus.WrongMode;
        if (GetOperatorRange(scale, limits) is not { } range) return PidRequestStatus.InvalidConfiguration;
        if (feedback.Quality != SignalQuality.Good || feedback.Value is not { } current || !double.IsFinite(current))
            return PidRequestStatus.InvalidFeedback;
        if (!double.IsFinite(target)) return PidRequestStatus.InvalidTarget;
        if (!range.Contains(target)) return PidRequestStatus.OutsideLimits;
        return current == target ? PidRequestStatus.NoChange : PidRequestStatus.Allowed;
    }
}
