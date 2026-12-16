using System.Windows.Input;

namespace IndustrialControls.Avalonia.Controls;

// B2 publishes the immutable input and request contracts; model internals remain internal.
public sealed record KeySwitchPosition(string Label, bool Removable);

public sealed class KeySwitchConfiguration
{
    public static KeySwitchConfiguration Default { get; } = new([
        new("LOCAL", true), new("REMOTE", false)]);

    public IReadOnlyList<KeySwitchPosition> Positions { get; }
    internal int PositionMask => (1 << Positions.Count) - 1;

    public KeySwitchConfiguration(IEnumerable<KeySwitchPosition> positions)
    {
        ArgumentNullException.ThrowIfNull(positions);
        var copy = positions.Take(4).ToArray();
        if (copy.Length is < 2 or > 3 || copy.Any(p => p is null || string.IsNullOrWhiteSpace(p.Label)) ||
            copy.Select(p => p.Label.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != copy.Length)
            throw new ArgumentException("Two or three uniquely labelled positions are required.", nameof(positions));
        Positions = Array.AsReadOnly(copy);
    }

    internal bool Contains(int index) => index >= 0 && index < Positions.Count;
}

public enum KeyPresence { Unknown, Absent, Inserted }
public enum KeySwitchRequestKind { SelectPosition, RemoveKey }
internal enum KeySwitchStatus { Ready, Blocked, NoAuthorization, KeyOut, KeyUnknown, NoData, BadSignal, InvalidConfiguration, Unavailable }

public readonly record struct KeySwitchObservation(int? Position, SignalQuality PositionQuality,
    KeyPresence Presence, SignalQuality KeyQuality)
{
    public static KeySwitchObservation Empty => new(null, SignalQuality.Unavailable, KeyPresence.Unknown, SignalQuality.Unavailable);
}

// The payload is a snapshot for the host, not a proof of authentication.
public sealed record KeySwitchRequest(KeySwitchRequestKind Kind, int ObservedPosition, int? Destination,
    KeySwitchConfiguration Configuration, object? Context);

internal readonly record struct KeySwitchContext(KeySwitchConfiguration? Configuration, KeySwitchObservation Observation,
    bool Attached, bool Visible, bool Enabled, bool Authorized, bool Interlocked,
    int AllowedPositionsMask, bool RemovalAuthorized, ICommand? Command, object? RequestContext, string Title)
{
    internal static KeySwitchContext Initial => new(KeySwitchConfiguration.Default, KeySwitchObservation.Empty,
        false, false, false, false, false, 0, false, null, null, "");
}

/// <summary>Single UI-thread request model, with host-owned observations and no implicit acknowledgement.</summary>
internal sealed class KeySwitchModel
{
    private KeySwitchContext _context = KeySwitchContext.Initial;
    private long _revision;
    private bool _busy, _canRemove;
    private int _availableMask;

    internal KeySwitchObservation Observation => _context.Observation;
    internal KeySwitchConfiguration? Configuration => _context.Configuration;
    internal long Revision => _revision;
    internal int AvailablePositionsMask => _busy ? 0 : _availableMask;
    internal bool CanRemoveKey => !_busy && _canRemove;
    internal bool CanSelect(int index) => Configuration?.Contains(index) == true && (AvailablePositionsMask & (1 << index)) != 0;
    internal int? ConfirmedPosition => _context.Observation.PositionQuality == SignalQuality.Good &&
        _context.Observation.Position is int index && Configuration?.Contains(index) == true ? index : null;
    internal string? SelectedLabel => ConfirmedPosition is int index ? Configuration!.Positions[index].Label : null;
    internal bool KeyConfirmedInserted => _context.Observation.KeyQuality == SignalQuality.Good &&
        _context.Observation.Presence == KeyPresence.Inserted;
    internal KeySwitchStatus Status
    {
        get
        {
            var local = LocalStatus(_context);
            return local != KeySwitchStatus.Ready ? local :
                AvailablePositionsMask != 0 || CanRemoveKey ? KeySwitchStatus.Ready : KeySwitchStatus.Unavailable;
        }
    }

    internal void UpdateContext(KeySwitchContext context, bool identityChanged = false)
    {
        if (context.AllowedPositionsMask < 0) throw new ArgumentOutOfRangeException(nameof(context));
        if (!identityChanged && SameContext(_context, context)) return;
        _context = context;
        Invalidate();
    }

