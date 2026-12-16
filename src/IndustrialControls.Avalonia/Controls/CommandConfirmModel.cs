using System.Windows.Input;

namespace IndustrialControls.Avalonia.Controls;

/// <summary>Local confirmation state, not a process acknowledgement.</summary>
public enum CommandConfirmState { Unavailable, Ready, Armed, Dispatching }

internal readonly record struct CommandConfirmContext(
    bool Attached, bool Visible, bool Enabled, bool Authorized, bool Interlocked,
    ICommand? Command, object? Parameter, string Title, TimeSpan Timeout)
{
    internal bool PermitsRequest => Attached && Visible && Enabled && Authorized && !Interlocked && Command is not null;
    internal static CommandConfirmContext Initial => new(false, false, false, false, false, null, null, "", TimeSpan.FromSeconds(10));
}

/// <summary>Single UI-thread, single-use local confirmation; never certifies a plant action.</summary>
internal sealed class CommandConfirmModel(TimeProvider clock)
{
    private CommandConfirmContext _context = CommandConfirmContext.Initial;
    private bool _canExecute, _busy, _dispatching;
    private long? _armedAt;
    private long _revision;

    internal CommandConfirmState State => _dispatching ? CommandConfirmState.Dispatching :
        !_context.PermitsRequest || !_canExecute ? CommandConfirmState.Unavailable :
        _armedAt.HasValue ? CommandConfirmState.Armed : CommandConfirmState.Ready;
    internal bool CanArm => !_busy && State == CommandConfirmState.Ready;
    internal bool CanExecuteConfirmation => !_busy && State == CommandConfirmState.Armed;
    internal bool CanCancel => !_busy && State == CommandConfirmState.Armed;

    internal static bool IsValidTimeout(TimeSpan timeout) => timeout >= TimeSpan.FromSeconds(1) && timeout <= TimeSpan.FromSeconds(60);

    // Compare by identity, not host-defined Equals. Explicit property notifications
    // can also invalidate an arm even when the value/reference compares unchanged.
    internal void UpdateContext(CommandConfirmContext context, bool identityChanged = false)
    {
        if (!IsValidTimeout(context.Timeout)) throw new ArgumentOutOfRangeException(nameof(context));
        if (!identityChanged && SameContext(_context, context)) return;
        _context = context;
        _canExecute = false;
        Cancel();
        if (!_busy) RefreshAvailability();
    }

    private static bool SameContext(CommandConfirmContext a, CommandConfirmContext b) =>
        a.Attached == b.Attached && a.Visible == b.Visible && a.Enabled == b.Enabled &&
        a.Authorized == b.Authorized && a.Interlocked == b.Interlocked &&
        ReferenceEquals(a.Command, b.Command) && ReferenceEquals(a.Parameter, b.Parameter) &&
        string.Equals(a.Title, b.Title, StringComparison.Ordinal) && a.Timeout == b.Timeout;

    internal void Cancel()
    {
        _armedAt = null;
        unchecked { _revision++; }
    }

    // B2 calls on CanExecuteChanged and other explicit availability refreshes.
    // A reentrant notification cannot safely query host code again: invalidate
    // instead. A later refresh can establish readiness but cannot restore an arm.
    internal void RefreshAvailability()
    {
        if (_busy) { _canExecute = false; Cancel(); return; }
        _busy = true;
        try { Tick(); QueryAvailability(); }
        finally { _busy = false; }
    }

    internal void Tick()
    {
        if (_armedAt is long start && clock.GetElapsedTime(start, clock.GetTimestamp()) >= _context.Timeout)
            Cancel();
    }

    internal bool TryArm()
    {
        if (_busy) return false;
        Tick();
        if (!CanArm) return false;
        _busy = true;
        try
        {
            if (!QueryAvailability()) return false;
            _armedAt = clock.GetTimestamp();
            return true;
        }
        finally { _busy = false; }
    }

    internal bool TryExecute(Action? onDispatching = null)
    {
        if (_busy) return false;
        Tick();
        if (!CanExecuteConfirmation) return false;
        _busy = true;
        try
        {
            if (!QueryAvailability()) return false;
            Tick(); // Host CanExecute may have consumed the remaining time.
            if (!_armedAt.HasValue) return false;
            var command = _context.Command!;
            var parameter = _context.Parameter;
            var start = _armedAt.Value;
            var timeout = _context.Timeout;
            Cancel(); // Consume before calling any host execution code.
            var dispatchRevision = _revision;
            _dispatching = true;
            if (onDispatching is not null)
            {
                // UI publication may synchronously invalidate the context. Recheck
                // before invoking the host, including time consumed by observers.
                onDispatching();
                if (dispatchRevision != _revision || !QueryAvailability() ||
                    clock.GetElapsedTime(start, clock.GetTimestamp()) >= timeout) return false;
            }
            command.Execute(parameter);
            // Re-evaluate the *current* context after successful dispatch.
            // Do not call host code from finally or mask an Execute exception.
            QueryAvailability();
            return true;
        }
        catch
        {
            _canExecute = false;
            Cancel();
            throw;
        }
        finally { _dispatching = false; _busy = false; }
    }

    private bool QueryAvailability()
    {
        var context = _context;
        var revision = _revision;
        try
        {
            var allowed = context.PermitsRequest && context.Command!.CanExecute(context.Parameter);
            _canExecute = allowed && revision == _revision && _context.PermitsRequest;
            if (!_canExecute) Cancel();
            return _canExecute;
        }
        catch
        {
            _canExecute = false;
            Cancel();
            throw;
        }
    }
}
