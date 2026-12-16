using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.VisualTree;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Internal presentation, passive unless owned by a live KeySwitch. No host command or observation setter.</summary>
internal sealed class KeySwitchFace : TemplatedControl
{
    private static readonly IImmutableBrush White = new ImmutableSolidColorBrush(Color.Parse("#E5E7DE"));
    private static readonly IImmutableBrush Muted = new ImmutableSolidColorBrush(Color.Parse("#A8ADA8"));
    private static readonly IImmutableBrush Amber = new ImmutableSolidColorBrush(Industrial90Palette.AlarmAmber);
    private KeySwitchConfiguration? _configuration = KeySwitchConfiguration.Default;
    private KeySwitchObservation _observation = KeySwitchObservation.Empty;
    private KeySwitchStatus _status = KeySwitchStatus.NoData;
    private string _title = "", _reason = "";
    private bool _canRemove;
    private KeySwitchDial? _dial;
    private TextBlock? _titlePart, _left, _middle, _right, _positionFallback, _reasonPart;
    private LedMatrixDial? _positionMatrix, _statusMatrix;
    private Button? _remove;
    private KeySwitch? _owner;
    internal bool HasParts => _dial is not null && _left is not null && _middle is not null && _right is not null &&
        _remove is not null && _positionMatrix is not null && _positionFallback is not null && _statusMatrix is not null &&
        _titlePart is not null && _reasonPart is not null;
    internal bool RemoveFocused => _remove?.IsFocused == true;

    internal void SetOwner(KeySwitch? owner)
    {
        if (ReferenceEquals(_owner, owner)) return;
        if (_remove is not null) _remove.Click -= RemoveClicked;
        _owner = owner;
        ConfigureInput();
    }

    private void ConfigureInput()
    {
        IsHitTestVisible = _owner is not null;
        if (_remove is null) return;
        _remove.Focusable = _owner is not null;
        _remove.IsHitTestVisible = _owner is not null;
        if (_owner is not null) _remove.Click += RemoveClicked;
    }

