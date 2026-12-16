using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Passive Industrial90 equipment observation with independent state and speed quality.</summary>
public sealed class EquipmentIndicator : TemplatedControl
{
    public static readonly StyledProperty<string> TitleProperty = AvaloniaProperty.Register<EquipmentIndicator, string>(
        nameof(Title), string.Empty, defaultBindingMode: BindingMode.OneWay);
    public static readonly StyledProperty<EquipmentKind> KindProperty = AvaloniaProperty.Register<EquipmentIndicator, EquipmentKind>(
        nameof(Kind), EquipmentKind.Motor, defaultBindingMode: BindingMode.OneWay, validate: value => Enum.IsDefined(value));
    public static readonly StyledProperty<EquipmentSnapshot> SnapshotProperty = AvaloniaProperty.Register<EquipmentIndicator, EquipmentSnapshot>(
        nameof(Snapshot), EquipmentSnapshot.Default, defaultBindingMode: BindingMode.OneWay, validate: value => value is not null);
    public static readonly StyledProperty<bool> ShowSpeedProperty = AvaloniaProperty.Register<EquipmentIndicator, bool>(
        nameof(ShowSpeed), true, defaultBindingMode: BindingMode.OneWay);
    public static readonly DirectProperty<EquipmentIndicator, string> StatusSummaryProperty = AvaloniaProperty.RegisterDirect<EquipmentIndicator, string>(
        nameof(StatusSummary), c => c.StatusSummary);

    private EquipmentFace? _face;
    private string _statusSummary = string.Empty;
    private bool _initialized, _publishing, _publishAgain;

    public EquipmentIndicator()
    {
        Focusable = false;
        IsHitTestVisible = false;
        _initialized = true;
        Publish();
    }

    /// <summary>Host title and default accessible name.</summary>
    public string Title { get => GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <summary>Mechanical illustration; does not change the observation.</summary>
    public EquipmentKind Kind { get => GetValue(KindProperty); set => SetValue(KindProperty, value); }
    /// <summary>Non-null immutable host observation. Replace the whole snapshot on the UI thread.</summary>
    public EquipmentSnapshot Snapshot { get => GetValue(SnapshotProperty); set => SetValue(SnapshotProperty, value); }
    /// <summary>Shows the speed and its quality band; does not change the snapshot or summary.</summary>
    public bool ShowSpeed { get => GetValue(ShowSpeedProperty); set => SetValue(ShowSpeedProperty, value); }
    /// <summary>Read-only independent state and speed summary, also available without a face.</summary>
    public string StatusSummary => _statusSummary;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        _face = null;
        base.OnApplyTemplate(e);
        _face = e.NameScope.Find("PART_Face") as EquipmentFace;
        Publish();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!_initialized) return;
        if (change.Property == TemplateProperty) _face = null;
        else if (change.Property == TitleProperty || change.Property == KindProperty ||
            change.Property == SnapshotProperty || change.Property == ShowSpeedProperty) Publish();
    }

    // No clock, ancestor observers, host subscriptions, or callbacks to release on detach.
    // Avalonia owns the template and its bindings; dropping the old face on template change
    // prevents subsequent observations from reaching a replaced face.
    private void Publish()
    {
        if (!_initialized) return;
        if (_publishing) { _publishAgain = true; return; }
        _publishing = true;
        try
        {
            do
            {
                _publishAgain = false;
                var snapshot = Snapshot;
                var title = Title;
                _face?.Present(title, Kind, snapshot, ShowSpeed);
                var summary = snapshot.StatusSummary;
                SetAndRaise(StatusSummaryProperty, ref _statusSummary, summary);
                if (!_publishAgain)
                    IndustrialAutomationMetadata.Apply(this, title, summary, nameof(EquipmentIndicator));
            } while (_publishAgain);
        }
        finally { _publishing = false; }
    }
}
