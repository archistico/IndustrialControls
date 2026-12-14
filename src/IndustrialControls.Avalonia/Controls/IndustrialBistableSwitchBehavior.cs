using System;
using Avalonia.Controls.Primitives;

namespace IndustrialControls.Avalonia.Controls;

internal readonly record struct IndustrialBistableSwitchState(
    bool IsOn,
    bool IsIndeterminate,
    string StateText,
    string StatusText);

internal static class IndustrialBistableSwitchBehavior
{
    public static IndustrialBistableSwitchState Evaluate(
        bool? isChecked,
        string onCaption,
        string offCaption,
        bool isInterlocked,
        string interlockReason,
        bool canInvoke = true)
    {
        var isOn = isChecked == true;

        return new IndustrialBistableSwitchState(
            isOn,
            isChecked is null,
            isChecked is null ? "UNKNOWN" : isOn ? onCaption : offCaption,
            isInterlocked
                ? string.Concat(
                    "INTERLOCK — ",
                    interlockReason)
                : canInvoke ? "SWITCHING AVAILABLE" : "DISABLED");
    }

    public static bool TryToggle(
        ToggleButton control,
        bool isInterlocked,
        Action invokeClick)
    {
        ArgumentNullException.ThrowIfNull(control);

        if (!OperatorCommand.CanInvoke(control, isInterlocked))
        {
            return false;
        }

        // Use the same routed Click/Command path and state cycle as pointer input.
        invokeClick();

        return true;
    }

    public static string BuildAutomationHelp(
        IndustrialBistableSwitchState state) =>
        string.Concat(
            "State ",
            state.StateText,
            "; ",
            state.StatusText);
}
