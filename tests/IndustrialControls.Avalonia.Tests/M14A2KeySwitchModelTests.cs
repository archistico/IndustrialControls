using System.Globalization;
using System.Windows.Input;
using IndustrialControls.Avalonia.Controls;

namespace IndustrialControls.Avalonia.Tests;

public sealed class M14A2KeySwitchModelTests
{
    [Fact]
    public void DefaultIsUnobservedAndDenied()
    {
        var model = new KeySwitchModel();
        model.RefreshAvailability();
        Assert.Equal(KeySwitchObservation.Empty, model.Observation);
        Assert.Null(model.ConfirmedPosition); Assert.Null(model.SelectedLabel);
        Assert.Equal(KeySwitchStatus.NoData, model.Status);
        Assert.False(model.KeyConfirmedInserted); Assert.False(model.CanRemoveKey);
        Assert.Equal(0, model.AvailablePositionsMask);
        Assert.False(model.TryRequest(KeySwitchRequestKind.SelectPosition, 1, model.Revision));
        Assert.False(model.TryRequest(KeySwitchRequestKind.RemoveKey, null, model.Revision));
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(4)]
    public void RejectsUnsupportedNumberOfPositions(int count) => Assert.Throws<ArgumentException>(() =>
        new KeySwitchConfiguration(Enumerable.Range(0, count).Select(i => new KeySwitchPosition("P" + i, false))));

    [Theory]
    [InlineData("")] [InlineData("  ")] [InlineData("LOCAL")] [InlineData(" local ")]
    public void RejectsBlankAndAmbiguousLabels(string label) => Assert.Throws<ArgumentException>(() =>
        new KeySwitchConfiguration([new("LOCAL", true), new(label, false)]));

    [Fact]
    public void ConfigurationCopiesInputAndDoesNotExposeMutableStorage()
    {
        var source = new[] { new KeySwitchPosition("LOCAL", true), new KeySwitchPosition("REMOTE", false) };
        var configuration = new KeySwitchConfiguration(source);
        source[0] = new("CHANGED", false);
        Assert.Equal("LOCAL", configuration.Positions[0].Label);
        Assert.True(configuration.Positions[0].Removable);
        Assert.Throws<NotSupportedException>(() => ((IList<KeySwitchPosition>)configuration.Positions)[0] = source[0]);
        Assert.Throws<ArgumentException>(() => new KeySwitchConfiguration([source[0], null!]));
        Assert.Throws<ArgumentNullException>(() => new KeySwitchConfiguration(null!));
        Assert.Equal(3, configuration.PositionMask);
    }

    [Theory]
    [InlineData("attached", "Unavailable")] [InlineData("visible", "Unavailable")]
    [InlineData("enabled", "Unavailable")] [InlineData("authorization", "NoAuthorization")]
    [InlineData("interlock", "Blocked")] [InlineData("command", "Unavailable")]
    [InlineData("configuration", "InvalidConfiguration")]
    public void EachHostGateDeniesWithoutQueryingHost(string gate, string expected)
    {
        var (model, command, context) = Create();
        model.UpdateContext(gate switch
        {
            "attached" => context with { Attached = false }, "visible" => context with { Visible = false },
            "enabled" => context with { Enabled = false }, "authorization" => context with { Authorized = false },
            "interlock" => context with { Interlocked = true }, "command" => context with { Command = null },
            _ => context with { Configuration = null }
        });
        command.Queries = 0;
        model.RefreshAvailability(); Assert.Equal(expected, model.Status.ToString());
        AssertDenied(model, command); Assert.Equal(0, command.Queries);
        Assert.Equal(context.Observation, model.Observation);
    }

