using System.Globalization;
using System.Resources;
using Avalonia;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>State captions only; enum values, process rules and host text remain independent.</summary>
internal static class ReadoutStrings
{
    private static readonly ResourceManager Resources = new(
        "IndustrialControls.Avalonia.Resources.ReadoutStrings", typeof(ReadoutStrings).Assembly);

    // Neutral English is the shipped reference. Localized compact captions must fit
    // the existing matrix contract; a missing or unsuitable translation uses English.
    internal static string Caption(string key, int cells, CultureInfo? culture)
    {
        var neutral = Resources.GetString(key, CultureInfo.InvariantCulture)
            ?? throw new InvalidOperationException("Missing neutral readout resource: " + key);
        var translated = Resources.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        if (translated == neutral) return neutral;
        return !string.IsNullOrWhiteSpace(translated) && StatusReadoutPresentation.Fits(translated, cells)
            ? translated : neutral;
    }

    internal static string Text(string key, CultureInfo? culture = null)
    {
        var neutral = Resources.GetString(key, CultureInfo.InvariantCulture)
            ?? throw new InvalidOperationException("Missing neutral readout resource: " + key);
        var translated = Resources.GetString(key, culture ?? CultureInfo.CurrentUICulture);
        return string.IsNullOrWhiteSpace(translated) ? neutral : translated;
    }

    // Resolve per instance so the first control created cannot freeze the language.
    // A local binding or explicit value, including the English default, takes precedence.
    internal static void SetInterlockDefault(AvaloniaObject owner, StyledProperty<string> property, string key)
    {
        var reason = Text(key);
        if (reason != owner.GetValue(property))
            owner.SetValue(property, reason, global::Avalonia.Data.BindingPriority.Style);
    }

    internal static string Gauge(GaugeStatus state, CultureInfo? culture = null) =>
        Caption("Gauge." + (Enum.IsDefined(state) ? state.ToString() : nameof(GaugeStatus.Unavailable)), 12, culture);

    internal static string Quality(SignalQuality state, CultureInfo? culture = null) =>
        Caption("Quality." + (Enum.IsDefined(state) ? state.ToString() : nameof(SignalQuality.Unavailable)), 11, culture);

    internal static string Alarm(AlarmIndicatorVisualState state, CultureInfo? culture = null) =>
        Caption("Alarm." + (Enum.IsDefined(state) ? state.ToString() : nameof(AlarmIndicatorVisualState.Clear)), 14, culture);

    internal static string Level(LevelMeterStatus state, CultureInfo? culture = null) =>
        Caption("Level." + (Enum.IsDefined(state) ? state.ToString() : nameof(LevelMeterStatus.Unavailable)), 13, culture);

    internal static string Tank(TankLevelState state, CultureInfo? culture = null) =>
        Caption("Tank." + (Enum.IsDefined(state) ? state.ToString() : nameof(TankLevelState.Unknown)), 14, culture);

    internal static string Valve(ValveState state, CultureInfo? culture = null) =>
        Caption("Valve." + (Enum.IsDefined(state) ? state.ToString() : nameof(ValveState.Unknown)), 7, culture);

    internal static string ValvePosition(ValvePositionStatus state, bool mismatch, CultureInfo? culture = null) =>
        Caption("ValvePosition." + (state == ValvePositionStatus.Valid && mismatch ? "Mismatch" :
            Enum.IsDefined(state) ? state.ToString() : nameof(ValvePositionStatus.Unavailable)), 20, culture);

    internal static string ValveCompactPosition(ValveReading reading, CultureInfo? culture = null) =>
        reading.PositionStatus switch
        {
            ValvePositionStatus.Valid when reading.EndpointMismatch => Caption("ValvePosition.CompactMismatch", 12, culture),
            ValvePositionStatus.Uncertain => Quality(SignalQuality.Uncertain, culture),
            ValvePositionStatus.Unavailable when reading.PositionQuality is SignalQuality.Bad or SignalQuality.Unavailable => Quality(reading.PositionQuality, culture),
            ValvePositionStatus.BelowRange when reading.PositionQuality == SignalQuality.Uncertain => Caption("ValvePosition.CompactLowUncertain", 12, culture),
            ValvePositionStatus.AboveRange when reading.PositionQuality == SignalQuality.Uncertain => Caption("ValvePosition.CompactHighUncertain", 12, culture),
            _ => Caption("ValvePosition." + (Enum.IsDefined(reading.PositionStatus) ? reading.PositionStatus.ToString() : nameof(ValvePositionStatus.Unavailable)), 12, culture)
        };

    internal static string Confirmation(CommandConfirmState state, bool blocked, CultureInfo? culture = null) =>
        Caption("Confirmation." + (blocked ? "Blocked" : Enum.IsDefined(state) ? state.ToString() : nameof(CommandConfirmState.Unavailable)), 11, culture);

    internal static string KeySwitch(KeySwitchStatus state, CultureInfo? culture = null) =>
        Caption("KeySwitch." + (Enum.IsDefined(state) ? state.ToString() : nameof(KeySwitchStatus.Unavailable)), 11, culture);

    internal static string StackLight(StackLightStatus state, CultureInfo? culture = null) =>
        Caption("StackLight." + (Enum.IsDefined(state) ? state.ToString() : nameof(StackLightStatus.Unavailable)), 11, culture);

    internal static string EquipmentState(EquipmentState state, CultureInfo? culture = null) =>
        Caption("Equipment." + state, 11, culture);

    internal static string EquipmentOverflow(CultureInfo? culture = null) =>
        Caption("Equipment.Overflow", 11, culture);

    internal static string AlarmDescription(AlarmIndicatorVisualState state, CultureInfo? culture = null) =>
        state == AlarmIndicatorVisualState.ReturnedUnacknowledged
            ? Resources.GetString("Alarm.ReturnedDescription", culture ?? CultureInfo.CurrentUICulture)
                ?? Resources.GetString("Alarm.ReturnedDescription", CultureInfo.InvariantCulture)!
            : string.Empty;
}