    private static bool SameContext(KeySwitchContext a, KeySwitchContext b) =>
        ReferenceEquals(a.Configuration, b.Configuration) && a.Observation == b.Observation &&
        a.Attached == b.Attached && a.Visible == b.Visible && a.Enabled == b.Enabled &&
        a.Authorized == b.Authorized && a.Interlocked == b.Interlocked &&
        a.AllowedPositionsMask == b.AllowedPositionsMask && a.RemovalAuthorized == b.RemovalAuthorized &&
        ReferenceEquals(a.Command, b.Command) && ReferenceEquals(a.RequestContext, b.RequestContext) &&
        string.Equals(a.Title, b.Title, StringComparison.Ordinal);

    // Also called for lost capture, explicit host invalidation or CanExecuteChanged.
    internal void Invalidate()
    {
        unchecked { _revision++; }
        _availableMask = 0;
        _canRemove = false;
    }

    private static KeySwitchStatus LocalStatus(KeySwitchContext context)
    {
        var observation = context.Observation;
        if (context.Interlocked) return KeySwitchStatus.Blocked;
        if (context.Configuration is null) return KeySwitchStatus.InvalidConfiguration;
        if (observation.PositionQuality == SignalQuality.Unavailable || !observation.Position.HasValue)
            return KeySwitchStatus.NoData;
        if (observation.PositionQuality != SignalQuality.Good) return KeySwitchStatus.BadSignal;
        if (!context.Configuration.Contains(observation.Position.Value)) return KeySwitchStatus.NoData;
        if (observation.KeyQuality != SignalQuality.Good || observation.Presence is not (KeyPresence.Absent or KeyPresence.Inserted))
            return KeySwitchStatus.KeyUnknown;
        if (observation.Presence == KeyPresence.Absent) return KeySwitchStatus.KeyOut;
        if (!context.Authorized) return KeySwitchStatus.NoAuthorization;
        if (!context.Attached || !context.Visible || !context.Enabled || context.Command is null)
            return KeySwitchStatus.Unavailable;
        return KeySwitchStatus.Ready;
    }

    private static KeySwitchRequest? BuildRequest(KeySwitchContext context, KeySwitchRequestKind kind, int? destination)
    {
        if (LocalStatus(context) != KeySwitchStatus.Ready) return null;
        var configuration = context.Configuration!;
        var observed = context.Observation.Position!.Value;
        if (kind == KeySwitchRequestKind.SelectPosition)
        {
            if (destination is not int index || !configuration.Contains(index) || index == observed ||
                (context.AllowedPositionsMask & (1 << index)) == 0) return null;
        }
        else if (kind == KeySwitchRequestKind.RemoveKey)
        {
            if (destination.HasValue || !context.RemovalAuthorized || !configuration.Positions[observed].Removable) return null;
        }
        else return null;
        return new(kind, observed, destination, configuration, context.RequestContext);
    }

    // Refresh all candidates independently. Never publish a partial snapshot if
    // any CanExecute callback changes context or reenters the model.
    internal void RefreshAvailability()
    {
        Invalidate();
        if (_busy) return;
        var context = _context;
        var revision = _revision;
        if (LocalStatus(context) != KeySwitchStatus.Ready) return;
        _busy = true;
        try
        {
            var mask = 0;
            for (var index = 0; index < context.Configuration!.Positions.Count; index++)
            {
                var request = BuildRequest(context, KeySwitchRequestKind.SelectPosition, index);
                if (request is not null && context.Command!.CanExecute(request)) mask |= 1 << index;
                if (revision != _revision) return;
            }
            var removal = BuildRequest(context, KeySwitchRequestKind.RemoveKey, null);
            var canRemove = removal is not null && context.Command!.CanExecute(removal);
            if (revision != _revision) return;
            _availableMask = mask;
            _canRemove = canRemove;
        }
        finally { _busy = false; }
    }

    // The caller captures Revision at the start of a deliberate gesture. Consume
    // it on the attempt, even if denied. A fresh CanExecute is mandatory; the
    // presentation cache is never an authorization. No host code after Execute.
    internal bool TryRequest(KeySwitchRequestKind kind, int? destination, long gestureRevision)
    {
        if (_busy || gestureRevision != _revision) return false;
        var context = _context;
        Invalidate();
        var revision = _revision;
        var request = BuildRequest(context, kind, destination);
        if (request is null) return false;
        _busy = true;
        try
        {
            var command = context.Command!;
            if (!command.CanExecute(request) || revision != _revision) return false;
            command.Execute(request);
            return true;
        }
        finally { _busy = false; }
    }

    // No wrapping and no skipping a forbidden adjacent destination.
    internal bool TryAdjacent(int direction, long gestureRevision)
    {
        if (direction is not (-1 or 1) || ConfirmedPosition is not int index) return false;
        return TryRequest(KeySwitchRequestKind.SelectPosition, index + direction, gestureRevision);
    }
}
