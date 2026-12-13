using System;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Data;

namespace IndustrialControls.Avalonia.Controls;

internal static class IndustrialAutomationMetadata
{
    private static readonly ConditionalWeakTable<StyledElement, MetadataState> States =
        new();

    public static void Apply(
        StyledElement element,
        string? name,
        string? helpText,
        string automationPrefix)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentException.ThrowIfNullOrWhiteSpace(automationPrefix);

        var state = States.GetOrCreateValue(element);
        var normalizedName = NormalizeName(name, element.GetType().Name);
        state.Name.Update(element, AutomationProperties.NameProperty, normalizedName);
        state.HelpText.Update(element, AutomationProperties.HelpTextProperty, NormalizeOptionalText(helpText));

        if (state.AutomationPrefix != automationPrefix || state.AutomationName != normalizedName)
        {
            state.AutomationPrefix = automationPrefix;
            state.AutomationName = normalizedName;
            state.AutomationId.Update(element, AutomationProperties.AutomationIdProperty,
                CreateAutomationId(automationPrefix, normalizedName));
        }

        state.AccessibilityView.Update(element, AutomationProperties.AccessibilityViewProperty, AccessibilityView.Control);
    }

    public static void SetLiveRegion(StyledElement element, AutomationLiveSetting setting)
    {
        ArgumentNullException.ThrowIfNull(element);
        States.GetOrCreateValue(element).LiveSetting.Update(element, AutomationProperties.LiveSettingProperty, setting);
    }

    private static string NormalizeName(
        string? value,
        string fallback)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        return NeedsTrimming(value)
            ? value.Trim()
            : value;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return NeedsTrimming(value)
            ? value.Trim()
            : value;
    }

    private static bool NeedsTrimming(string value) =>
        value.Length > 0 &&
        (char.IsWhiteSpace(value[0]) ||
         char.IsWhiteSpace(value[^1]));

    private static string CreateAutomationId(
        string prefix,
        string name)
    {
        var builder =
            new StringBuilder(
                prefix.Length +
                name.Length +
                8);

        builder.Append(prefix);
        builder.Append('.');

        var hasNameCharacter = false;
        var separatorPending = false;

        foreach (var character in name)
        {
            if (char.IsLetterOrDigit(character))
            {
                if (separatorPending &&
                    hasNameCharacter)
                {
                    builder.Append('-');
                }

                builder.Append(character);
                hasNameCharacter = true;
                separatorPending = false;
            }
            else if (hasNameCharacter)
            {
                separatorPending = true;
            }
        }

        if (!hasNameCharacter)
        {
            builder.Append("Control");
        }

        return builder.ToString();
    }

    // Style priority keeps local values and bindings in charge. Install the next
    // default before removing its predecessor to avoid a transient empty value.
    private struct GeneratedValue<T>
    {
        private IDisposable? _registration;
        private T? _value;

        public void Update(StyledElement owner, StyledProperty<T> property, T value)
        {
            if (_registration is not null && EqualityComparer<T>.Default.Equals(_value, value))
                return;

            var previous = _registration;
            _value = value;
            _registration = owner.SetValue(property, value, BindingPriority.Style);
            previous?.Dispose();
        }
    }

    private sealed class MetadataState
    {
        public GeneratedValue<string?> Name;
        public GeneratedValue<string?> HelpText;
        public GeneratedValue<string?> AutomationId;
        public GeneratedValue<AccessibilityView> AccessibilityView;
        public GeneratedValue<AutomationLiveSetting> LiveSetting;
        public string? AutomationPrefix;
        public string? AutomationName;
    }
}
