using System.Globalization;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Mechanical illustration selected by the host; independent of operating state.</summary>
public enum EquipmentKind { Motor, Pump, Fan }
/// <summary>Explicit host observation; not an internal state machine.</summary>
public enum EquipmentState { Unknown, Stopped, Starting, Running, Stopping, Fault }
internal enum EquipmentPilot { Neutral, Amber, Green, Red }
internal enum EquipmentMarker { None, Slash, Cross }
internal enum EquipmentSpeedStatus { Good, Uncertain, Bad, Unavailable, Overflow }

/// <summary>Atomic, immutable host observations. No inferred transitions or commands.</summary>
public sealed class EquipmentSnapshot
{
    /// <summary>Unknown equipment state and missing speed, both unavailable.</summary>
    public static EquipmentSnapshot Default { get; } = new(
        EquipmentState.Unknown, SignalQuality.Unavailable, null, SignalQuality.Unavailable);

    /// <summary>Creates an atomic observation; rejects undefined states and negative or nonfinite speed.</summary>
    public EquipmentSnapshot(EquipmentState state, SignalQuality stateQuality, double? speedRpm, SignalQuality speedQuality)
    {
        if (!Enum.IsDefined(state)) throw new ArgumentOutOfRangeException(nameof(state));
        if (speedRpm is double rpm && (!double.IsFinite(rpm) || rpm < 0))
            throw new ArgumentOutOfRangeException(nameof(speedRpm));
        State = state;
        StateQuality = stateQuality;
        SpeedRpm = speedRpm;
        SpeedQuality = speedQuality;
    }

    /// <summary>Raw host-observed state.</summary>
    public EquipmentState State { get; }
    /// <summary>Raw state quality, including unrecognized host values.</summary>
    public SignalQuality StateQuality { get; }
    /// <summary>Raw nonnegative speed in rpm; null denotes missing data.</summary>
    public double? SpeedRpm { get; }
    /// <summary>Raw speed quality, independent of state quality.</summary>
    public SignalQuality SpeedQuality { get; }

    internal static EquipmentKind ValidateKind(EquipmentKind kind) => Enum.IsDefined(kind)
        ? kind : throw new ArgumentOutOfRangeException(nameof(kind));

    internal SignalQuality EffectiveStateQuality => NormalizeQuality(StateQuality);
    internal EquipmentPilot Pilot => EffectiveStateQuality != SignalQuality.Good ? EquipmentPilot.Neutral : State switch
    {
        EquipmentState.Starting or EquipmentState.Stopping => EquipmentPilot.Amber,
        EquipmentState.Running => EquipmentPilot.Green,
        EquipmentState.Fault => EquipmentPilot.Red,
        _ => EquipmentPilot.Neutral
    };
    internal EquipmentMarker Marker => EffectiveStateQuality switch
    {
        SignalQuality.Bad => EquipmentMarker.Cross,
        SignalQuality.Good => State switch
        {
            EquipmentState.Fault => EquipmentMarker.Cross,
            EquipmentState.Unknown => EquipmentMarker.Slash,
            _ => EquipmentMarker.None
        },
        _ => EquipmentMarker.Slash
    };

    // Missing data takes precedence; a non-Good value is retained but never displayed as valid.
    internal EquipmentSpeedStatus SpeedStatus => SpeedRpm is not double rpm ? EquipmentSpeedStatus.Unavailable :
        NormalizeQuality(SpeedQuality) switch
        {
            SignalQuality.Good => Math.Round(rpm, MidpointRounding.AwayFromZero) > 99999
                ? EquipmentSpeedStatus.Overflow : EquipmentSpeedStatus.Good,
            SignalQuality.Uncertain => EquipmentSpeedStatus.Uncertain,
            SignalQuality.Bad => EquipmentSpeedStatus.Bad,
            _ => EquipmentSpeedStatus.Unavailable
        };

    // Cast only after the finite/nonnegative and five-digit bounds have been established.
    internal int? DisplaySpeed => SpeedStatus == EquipmentSpeedStatus.Good
        ? (int)Math.Round(SpeedRpm!.Value, MidpointRounding.AwayFromZero) : null;
    internal string SpeedText => DisplaySpeed?.ToString(CultureInfo.InvariantCulture) ?? "-----";
    internal string StateText => ReadoutStrings.EquipmentState(State);
    internal string StateQualityText => ReadoutStrings.Quality(EffectiveStateQuality);
    internal string SpeedQualityText => SpeedStatus switch
    {
        EquipmentSpeedStatus.Good => ReadoutStrings.Quality(SignalQuality.Good),
        EquipmentSpeedStatus.Uncertain => ReadoutStrings.Quality(SignalQuality.Uncertain),
        EquipmentSpeedStatus.Bad => ReadoutStrings.Quality(SignalQuality.Bad),
        EquipmentSpeedStatus.Overflow => ReadoutStrings.EquipmentOverflow(),
        _ => ReadoutStrings.Quality(SignalQuality.Unavailable)
    };

    /// <summary>State and speed with effective and raw qualities, including missing data and overflow.</summary>
    public string StatusSummary => $"STATE: {StateText}; STATE QUALITY: {StateQualityText} (raw: {RawQuality(StateQuality)}); " +
        $"SPEED: {SpeedDescription()}; SPEED QUALITY: {SpeedQualityText} (raw: {RawQuality(SpeedQuality)})";

    private string SpeedDescription() => SpeedStatus switch
    {
        EquipmentSpeedStatus.Good => $"{SpeedText} rpm",
        EquipmentSpeedStatus.Overflow => $"{SpeedQualityText} ({SpeedRpm!.Value.ToString("R", CultureInfo.InvariantCulture)} rpm)",
        _ when SpeedRpm is null => ReadoutStrings.Quality(SignalQuality.Unavailable),
        _ => SpeedQualityText
    };

    private static SignalQuality NormalizeQuality(SignalQuality quality) => Enum.IsDefined(quality)
        ? quality : SignalQuality.Unavailable;
    private static string RawQuality(SignalQuality quality) => Enum.IsDefined(quality)
        ? ReadoutStrings.Quality(quality) : ((int)quality).ToString(CultureInfo.InvariantCulture);
}