    [Theory]
    [InlineData(null, 0, 2, 0, "NoData")]
    [InlineData(-1, 0, 2, 0, "NoData")]
    [InlineData(3, 0, 2, 0, "NoData")]
    [InlineData(0, 1, 2, 0, "BadSignal")]
    [InlineData(0, 2, 2, 0, "BadSignal")]
    [InlineData(0, 3, 2, 0, "NoData")]
    [InlineData(0, 99, 2, 0, "BadSignal")]
    [InlineData(0, 0, 0, 0, "KeyUnknown")]
    [InlineData(0, 0, 1, 0, "KeyOut")]
    [InlineData(0, 0, 2, 1, "KeyUnknown")]
    [InlineData(0, 0, 2, 2, "KeyUnknown")]
    [InlineData(0, 0, 2, 3, "KeyUnknown")]
    [InlineData(0, 0, 2, 99, "KeyUnknown")]
    [InlineData(0, 0, 99, 0, "KeyUnknown")]
    public void RawObservationAndIndependentQualitiesArePreserved(int? index, int positionQuality, int presence, int keyQuality, string status)
    {
        var (model, command, context) = Create();
        var observation = new KeySwitchObservation(index, (SignalQuality)positionQuality, (KeyPresence)presence, (SignalQuality)keyQuality);
        model.UpdateContext(context with { Observation = observation });
        command.Queries = 0;
        model.RefreshAvailability();
        Assert.Equal(observation, model.Observation); Assert.Equal(status, model.Status.ToString());
        Assert.Equal(positionQuality == 0 && index == 0 ? (int?)0 : null, model.ConfirmedPosition);
        Assert.Equal(positionQuality == 0 && index == 0 ? "LOCAL" : null, model.SelectedLabel);
        Assert.Equal(keyQuality == 0 && presence == 2, model.KeyConfirmedInserted);
        AssertDenied(model, command); Assert.Equal(0, command.Queries);
    }

    [Fact]
    public void AvailabilityIsPerDestinationAndDoesNotIncludeCurrentOrForeignBits()
    {
        var (model, command, context) = Create();
        command.Query = r => r.Destination != 1;
        model.UpdateContext(context with { AllowedPositionsMask = int.MaxValue });
        model.RefreshAvailability();
        Assert.Equal(4, model.AvailablePositionsMask);
        Assert.False(model.CanSelect(-1)); Assert.False(model.CanSelect(0)); Assert.False(model.CanSelect(1));
        Assert.True(model.CanSelect(2)); Assert.False(model.CanSelect(32)); Assert.True(model.CanRemoveKey);
        Assert.Throws<ArgumentOutOfRangeException>(() => model.UpdateContext(context with { AllowedPositionsMask = -1 }));
        Assert.Equal(4, model.AvailablePositionsMask);
    }

    [Theory]
    [InlineData(0, true, true)] [InlineData(0, false, false)] [InlineData(1, true, false)] [InlineData(2, true, false)]
    public void RemovalRequiresDeclaredPositionAndSeparateAuthorization(int index, bool authorized, bool expected)
    {
        var (model, command, context) = Create();
        var observation = context.Observation with { Position = index };
        model.UpdateContext(context with { Observation = observation, RemovalAuthorized = authorized, AllowedPositionsMask = 0 });
        model.RefreshAvailability();
        Assert.Equal(expected, model.CanRemoveKey);
        Assert.Equal(expected, model.TryRequest(KeySwitchRequestKind.RemoveKey, null, model.Revision));
        Assert.Equal(expected ? 1 : 0, command.Invocations);
        Assert.Equal(observation, model.Observation);
        if (expected)
        {
            var request = Assert.IsType<KeySwitchRequest>(command.Last);
            Assert.Equal(KeySwitchRequestKind.RemoveKey, request.Kind); Assert.Null(request.Destination);
            Assert.Equal(index, request.ObservedPosition); Assert.Same(context.Configuration, request.Configuration);
        }
    }

    [Fact]
    public void ExplicitSelectionSendsSnapshotOnceWithoutMovingKey()
    {
        var (model, command, context) = Create();
        var token = model.Revision;
        Assert.True(model.TryRequest(KeySwitchRequestKind.SelectPosition, 2, token));
        Assert.False(model.TryRequest(KeySwitchRequestKind.SelectPosition, 2, token));
        Assert.Equal(1, command.Invocations); Assert.Equal(context.Observation, model.Observation);
        Assert.Equal("LOCAL", model.SelectedLabel);
        var request = Assert.IsType<KeySwitchRequest>(command.Last);
        Assert.Equal(KeySwitchRequestKind.SelectPosition, request.Kind); Assert.Equal(0, request.ObservedPosition);
        Assert.Equal(2, request.Destination); Assert.Same(context.Configuration, request.Configuration);
        Assert.Same(context.RequestContext, request.Context);
        model.UpdateContext(context with { Observation = context.Observation with { Position = 2 } });
        Assert.Equal("REMOTE", model.SelectedLabel);
    }

    [Fact]
    public void NoWrapNoSkipAndNoRequestsForInvalidTargets()
    {
        var (model, command, context) = Create();
        model.UpdateContext(context with { AllowedPositionsMask = 4 });
        model.RefreshAvailability();
        Assert.False(model.TryAdjacent(-1, model.Revision)); Assert.False(model.TryAdjacent(1, model.Revision));
        Assert.False(model.TryAdjacent(2, model.Revision));
        foreach (var target in new int?[] { null, -1, 0, 1, 3, 32 })
            Assert.False(model.TryRequest(KeySwitchRequestKind.SelectPosition, target, model.Revision));
        Assert.False(model.TryRequest(KeySwitchRequestKind.RemoveKey, 0, model.Revision));
        Assert.False(model.TryRequest((KeySwitchRequestKind)99, null, model.Revision));
        Assert.Equal(0, command.Invocations);
        Assert.True(model.TryRequest(KeySwitchRequestKind.SelectPosition, 2, model.Revision));
        Assert.Equal(1, command.Invocations);
    }