    private void RemoveClicked(object? sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(sender, _remove)) _owner?.InvokeRemove(this);
    }

    internal bool FocusRemoval() => _remove?.Focus() == true;

    // Explicit destinations only: legends and small areas around physical detents.
    // The central key/cylinder is not an implicit toggle or rollover target.
    internal int? HitTarget(Point point)
    {
        bool Contains(Control? part) => part is not null && this.TranslatePoint(point, part) is Point local &&
            new Rect(part.Bounds.Size).Contains(local);
        if (Contains(_remove)) return KeySwitch.RemoveTarget;
        if (_configuration is not { } config) return null;
        if (Contains(_left)) return 0;
        if (config.Positions.Count == 3 && Contains(_middle)) return 1;
        if (Contains(_right)) return config.Positions.Count - 1;
        if (_dial is not null && this.TranslatePoint(point, _dial) is Point dialPoint && new Rect(_dial.Bounds.Size).Contains(dialPoint))
        {
            for (var i = 0; i < config.Positions.Count; i++)
            {
                var angle = KeySwitchDial.Angle(config.Positions.Count, i) * Math.PI / 180;
                var x = dialPoint.X - (_dial.Bounds.Width / 2 + 63 * Math.Sin(angle));
                var y = dialPoint.Y - (76 - 63 * Math.Cos(angle));
                if (x * x + y * y <= 18 * 18) return i;
            }
        }
        return null;
    }


    public KeySwitchFace() { IsHitTestVisible = false; Focusable = false; }

    internal string PositionText { get; private set; } = ReadoutStrings.KeySwitch(KeySwitchStatus.NoData);
    internal string StatusText { get; private set; } = ReadoutStrings.KeySwitch(KeySwitchStatus.NoData);
    internal bool CanRemoveKey { get; private set; }

    // The model supplies the current snapshot, not an inferred target.
    internal void Present(string title, KeySwitchConfiguration? configuration, KeySwitchObservation observation,
        KeySwitchStatus status, bool canRemove, string reason = "")
    {
        _title = title; _configuration = configuration; _observation = observation;
        _status = status; _canRemove = canRemove; _reason = reason;
        Refresh();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != TemplateProperty) return;
        if (_remove is not null) { _remove.Click -= RemoveClicked; _remove.Focusable = false; _remove.IsHitTestVisible = false; }
        _remove = null; _dial = null;
        _titlePart = _left = _middle = _right = _positionFallback = _reasonPart = null;
        _positionMatrix = _statusMatrix = null;
        _owner?.FaceTemplateChanged(this);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (_remove is not null) _remove.Click -= RemoveClicked;
        base.OnApplyTemplate(e);
        _titlePart = e.NameScope.Find("PART_Title") as TextBlock;
        _left = e.NameScope.Find("PART_Left") as TextBlock;
        _middle = e.NameScope.Find("PART_Middle") as TextBlock;
        _right = e.NameScope.Find("PART_Right") as TextBlock;
        _dial = e.NameScope.Find("PART_Dial") as KeySwitchDial;
        _positionMatrix = e.NameScope.Find("PART_Position") as LedMatrixDial;
        _positionFallback = e.NameScope.Find("PART_PositionFallback") as TextBlock;
        _statusMatrix = e.NameScope.Find("PART_Status") as LedMatrixDial;
        _remove = e.NameScope.Find("PART_Remove") as Button;
        _reasonPart = e.NameScope.Find("PART_Reason") as TextBlock;
        ConfigureInput();
        Refresh();
        _owner?.FaceTemplateChanged(this);
    }

    private void Refresh()
    {
        var index = _observation.PositionQuality == SignalQuality.Good && _observation.Position is int p &&
            _configuration?.Contains(p) == true ? (int?)p : null;
        PositionText = index is int confirmed ? _configuration!.Positions[confirmed].Label : ReadoutStrings.KeySwitch(KeySwitchStatus.NoData);
        StatusText = ReadoutStrings.KeySwitch(_status);
        CanRemoveKey = _canRemove && _status == KeySwitchStatus.Ready && index is int current &&
            _configuration!.Positions[current].Removable && _observation.KeyQuality == SignalQuality.Good && _observation.Presence == KeyPresence.Inserted;
        var count = _configuration?.Positions.Count ?? 0;
        if (_titlePart is not null) _titlePart.Text = _title;
        SetLegend(_left, count > 0 ? 0 : null, index);
        SetLegend(_middle, count == 3 ? 1 : null, index);
        SetLegend(_right, count > 0 ? count - 1 : null, index);
        _dial?.Present(_configuration, _observation);
        // The 340 DIP minimum leaves 310 DIP after chrome: all 11-cell
        // neutral states fit at 3.2 DIP pitch and spacing 1 (278.4 DIP).
        var fits = StatusReadoutPresentation.Fits(PositionText, 11) && PositionText.TrimEnd() == PositionText;
        if (_positionMatrix is not null)
        {
            _positionMatrix.Text = PositionText;
            _positionMatrix.LedBrush = index.HasValue ? White : Muted;
            _positionMatrix.IsVisible = fits;
        }
        if (_positionFallback is not null)
        {
            _positionFallback.Text = PositionText;
            _positionFallback.IsVisible = !fits;
        }
        if (_statusMatrix is not null)
        {
            _statusMatrix.Text = StatusText;
            _statusMatrix.LedBrush = _status is KeySwitchStatus.Ready or KeySwitchStatus.KeyOut or KeySwitchStatus.NoData or KeySwitchStatus.Unavailable ? Muted : Amber;
        }
        if (_remove is not null)
        {
            _remove.IsEnabled = CanRemoveKey;
            if (_owner is not null)
                IndustrialAutomationMetadata.Apply(_remove, (string.IsNullOrWhiteSpace(_title) ? "KeySwitch" : _title) + " — REMOVE KEY", StatusText, "KeySwitch.Remove");
        }
        if (_reasonPart is not null) _reasonPart.Text = _status == KeySwitchStatus.Blocked ? _reason : "";
    }

    private void SetLegend(TextBlock? part, int? index, int? confirmed)
    {
        if (part is null) return;
        part.Text = index is int i ? _configuration!.Positions[i].Label : "";
        part.Foreground = index.HasValue && index == confirmed ? White : Muted;
    }
}
