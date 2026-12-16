using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class CRT02TerminalBufferTests
{
    private static string Text(CrtBufferSnapshot snapshot, int row) =>
        new(Enumerable.Range(0, snapshot.Columns).Select(column => snapshot[column, row].Character).ToArray());

    [Fact]
    public void DefaultsAndIndependentInstances()
    {
        var b = new CrtTerminalBuffer();
        var other = new CrtTerminalBuffer();
        var s = b.GetViewportSnapshot();
        Assert.Equal(80, s.Columns);
        Assert.Equal(30, s.Rows);
        Assert.Equal(1000, b.ScrollbackCapacity);
        Assert.Equal(0L, b.Revision);
        Assert.Equal(0, b.HistoryCount);
        Assert.Equal((int?)0, s.CursorColumn);
        Assert.Equal((int?)0, s.CursorRow);
        Assert.False(s.WrapPending);
        for (int r = 0; r < s.Rows; r++) Assert.Equal(new string(' ', 80), Text(s, r));
        Assert.Equal(new CrtCell(' '), default(CrtCell));
        b.Write("A");
        Assert.Equal(' ', other.GetViewportSnapshot()[0, 0].Character);
        Assert.True(typeof(CrtTerminalBuffer).IsPublic);
        Assert.True(typeof(CrtCell).IsPublic);
        Assert.True(typeof(CrtBufferSnapshot).IsPublic);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    [InlineData(10000)]
    public void ValidCapacity(int capacity)
    {
        var b = new CrtTerminalBuffer(capacity);
        Assert.Equal(capacity, b.ScrollbackCapacity);
        Assert.Equal(0, b.GetHistorySnapshot().Rows);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10001)]
    [InlineData(int.MaxValue)]
    public void InvalidCapacityIsAtomic(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrtTerminalBuffer(capacity));
        var b = new CrtTerminalBuffer(3);
        b.Write("A");
        long revision = b.Revision;
        int events = 0;
        b.Changed += (_, _) => events++;
        Assert.Throws<ArgumentOutOfRangeException>(() => b.ScrollbackCapacity = capacity);
        Assert.Equal(3, b.ScrollbackCapacity);
        Assert.Equal(revision, b.Revision);
        Assert.Equal(0, events);
        Assert.Equal('A', b.GetViewportSnapshot()[0, 0].Character);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void PrintableAsciiAndAllFlagCombinations(int flags)
    {
        var b = new CrtTerminalBuffer();
        var attributes = (CrtCellAttributes)flags;
        string printable = new(Enumerable.Range(32, 95).Select(x => (char)x).ToArray());
        b.Write(printable, attributes);
        var s = b.GetViewportSnapshot();
        for (int i = 0; i < printable.Length; i++)
        {
            Assert.Equal(printable[i], s[i % 80, i / 80].Character);
            Assert.Equal(attributes, s[i % 80, i / 80].Attributes);
        }
        Assert.Equal(CrtCellAttributes.None, s[15, 1].Attributes);
        Assert.Equal(15, b.CursorColumn);
        Assert.Equal(1, b.CursorRow);
        Assert.False(b.WrapPending);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(-1)]
    [InlineData(16)]
    public void InvalidFlagsAreAtomic(int flags)
    {
        var b = new CrtTerminalBuffer();
        var attributes = (CrtCellAttributes)flags;
        Assert.Throws<ArgumentOutOfRangeException>(() => new CrtCell('A', attributes));
        Assert.Throws<ArgumentOutOfRangeException>(() => b.Write("A", attributes));
        Assert.Throws<ArgumentOutOfRangeException>(() => b.WriteLine("", attributes));
        Assert.Throws<ArgumentOutOfRangeException>(() => b.Write("", attributes));
        Assert.Equal(0L, b.Revision);
    }

    [Theory]
    [InlineData("\u001b[31m")]
    [InlineData("\b")]
    [InlineData("\0")]
    [InlineData("\u007f")]
    [InlineData("é")]
    [InlineData("\v")]
    public void InvalidTextDoesNotPartiallyWriteOrScroll(string invalid)
    {
        var b = new CrtTerminalBuffer(2);
        b.MoveCursor(79, 29);
        b.Write("Z");
        long revision = b.Revision;
        int events = 0;
        b.Changed += (_, _) => events++;
        Assert.Throws<ArgumentException>(() => b.Write("A\n" + invalid));
        Assert.Throws<ArgumentException>(() => b.WriteLine("A\n" + invalid));
        Assert.Equal(revision, b.Revision);
        Assert.Equal(0, events);
        Assert.Equal(0, b.HistoryCount);
        Assert.Equal(79, b.CursorColumn);
        Assert.Equal(29, b.CursorRow);
        Assert.True(b.WrapPending);
        Assert.Equal('Z', b.GetViewportSnapshot()[79, 29].Character);
    }

    [Fact]
    public void NullAndLengthLimitsAreAtomic()
    {
        var b = new CrtTerminalBuffer(0);
        Assert.Throws<ArgumentNullException>(() => b.Write(null!));
        Assert.Throws<ArgumentNullException>(() => b.WriteLine(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => b.Write(new string('A', 65537)));
        Assert.Throws<ArgumentOutOfRangeException>(() => b.WriteLine(new string('A', 65536)));
        Assert.Equal(0L, b.Revision);
        b.Write(new string('A', 65536));
        Assert.Equal(1L, b.Revision);
        b.WriteLine(new string('B', 65535));
        Assert.Equal(2L, b.Revision);
        Assert.Equal(0, b.HistoryCount);
        Assert.Equal(0, b.CursorColumn);
        Assert.False(b.WrapPending);
    }

    [Fact]
    public void ExactWidthDefersWrapUntilNextPrintable()
    {
        var b = new CrtTerminalBuffer();
        b.Write(new string('X', 80));
        var s = b.GetViewportSnapshot();
        Assert.Equal(new string('X', 80), Text(s, 0));
        Assert.True(b.WrapPending);
        Assert.True(s.WrapPending);
        Assert.Equal(79, b.CursorColumn);
        Assert.Equal(0, b.CursorRow);
        b.Write("Y");
        Assert.Equal(1, b.CursorRow);
        Assert.Equal(1, b.CursorColumn);
        Assert.Equal('Y', b.GetViewportSnapshot()[0, 1].Character);
        Assert.False(b.WrapPending);
    }

    [Theory]
    [InlineData("\n", 1, 0)]
    [InlineData("\r\n", 1, 0)]
    [InlineData("\r", 0, 0)]
    [InlineData("\t", 1, 8)]
    [InlineData("Q", 1, 1)]
    public void ControlsAfterExactWidth(string suffix, int row, int column)
    {
        var b = new CrtTerminalBuffer();
        b.Write(new string('X', 80));
        b.Write(suffix);
        Assert.Equal(row, b.CursorRow);
        Assert.Equal(column, b.CursorColumn);
        Assert.False(b.WrapPending);
        Assert.Equal(new string('X', 80), Text(b.GetViewportSnapshot(), 0));
    }

    [Theory]
    [InlineData(0, 8, false)]
    [InlineData(1, 8, false)]
    [InlineData(8, 16, false)]
    [InlineData(71, 72, false)]
    [InlineData(72, 79, true)]
    [InlineData(79, 79, true)]
    public void TabOverwritesSpacesWithAttributes(int start, int end, bool wrap)
    {
        var b = new CrtTerminalBuffer();
        b.Write(new string('X', 80));
        b.MoveCursor(start, 0);
        b.Write("\t", CrtCellAttributes.Inverse);
        Assert.Equal(end, b.CursorColumn);
        Assert.Equal(wrap, b.WrapPending);
        var s = b.GetViewportSnapshot();
        int stop = Math.Min(80, (start / 8 + 1) * 8);
        for (int c = 0; c < 80; c++)
        {
            bool erased = c >= start && c < stop;
            Assert.Equal(erased ? ' ' : 'X', s[c, 0].Character);
            Assert.Equal(erased ? CrtCellAttributes.Inverse : CrtCellAttributes.None, s[c, 0].Attributes);
        }
    }

    [Fact]
    public void WriteLineAtWidthIsOneCommitAndOneLineAdvance()
    {
        var b = new CrtTerminalBuffer();
        int events = 0;
        b.Changed += (_, _) => events++;
        b.WriteLine(new string('Z', 80));
        Assert.Equal(1, b.CursorRow);
        Assert.Equal(0, b.CursorColumn);
        Assert.Equal(1L, b.Revision);
        Assert.Equal(1, events);
        b.WriteLine("");
        Assert.Equal(2, b.CursorRow);
        Assert.Equal(2, events);
    }

    [Fact]
    public void CarriageReturnOverwritesWithoutErasingRemainder()
    {
        var b = new CrtTerminalBuffer();
        b.Write("ABCDE\rXY");
        Assert.StartsWith("XYCDE", Text(b.GetViewportSnapshot(), 0));
        Assert.Equal(2, b.CursorColumn);
        Assert.Equal(0, b.CursorRow);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(80, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 30)]
    public void InvalidMoveIsAtomic(int col, int row)
    {
        var b = new CrtTerminalBuffer();
        b.Write(new string('X', 80));
        long rev = b.Revision;
        Assert.Throws<ArgumentOutOfRangeException>(() => b.MoveCursor(col, row));
        Assert.Equal(rev, b.Revision);
        Assert.True(b.WrapPending);
        Assert.Equal(79, b.CursorColumn);
        Assert.Equal(0, b.CursorRow);
    }

    [Fact]
    public void MoveToSameCoordinatesCancelsPendingWrap()
    {
        var b = new CrtTerminalBuffer();
        b.Write(new string('X', 80));
        b.MoveCursor(79, 0);
        Assert.False(b.WrapPending);
        b.Write("Y");
        Assert.Equal(0, b.CursorRow);
        Assert.Equal('Y', b.GetViewportSnapshot()[79, 0].Character);
        Assert.True(b.WrapPending);
    }

    [Fact]
    public void RingEvictsOldestAndViewportSpansHistoryAndLive()
    {
        var b = new CrtTerminalBuffer(3);
        for (int i = 0; i < 35; i++) b.WriteLine(i.ToString("D2", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(3, b.HistoryCount);
        var h = b.GetHistorySnapshot();
        Assert.StartsWith("03", Text(h, 0));
        Assert.StartsWith("04", Text(h, 1));
        Assert.StartsWith("05", Text(h, 2));
        Assert.Null(h.CursorRow);
        var v = b.GetViewportSnapshot(2);
        Assert.Equal((int?)2, v.ScrollbackOffset);
        Assert.Null(v.CursorColumn);
        Assert.Null(v.CursorRow);
        Assert.False(v.WrapPending);
        Assert.StartsWith("04", Text(v, 0));
        Assert.StartsWith("06", Text(v, 2));
        Assert.StartsWith("33", Text(v, 29));
        // 35 WriteLine calls expel 6 rows; live starts at 06, offset 2 ends at 33.
        Assert.StartsWith("06", Text(b.GetViewportSnapshot(), 0));
        Assert.Equal(29, b.CursorRow);
        Assert.Equal(0, b.CursorColumn);
    }

    [Fact]
    public void CapacityShrinkKeepsNewestAndGrowthDoesNotResurrectRows()
    {
        var b = new CrtTerminalBuffer(4);
        for (int i = 0; i < 35; i++) b.WriteLine(i.ToString("D2", System.Globalization.CultureInfo.InvariantCulture));
        b.ScrollbackCapacity = 2;
        Assert.Equal(2, b.HistoryCount);
        Assert.StartsWith("04", Text(b.GetHistorySnapshot(), 0));
        b.ScrollbackCapacity = 5;
        Assert.Equal(2, b.HistoryCount);
        b.WriteLine("35");
        Assert.StartsWith("06", Text(b.GetHistorySnapshot(), 2));
        b.ScrollbackCapacity = 0;
        Assert.Equal(0, b.HistoryCount);
        b.WriteLine("36");
        Assert.Equal(0, b.HistoryCount);
        Assert.StartsWith("08", Text(b.GetViewportSnapshot(), 0));
    }

    [Fact]
    public void MaximumCapacityRemainsBoundedOnLargeBatch()
    {
        var b = new CrtTerminalBuffer(10000);
        b.Write(new string('\n', 10050));
        Assert.Equal(10000, b.HistoryCount);
        Assert.Equal(10000, b.GetHistorySnapshot().Rows);
        Assert.Equal(29, b.CursorRow);
        Assert.Equal(1L, b.Revision);
    }

    [Fact]
    public void ClearKeepsHistoryResetRemovesItAndPreservesCapacity()
    {
        var b = new CrtTerminalBuffer(4);
        b.WriteLine("HISTORY", CrtCellAttributes.Intense);
        b.Write(new string('\n', 29));
        Assert.Equal(1, b.HistoryCount);
        b.Write("LIVE", CrtCellAttributes.Blink);
        b.Clear();
        Assert.Equal(1, b.HistoryCount);
        Assert.StartsWith("HISTORY", Text(b.GetHistorySnapshot(), 0));
        Assert.Equal(CrtCellAttributes.Intense, b.GetHistorySnapshot()[0, 0].Attributes);
        Assert.Equal(0, b.CursorRow);
        Assert.Equal(0, b.CursorColumn);
        Assert.Equal(new CrtCell(' '), b.GetViewportSnapshot()[0, 29]);
        b.Reset();
        Assert.Equal(0, b.HistoryCount);
        Assert.Equal(4, b.ScrollbackCapacity);
    }

    [Fact]
    public void SnapshotsRemainImmutableAfterWritesScrollAndReset()
    {
        var b = new CrtTerminalBuffer(2);
        b.WriteLine("OLD", CrtCellAttributes.Blink);
        var old = b.GetViewportSnapshot();
        b.Write(new string('\n', 29));
        var history = b.GetHistorySnapshot();
        b.Write(new string('\n', 5));
        b.Reset();
        Assert.StartsWith("OLD", Text(old, 0));
        Assert.Equal(CrtCellAttributes.Blink, old[0, 0].Attributes);
        Assert.Equal(1L, old.Revision);
        Assert.StartsWith("OLD", Text(history, 0));
        Assert.Equal(2L, history.Revision);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void InvalidOffsetRejectsWithoutMutation(int offset)
    {
        var b = new CrtTerminalBuffer();
        Assert.Throws<ArgumentOutOfRangeException>(() => b.GetViewportSnapshot(offset));
        Assert.Equal(0L, b.Revision);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(80, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 30)]
    public void SnapshotIndexerChecksBothCoordinates(int col, int row)
    {
        var s = new CrtTerminalBuffer().GetViewportSnapshot();
        Assert.Throws<ArgumentOutOfRangeException>(() => { _ = s[col, row]; });
    }

    [Fact]
    public void NoOpsDoNotAdvanceRevisionOrNotify()
    {
        var b = new CrtTerminalBuffer(0);
        int events = 0;
        b.Changed += (_, _) => events++;
        b.Write(""); b.Write("\r"); b.MoveCursor(0, 0); b.Clear(); b.Reset(); b.ScrollbackCapacity = 0;
        Assert.Equal(0, events);
        b.Write("A\r");
        b.Write("A\r");
        b.Write("B\rA\r"); // net state identical, including cursor
        Assert.Equal(1, events);
        Assert.Equal(1L, b.Revision);
        b.Clear(); b.Clear();
        Assert.Equal(2, events);
    }

    [Fact]
    public void NotificationsArePostCommitAndReportScrollEvenWhenHistoryFull()
    {
        var b = new CrtTerminalBuffer(1);
        b.MoveCursor(0, 29);
        var observed = new List<CrtBufferChangedEventArgs>();
        b.Changed += (sender, args) =>
        {
            Assert.Same(b, sender);
            Assert.Equal(b.Revision, args.Revision);
            Assert.Equal(b.HistoryCount, args.HistoryCount);
            Assert.Equal(b.Revision, b.GetViewportSnapshot().Revision);
            observed.Add(args);
        };
        b.Write("\n\n");
        b.Write("\n");
        b.ScrollbackCapacity = 0;
        Assert.Collection(observed,
            args => Assert.Equal(2, args.RowsScrolled),
            args => Assert.Equal(1, args.RowsScrolled),
            args => Assert.Equal(0, args.RowsScrolled));
        Assert.Equal(0, observed[0].PreviousHistoryCount);
        Assert.Equal(1, observed[0].HistoryCount);
        Assert.Equal(1, observed[1].PreviousHistoryCount);
        Assert.Equal(1, observed[1].HistoryCount);
        Assert.Equal(0, observed[2].HistoryCount);
    }

    [Fact]
    public void BottomRightWrapScrollsOnlyOnNextPrintable()
    {
        var b = new CrtTerminalBuffer(2);
        b.WriteLine("FIRST");
        b.MoveCursor(79, 29);
        b.Write("X", CrtCellAttributes.Intense);
        Assert.Equal(0, b.HistoryCount);
        Assert.True(b.WrapPending);
        b.Write("Y");
        Assert.Equal(1, b.HistoryCount);
        Assert.StartsWith("FIRST", Text(b.GetHistorySnapshot(), 0));
        var s = b.GetViewportSnapshot();
        Assert.Equal(new CrtCell('X', CrtCellAttributes.Intense), s[79, 28]);
        Assert.Equal('Y', s[0, 29].Character);
        Assert.Equal(1, b.CursorColumn);
        Assert.False(b.WrapPending);
    }

    [Fact]
    public void OffsetCanAnchorUntilEvictionWithoutChangingBuffer()
    {
        var b = new CrtTerminalBuffer(3);
        for (int i = 0; i < 33; i++) b.WriteLine(i.ToString("D2", System.Globalization.CultureInfo.InvariantCulture));
        int offset = 1;
        var before = b.GetViewportSnapshot(offset);
        b.Changed += (_, args) => offset = Math.Min(args.HistoryCount, offset + args.RowsScrolled);
        b.WriteLine("33");
        var after = b.GetViewportSnapshot(offset);
        Assert.Equal(2, offset);
        for (int r = 0; r < 30; r++) Assert.Equal(Text(before, r), Text(after, r));
        b.Write("\n\n\n");
        Assert.Equal(3, offset);
        long revision = b.Revision;
        _ = b.GetViewportSnapshot(offset);
        Assert.Equal(revision, b.Revision);
        Assert.Equal(29, b.CursorRow);
    }

    [Fact]
    public void EmptyHistoryAtZeroCapacityAndIdenticalBlankScrollIsNoOp()
    {
        var b = new CrtTerminalBuffer(0);
        b.MoveCursor(0, 29);
        long revision = b.Revision;
        int events = 0;
        b.Changed += (_, _) => events++;
        b.Write("\n");
        Assert.Equal(revision, b.Revision);
        Assert.Equal(0, events);
        Assert.Equal(0, b.HistoryCount);
    }

    [Fact]
    public void ReentrantWriteCommitsIndependentlyAndRetainsBothWrites()
    {
        var b = new CrtTerminalBuffer();
        var revisions = new List<long>();
        b.Changed += (_, args) =>
        {
            revisions.Add(args.Revision);
            Assert.Equal(args.Revision, b.GetViewportSnapshot().Revision);
            if (args.Revision == 1) b.Write("B");
        };
        b.Write("A");
        Assert.Equal(new long[] { 1, 2 }, revisions);
        Assert.StartsWith("AB", Text(b.GetViewportSnapshot(), 0));
        Assert.Equal(2L, b.Revision);
    }
}