    [Fact]
    public void TwoPositionsUseActualBoundsAndAdjacentRequest()
    {
        var (model, command, context) = Create();
        model.UpdateContext(context with { Configuration = KeySwitchConfiguration.Default });
        model.RefreshAvailability();
        Assert.Equal(2, model.AvailablePositionsMask);
        Assert.True(model.TryAdjacent(1, model.Revision)); Assert.Equal(1, command.Last!.Destination);
        model.UpdateContext(context with { Configuration = KeySwitchConfiguration.Default, Observation = context.Observation with { Position = 1 } });
        Assert.False(model.TryAdjacent(1, model.Revision)); Assert.True(model.TryAdjacent(-1, model.Revision));
        Assert.Equal(0, command.Last!.Destination);
    }

    [Theory]
    [InlineData("observation")] [InlineData("configuration")] [InlineData("mask")]
    [InlineData("authorization")] [InlineData("removal")] [InlineData("command")]
    [InlineData("context")] [InlineData("title")] [InlineData("explicit")] [InlineData("availability")]
    public void ContextChangesInvalidateAnOldGesture(string change)
    {
        var (model, command, context) = Create();
        var revision = model.Revision;
        if (change == "explicit") model.UpdateContext(context, identityChanged: true);
        else if (change == "availability") model.RefreshAvailability();
        else model.UpdateContext(change switch
        {
            "observation" => context with { Observation = context.Observation with { Position = 1 } },
            "configuration" => context with { Configuration = KeySwitchConfiguration.Default },
            "mask" => context with { AllowedPositionsMask = 2 }, "authorization" => context with { Authorized = false },
            "removal" => context with { RemovalAuthorized = false }, "command" => context with { Command = new Command() },
            "context" => context with { RequestContext = new object() }, _ => context with { Title = "NEW" }
        });
        Assert.NotEqual(revision, model.Revision);
        Assert.False(model.TryRequest(KeySwitchRequestKind.SelectPosition, 1, revision)); Assert.Equal(0, command.Invocations);
    }

    [Fact]
    public void UnchangedContextDoesNotInvalidateGestureButExplicitCancelDoes()
    {
        var (model, command, context) = Create();
        var revision = model.Revision; model.UpdateContext(context); Assert.Equal(revision, model.Revision);
        model.Invalidate(); Assert.False(model.TryAdjacent(1, revision)); Assert.Equal(0, command.Invocations);
    }

