namespace IndustrialControls.Avalonia.Controls;

[Flags]
public enum CrtCellAttributes { None = 0, Intense = 1, Inverse = 2, Blink = 4 }

/// <summary>One terminal cell. The default value is a blank, unstyled cell.</summary>
public readonly record struct CrtCell
{
    private readonly char _character;
    public char Character => _character == '\0' ? ' ' : _character;
    public CrtCellAttributes Attributes { get; }

    public CrtCell(char character, CrtCellAttributes attributes = CrtCellAttributes.None)
    {
        if (!CrtBorders.Supports(character)) throw new ArgumentOutOfRangeException(nameof(character));
        ValidateAttributes(attributes);
        _character = character == ' ' ? '\0' : character;
        Attributes = attributes;
    }

    internal static void ValidateAttributes(CrtCellAttributes attributes)
    {
        const CrtCellAttributes all = CrtCellAttributes.Intense | CrtCellAttributes.Inverse | CrtCellAttributes.Blink;
        if ((attributes & ~all) != 0) throw new ArgumentOutOfRangeException(nameof(attributes));
    }
}

/// <summary>Independent read-only copy; indexer uses column, row (zero based).</summary>
public sealed class CrtBufferSnapshot
{
    private readonly CrtCell[] _cells;
    public int Columns => CrtTerminalBuffer.Columns;
    public int Rows { get; }
    public long Revision { get; }
    public int? ScrollbackOffset { get; }
    public int? CursorColumn { get; }
    public int? CursorRow { get; }
    public bool WrapPending { get; }

    internal CrtBufferSnapshot(int rows, long revision, Func<int, CrtCell[]> getRow,
        int? scrollbackOffset = null, int? cursorColumn = null, int? cursorRow = null, bool wrapPending = false)
    {
        Rows = rows;
        Revision = revision;
        ScrollbackOffset = scrollbackOffset;
        CursorColumn = cursorColumn;
        CursorRow = cursorRow;
        WrapPending = wrapPending;
        _cells = new CrtCell[rows * Columns];
        for (int row = 0; row < rows; row++)
            Array.Copy(getRow(row), 0, _cells, row * Columns, Columns);
    }

    public CrtCell this[int column, int row]
    {
        get
        {
            if ((uint)column >= (uint)Columns) throw new ArgumentOutOfRangeException(nameof(column));
            if ((uint)row >= (uint)Rows) throw new ArgumentOutOfRangeException(nameof(row));
            return _cells[row * Columns + column];
        }
    }
}

/// <summary>One committed operation. RowsScrolled supports later view anchoring.</summary>
public sealed class CrtBufferChangedEventArgs(long revision, int rowsScrolled, int previousHistoryCount, int historyCount) : EventArgs
{
    public long Revision { get; } = revision;
    public int RowsScrolled { get; } = rowsScrolled;
    public int PreviousHistoryCount { get; } = previousHistoryCount;
    public int HistoryCount { get; } = historyCount;
}

/// <summary>Fixed-grid text buffer; owner serializes access. No Avalonia, timers, or host commands.</summary>
public sealed class CrtTerminalBuffer
{
    public const int Columns = 80;
    public const int Rows = 30;
    public const int DefaultScrollbackCapacity = 1000;
    public const int MaxScrollbackCapacity = 10000;
    public const int MaxWriteLength = 65536;
    public const int TabWidth = 8;

    private readonly CrtCell[][] _rows = CreateRows();
    private CrtCell[]?[] _history;
    private int _historyStart;
    private readonly Action? _verifyAccess;

    public CrtTerminalBuffer(int scrollbackCapacity = DefaultScrollbackCapacity)
        : this(scrollbackCapacity, null) { }

    internal CrtTerminalBuffer(int scrollbackCapacity, Action? verifyAccess)
    {
        _verifyAccess = verifyAccess;
        ValidateCapacity(scrollbackCapacity);
        _history = new CrtCell[scrollbackCapacity][];
    }

    public int ScrollbackCapacity
    {
        get => _history.Length;
        set
        {
            _verifyAccess?.Invoke();
            ValidateCapacity(value);
            if (value == _history.Length) return;
            int previous = HistoryCount;
            int keep = Math.Min(value, previous);
            var replacement = new CrtCell[value][];
            for (int i = 0; i < keep; i++) replacement[i] = HistoryRow(previous - keep + i);
            _history = replacement;
            _historyStart = 0;
            HistoryCount = keep;
            Commit(0, previous);
        }
    }

    public int HistoryCount { get; private set; }
    public int CursorColumn { get; private set; }
    public int CursorRow { get; private set; }
    public bool WrapPending { get; private set; }
    public long Revision { get; private set; }
    public event EventHandler<CrtBufferChangedEventArgs>? Changed;

    public void Write(string text, CrtCellAttributes attributes = CrtCellAttributes.None)
        => WriteCore(text, attributes, appendLine: false);

    public void WriteLine(string text, CrtCellAttributes attributes = CrtCellAttributes.None)
        => WriteCore(text, attributes, appendLine: true);

    public void MoveCursor(int column, int row)
    {
        _verifyAccess?.Invoke();
        if ((uint)column >= Columns) throw new ArgumentOutOfRangeException(nameof(column));
        if ((uint)row >= Rows) throw new ArgumentOutOfRangeException(nameof(row));
        if (CursorColumn == column && CursorRow == row && !WrapPending) return;
        CursorColumn = column;
        CursorRow = row;
        WrapPending = false;
        Commit(0, HistoryCount);
    }

    public void Clear() => ClearCore(resetHistory: false);
    public void Reset() => ClearCore(resetHistory: true);

