using Avalonia;
using Avalonia.Controls;

namespace IndustrialControls.Avalonia.Controls;

internal static class OperatorCommand
{
    public static void ObserveAvailability<T>(Action<T> refresh) where T : Button
    {
        Button.IsEffectivelyEnabledProperty.Changed.AddClassHandler<T>((control, _) => refresh(control));
        Button.CommandProperty.Changed.AddClassHandler<T>((control, _) => refresh(control));
        Button.CommandParameterProperty.Changed.AddClassHandler<T>((control, _) => refresh(control));
    }

    // Avalonia tracks CanExecute while attached. Public methods can also be called
    // before attachment, or after the button has left the logical tree.
    public static bool CanInvoke(Button button, bool isInterlocked) =>
        !isInterlocked && button.IsEffectivelyEnabled &&
        (button.Command?.CanExecute(button.CommandParameter) ?? true);
}
