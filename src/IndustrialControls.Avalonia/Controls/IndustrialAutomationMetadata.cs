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
        var revision = ++state.Revision;
        var normalizedName = NormalizeName(name, element.GetType().Name);
        state.Name.Update(element, AutomationProperties.NameProperty, normalizedName);
        if (state.Revision != revision) return;
        state.HelpText.Update(element, AutomationProperties.HelpTextProperty, NormalizeOptionalText(helpText));
        if (state.Revision != revision) return;

        if (state.AutomationPrefix != automationPrefix || state.AutomationName != normalizedName)
        {
            state.AutomationPrefix = automationPrefix;
            state.AutomationName = normalizedName;
            state.AutomationId.Update(element, AutomationProperties.AutomationIdProperty,
                CreateAutomationId(automationPrefix, normalizedName));
            if (state.Revision != revision) return;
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

    // Keep the original style-priority registration in place. Replacing it on
    // every reading would change its relative order against other style values.
    // Avalonia can unsubscribe a hidden binding: replay the latest generated
    // value when it becomes effective again. No timer or global subscription.
    private sealed class GeneratedValue<T> : IObservable<T>
    {
        private bool _initialized;
        private T _value = default!;
        private event Action<T>? Changed;

        public void Update(StyledElement owner, StyledProperty<T> property, T value)
        {
            if (_initialized)
            {
                if (EqualityComparer<T>.Default.Equals(_value, value)) return;
                _value = value;
                Changed?.Invoke(value);
                return;
            }

            _value = value;
            _initialized = true;
            // The property store owns this binding for the lifetime of the element.
            owner.Bind<T>(property, (IObservable<T>)this, BindingPriority.Style);
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            ArgumentNullException.ThrowIfNull(observer);
            Action<T> callback = observer.OnNext;
            Changed += callback;
            try
            {
                observer.OnNext(_value);
                return new Subscription(this, callback);
            }
            catch
            {
                Changed -= callback;
                throw;
            }
        }

        private sealed class Subscription(GeneratedValue<T> source, Action<T> callback) : IDisposable
        {
            private GeneratedValue<T>? _source = source;
            public void Dispose()
            {
                if (_source is not { } current) return;
                _source = null;
                current.Changed -= callback;
            }
        }
    }

    private sealed class MetadataState
    {
        public readonly GeneratedValue<string?> Name = new();
        public readonly GeneratedValue<string?> HelpText = new();
        public readonly GeneratedValue<string?> AutomationId = new();
        public readonly GeneratedValue<AccessibilityView> AccessibilityView = new();
        public readonly GeneratedValue<AutomationLiveSetting> LiveSetting = new();
        public long Revision;
        public string? AutomationPrefix;
        public string? AutomationName;
    }
}