    public CrtBufferSnapshot GetViewportSnapshot(int scrollbackOffset = 0)
    {
        _verifyAccess?.Invoke();
        if ((uint)scrollbackOffset > (uint)HistoryCount) throw new ArgumentOutOfRangeException(nameof(scrollbackOffset));
        int first = HistoryCount - scrollbackOffset;
        bool live = scrollbackOffset == 0;
        return new CrtBufferSnapshot(Rows, Revision, row =>
        {
            int index = first + row;
            return index < HistoryCount ? HistoryRow(index) : _rows[index - HistoryCount];
        }, scrollbackOffset, live ? CursorColumn : null, live ? CursorRow : null, live && WrapPending);
    }

    public CrtBufferSnapshot GetHistorySnapshot()
    {
        _verifyAccess?.Invoke();
        return new(HistoryCount, Revision, HistoryRow);
    }

    private static CrtCell[][] CreateRows()
    {
        var rows = new CrtCell[Rows][];
        for (int i = 0; i < Rows; i++) rows[i] = new CrtCell[Columns];
        return rows;
    }

    private static void ValidateCapacity(int capacity)
    {
        if ((uint)capacity > MaxScrollbackCapacity) throw new ArgumentOutOfRangeException(nameof(capacity));
    }

    private void WriteCore(string text, CrtCellAttributes attributes, bool appendLine)
    {
        _verifyAccess?.Invoke();
        ArgumentNullException.ThrowIfNull(text);
        CrtCell.ValidateAttributes(attributes);
        if (text.Length > MaxWriteLength - (appendLine ? 1 : 0))
            throw new ArgumentOutOfRangeException(nameof(text));
        foreach (char c in text)
            if (!CrtBorders.Supports(c) && c is not ('\r' or '\n' or '\t'))
                throw new ArgumentException("Only printable ASCII, box drawing, CR, LF and TAB are supported.", nameof(text));
        if (text.Length == 0 && !appendLine) return;

        // Copy only touched rows, preserving the original row references for net no-op detection.
        var before = (CrtCell[][])_rows.Clone();
        var writable = new bool[Rows];
        int oldColumn = CursorColumn, oldRow = CursorRow, oldHistory = HistoryCount;
        bool oldWrap = WrapPending;
        int scrolled = 0;

        void NextLine()
        {
            CursorColumn = 0;
            WrapPending = false;
            if (CursorRow < Rows - 1) { CursorRow++; return; }
            AppendHistory(_rows[0]);
            Array.Copy(_rows, 1, _rows, 0, Rows - 1);
            Array.Copy(writable, 1, writable, 0, Rows - 1);
            _rows[Rows - 1] = new CrtCell[Columns];
            writable[Rows - 1] = true;
            scrolled++;
        }

        void Put(char c)
        {
            if (WrapPending) NextLine();
            var cell = new CrtCell(c, attributes);
            if (_rows[CursorRow][CursorColumn] != cell)
            {
                if (!writable[CursorRow])
                {
                    _rows[CursorRow] = (CrtCell[])_rows[CursorRow].Clone();
                    writable[CursorRow] = true;
                }
                _rows[CursorRow][CursorColumn] = cell;
            }
            if (CursorColumn == Columns - 1) WrapPending = true;
            else CursorColumn++;
        }

        foreach (char c in text)
        {
            switch (c)
            {
                case '\r': CursorColumn = 0; WrapPending = false; break;
                case '\n': NextLine(); break;
                case '\t':
                    if (WrapPending) NextLine();
                    int count = TabWidth - CursorColumn % TabWidth;
                    for (int i = 0; i < count; i++) Put(' ');
                    break;
                default: Put(c); break;
            }
        }
        if (appendLine) NextLine();

        // Even identical retained rows advance the history timeline (viewport anchoring).
        bool changed = oldColumn != CursorColumn || oldRow != CursorRow || oldWrap != WrapPending ||
            (scrolled != 0 && ScrollbackCapacity != 0);
        for (int r = 0; !changed && r < Rows; r++)
            changed = !ReferenceEquals(before[r], _rows[r]) && !before[r].AsSpan().SequenceEqual(_rows[r]);
        if (changed) Commit(scrolled, oldHistory);
    }

    private void AppendHistory(CrtCell[] row)
    {
        int capacity = _history.Length;
        if (capacity == 0) return;
        if (HistoryCount < capacity)
        {
            _history[(_historyStart + HistoryCount) % capacity] = row;
            HistoryCount++;
        }
        else
        {
            _history[_historyStart] = row;
            _historyStart = (_historyStart + 1) % capacity;
        }
    }

    private CrtCell[] HistoryRow(int index) => _history[(_historyStart + index) % _history.Length]!;

    private void ClearCore(bool resetHistory)
    {
        _verifyAccess?.Invoke();
        int previous = HistoryCount;
        bool changed = CursorColumn != 0 || CursorRow != 0 || WrapPending || (resetHistory && previous != 0);
        for (int r = 0; r < Rows; r++)
        {
            if (Array.Exists(_rows[r], static cell => cell != default))
            {
                _rows[r] = new CrtCell[Columns];
                changed = true;
            }
        }
        CursorColumn = CursorRow = 0;
        WrapPending = false;
        if (resetHistory)
        {
            Array.Clear(_history);
            HistoryCount = _historyStart = 0;
        }
        if (changed) Commit(0, previous);
    }

    private void Commit(int rowsScrolled, int previousHistoryCount)
    {
        Revision++;
        // Synchronous post-commit notification; reentrant owner writes commit independently.
        Changed?.Invoke(this, new CrtBufferChangedEventArgs(Revision, rowsScrolled, previousHistoryCount, HistoryCount));
    }
}