    [Fact]
    public void RechecksHostEvenIfCachedPermissionWasTrue()
    {
        var (model, command, _) = Create(); Assert.True(model.CanSelect(1));
        command.Query = _ => false;
        Assert.False(model.TryAdjacent(1, model.Revision)); Assert.Equal(0, command.Invocations);
        model.RefreshAvailability(); Assert.Equal(KeySwitchStatus.Unavailable, model.Status);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void RevocationDuringCanExecuteRejectsRequestAndPartialAvailability(bool refresh)
    {
        var (model, command, context) = Create();
        command.Query = _ => { model.UpdateContext(context with { Authorized = false }); return true; };
        if (refresh) model.RefreshAvailability();
        else Assert.False(model.TryAdjacent(1, model.Revision));
        Assert.Equal(0, command.Invocations); Assert.Equal(0, model.AvailablePositionsMask);
        Assert.False(model.CanRemoveKey); Assert.Equal(KeySwitchStatus.NoAuthorization, model.Status);
    }

    [Fact]
    public void ReentrantRefreshInvalidatesQueryWithoutRecursion()
    {
        var (model, command, _) = Create();
        command.Query = _ => { model.RefreshAvailability(); return true; };
        model.RefreshAvailability(); Assert.Equal(0, model.AvailablePositionsMask); Assert.False(model.CanRemoveKey);
        Assert.False(model.TryAdjacent(1, model.Revision)); Assert.Equal(0, command.Invocations);
    }

    [Fact]
    public void ReentrantRequestsAreRejectedDuringQueryAndExecute()
    {
        var (model, command, _) = Create();
        command.Query = _ => { Assert.False(model.TryAdjacent(1, model.Revision)); return true; };
        command.OnExecute = _ => Assert.False(model.TryAdjacent(1, model.Revision));
        Assert.True(model.TryAdjacent(1, model.Revision)); Assert.Equal(1, command.Invocations);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void HostExceptionsPropagateAndConsumeGesture(bool execute)
    {
        var (model, command, _) = Create(); var revision = model.Revision;
        var exception = new InvalidOperationException("host");
        if (execute) command.OnExecute = _ => throw exception; else command.Query = _ => throw exception;
        Assert.Same(exception, Assert.Throws<InvalidOperationException>(() => model.TryAdjacent(1, revision)));
        Assert.False(model.TryAdjacent(1, revision)); Assert.Equal(execute ? 1 : 0, command.Invocations);
        command.Query = null; command.OnExecute = null;
        model.RefreshAvailability(); Assert.True(model.TryAdjacent(1, model.Revision));
    }

    [Fact]
    public void AvailabilityExceptionLeavesNoPartialPermission()
    {
        var (model, command, _) = Create();
        command.Query = r => r.Destination == 2 ? throw new InvalidOperationException() : true;
        Assert.Throws<InvalidOperationException>(model.RefreshAvailability);
        Assert.Equal(0, model.AvailablePositionsMask); Assert.False(model.CanRemoveKey);
    }

    [Fact]
    public void HostCanUpdateObservationDuringExecutionWithoutLocalOverwrite()
    {
        var (model, command, context) = Create();
        command.OnExecute = _ => model.UpdateContext(context with { Observation = context.Observation with { Presence = KeyPresence.Absent } });
        Assert.True(model.TryRequest(KeySwitchRequestKind.RemoveKey, null, model.Revision));
        Assert.Equal(KeyPresence.Absent, model.Observation.Presence); Assert.Equal(KeySwitchStatus.KeyOut, model.Status);
        Assert.False(model.CanRemoveKey);
    }

    [Fact]
    public void StandardCaptionsFitElevenCellsAndFallbackToNeutral()
    {
        string[] labels = ["READY", "BLOCKED", "NO AUTH", "KEY OUT", "KEY UNKNOWN", "NO DATA", "BAD SIGNAL", "INVALID CFG", "UNAVAILABLE"];
        var states = Enum.GetValues<KeySwitchStatus>(); Assert.Equal(labels.Length, states.Length);
        for (var i = 0; i < states.Length; i++)
        {
            Assert.Equal(labels[i], ReadoutStrings.KeySwitch(states[i], CultureInfo.InvariantCulture));
            Assert.Equal(labels[i], ReadoutStrings.KeySwitch(states[i], CultureInfo.GetCultureInfo("it-IT")));
            Assert.True(StatusReadoutPresentation.Fits(labels[i], 11));
            var layout = LedMatrixLayout.CreateStandard(labels[i].Length, 1, 278.4, 30);
            Assert.Equal(labels[i].Length, layout.Cells); Assert.False(layout.IsTruncated);
        }
        Assert.Equal("UNAVAILABLE", ReadoutStrings.KeySwitch((KeySwitchStatus)99));
    }

    private static void AssertDenied(KeySwitchModel model, Command command)
    {
        Assert.False(model.CanRemoveKey); Assert.Equal(0, model.AvailablePositionsMask);
        Assert.False(model.TryRequest(KeySwitchRequestKind.SelectPosition, 1, model.Revision));
        Assert.False(model.TryRequest(KeySwitchRequestKind.RemoveKey, null, model.Revision)); Assert.Equal(0, command.Invocations);
    }

    private static (KeySwitchModel Model, Command Command, KeySwitchContext Context) Create()
    {
        var model = new KeySwitchModel(); var command = new Command();
        var configuration = new KeySwitchConfiguration([new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
        var context = new KeySwitchContext(configuration, new(0, SignalQuality.Good, KeyPresence.Inserted, SignalQuality.Good),
            true, true, true, true, false, 7, true, command, new object(), "MODE SELECT");
        model.UpdateContext(context); model.RefreshAvailability(); return (model, command, context);
    }

    private sealed class Command : ICommand
    {
        internal int Invocations, Queries;
        internal KeySwitchRequest? Last;
        internal Func<KeySwitchRequest, bool>? Query;
        internal Action<KeySwitchRequest>? OnExecute;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) { Queries++; return Query?.Invoke((KeySwitchRequest)parameter!) ?? true; }
        public void Execute(object? parameter) { Invocations++; var request = (KeySwitchRequest)parameter!; Last = request; OnExecute?.Invoke(request); }
    }
}
