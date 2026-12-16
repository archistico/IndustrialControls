using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M14B2KeySwitchTests
{
    private static readonly KeySwitchConfiguration Three = new([new("LOCAL", true), new("MAINT", false), new("REMOTE", false)]);
    private static KeySwitchObservation Good(int index = 0) => new(index, SignalQuality.Good, KeyPresence.Inserted, SignalQuality.Good);

    [Fact]
    public Task DefaultDeniedAndDetachedWithoutSubscriptions() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var command = new RequestCommand();
        var control = new KeySwitch { Width = 340, RequestCommand = command };
        Assert.False(control.IsAuthorized); Assert.Equal(0, control.AllowedPositionsMask);
        Assert.Equal(KeySwitchObservation.Empty, control.Observation); Assert.Equal(0, command.Subscribers);
        host.Children.Add(control); Layout(window);
        Assert.Equal(1, command.Subscribers); Assert.False(control.CanRemoveKey); Assert.Equal(0, control.AvailablePositionsMask);
        Assert.Equal("NO DATA", control.StatusText); Assert.False(Remove(control).IsEnabled);
        host.Children.Remove(control); Assert.Equal(0, command.Subscribers); Assert.Empty(command.Requests);
    }, width: 650, height: 600);

    [Theory]
    [InlineData("PART_Middle", 1)] [InlineData("PART_Right", 2)]
    public Task ExplicitDestinationSendsOneRequestWithoutFeedbackMutation(string part, int target) => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var point = Center(Part<TextBlock>(control, part), window);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Empty(command.Requests);
        window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        var request = Assert.Single(command.Requests);
        Assert.Equal(KeySwitchRequestKind.SelectPosition, request.Kind); Assert.Equal(0, request.ObservedPosition);
        Assert.Equal((int?)target, request.Destination); Assert.Same(control.Configuration, request.Configuration);
        Assert.Same(control.RequestContext, request.Context);
        Assert.Equal(Good(), control.Observation); Assert.Equal("LOCAL", control.SelectedLabel);
        Assert.Equal((double?)-60, Dial(control).ObservedAngle);
        control.Observation = Good(target); Layout(window);
        Assert.Equal(Three.Positions[target].Label, control.SelectedLabel);
        Assert.Equal((double?)KeySwitchDial.Angle(3, target), Dial(control).ObservedAngle);
    }, width: 650, height: 600);

    [Fact]
    public Task DetentHitUsesObservedGeometry() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var dial = Dial(control);
        var angle = Math.PI / 3;
        var point = dial.TranslatePoint(new Point(dial.Bounds.Width / 2 + 63 * Math.Sin(angle), 76 - 63 * Math.Cos(angle)), window)!.Value;
        Click(window, point);
        Assert.Equal((int?)2, Assert.Single(command.Requests).Destination);
        Assert.Equal((double?)-60, dial.ObservedAngle);
    }, width: 650, height: 600);

    [Fact]
    public Task RemovalRequestIsSeparateAndDoesNotExtractLocally() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        Click(window, Center(Remove(control), window));
        var request = Assert.Single(command.Requests);
        Assert.Equal(KeySwitchRequestKind.RemoveKey, request.Kind); Assert.Null(request.Destination);
        Assert.Equal(KeyPresence.Inserted, control.Observation.Presence); Assert.Equal(KeyPresence.Inserted, Dial(control).ObservedPresence);
        control.Observation = Good() with { Presence = KeyPresence.Absent }; Layout(window);
        Assert.Equal("KEY OUT", control.StatusText); Assert.False(control.CanRemoveKey); Assert.Equal(0, control.AvailablePositionsMask);
        Assert.Equal(KeyPresence.Absent, Dial(control).ObservedPresence);
        Click(window, Center(Part<TextBlock>(control, "PART_Right"), window)); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Theory]
    [InlineData("authorization")] [InlineData("interlock")] [InlineData("mask")] [InlineData("observation")]
    [InlineData("configuration")] [InlineData("context")] [InlineData("command")] [InlineData("notify")]
    [InlineData("hide")] [InlineData("disable")] [InlineData("refresh")]
    public Task HostChangeInvalidatesPressedTargetEvenIfRestored(string change) => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var point = Center(Part<TextBlock>(control, "PART_Right"), window);
        window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
        switch (change)
        {
            case "authorization": control.IsAuthorized = false; control.IsAuthorized = true; break;
            case "interlock": control.IsInterlocked = true; control.IsInterlocked = false; break;
            case "mask": control.AllowedPositionsMask = 0; control.AllowedPositionsMask = 7; break;
            case "observation": control.Observation = Good(1); control.Observation = Good(); break;
            case "configuration": control.Configuration = KeySwitchConfiguration.Default; control.Configuration = Three; break;
            case "context": control.RequestContext = new object(); break;
            case "command": control.RequestCommand = new RequestCommand(); Assert.Equal(0, command.Subscribers); control.RequestCommand = command; break;
            case "notify": command.Notify(); break;
            case "hide": host.IsVisible = false; host.IsVisible = true; break;
            case "disable": host.IsEnabled = false; host.IsEnabled = true; break;
            case "refresh": control.RefreshRequestAvailability(); break;
        }
        Layout(window); window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
        Assert.Empty(command.Requests);
        Click(window, Center(Part<TextBlock>(control, "PART_Right"), window)); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Fact]
    public Task DifferentReleaseAndCaptureLossDoNotDispatch() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var right = Center(Part<TextBlock>(control, "PART_Right"), window);
        var middle = Center(Part<TextBlock>(control, "PART_Middle"), window);
        window.MouseDown(right, MouseButton.Left, RawInputModifiers.None);
        window.MouseUp(middle, MouseButton.Left, RawInputModifiers.None);
        Assert.Empty(command.Requests);
        IPointer? pointer = null;
        window.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, RoutingStrategies.Tunnel);
        window.MouseDown(right, MouseButton.Left, RawInputModifiers.None); Assert.NotNull(pointer);
        pointer!.Capture(null); window.MouseUp(right, MouseButton.Left, RawInputModifiers.None); Assert.Empty(command.Requests);
        Click(window, right); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Fact]
    public Task ArrowRepeatNoWrapNoSkipAndWheelIsPassive() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host); Assert.True(control.Focus());
        Tap(window, PhysicalKey.ArrowLeft); Assert.Empty(command.Requests);
        control.AllowedPositionsMask = 4; Tap(window, PhysicalKey.ArrowRight); Assert.Empty(command.Requests);
        control.AllowedPositionsMask = 7;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None); Assert.Empty(command.Requests);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.Equal((int?)1, Assert.Single(command.Requests).Destination); Assert.Equal(Good(), control.Observation);
        control.Observation = Good(2); Tap(window, PhysicalKey.ArrowRight); Assert.Single(command.Requests);
        window.MouseWheel(Center(Dial(control), window), new Vector(0, 1), RawInputModifiers.None); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Fact]
    public Task HeldKeyInvalidatedUntilReleaseAndEscapeCancels() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host); Assert.True(control.Focus());
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        control.IsAuthorized = false; control.IsAuthorized = true;
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None); Assert.Empty(command.Requests);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None); Tap(window, PhysicalKey.Escape);
        window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None); Assert.Empty(command.Requests);
        Tap(window, PhysicalKey.ArrowRight); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Fact]
    public Task RemovalKeyboardDistinctAndFocusOutsideCancels() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var outside = new Button { Content = "Outside" }; host.Children.Add(outside); Layout(window);
        Assert.True(control.Focus()); Tap(window, PhysicalKey.Space); Assert.Empty(command.Requests);
        window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
        Assert.True(outside.Focus()); window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None); Assert.Empty(command.Requests);
        Assert.True(Remove(control).Focus());
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
        window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
        Assert.Equal(KeySwitchRequestKind.RemoveKey, Assert.Single(command.Requests).Kind);
    }, width: 650, height: 700);

    [Fact]
    public Task DetachAndTemplateReplacementDisownOldRemoval() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host); var old = Remove(control);
        host.Children.Remove(control); Assert.Equal(0, command.Subscribers);
        old.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Assert.Empty(command.Requests);
        host.Children.Add(control); Layout(window); Assert.Equal(1, command.Subscribers);
        old = Remove(control);
        control.Template = new FuncControlTemplate<KeySwitch>((_, _) => new Border()); Layout(window);
        Assert.Equal("UNAVAILABLE", control.StatusText); Assert.False(control.CanRemoveKey);
        old.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Assert.Empty(command.Requests);
        control.ClearValue(TemplatedControl.TemplateProperty); Layout(window);
        Assert.Equal("READY", control.StatusText); Click(window, Center(Remove(control), window)); Assert.Single(command.Requests);
    }, width: 650, height: 600);

    [Fact]
    public Task RevocationDuringFinalCanExecutePreventsDispatch() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var right = Center(Part<TextBlock>(control, "PART_Right"), window);
        window.MouseDown(right, MouseButton.Left, RawInputModifiers.None);
        command.Query = _ => { control.IsAuthorized = false; return true; };
        window.MouseUp(right, MouseButton.Left, RawInputModifiers.None);
        Assert.Empty(command.Requests); Assert.Equal("NO AUTH", control.StatusText);
    }, width: 650, height: 600);

    [Fact]
    public Task ReentrantRemovalAndThrowCannotRepeatTheRequest() => InWindow((window, host) =>
    {
        var (control, command) = Create(window, host);
        var face = Part<KeySwitchFace>(control, "PART_Face");
        var error = new InvalidOperationException("host failure");
        command.OnExecute = _ => { control.InvokeRemove(face); throw error; };
        Assert.Same(error, Assert.Throws<InvalidOperationException>(() => control.InvokeRemove(face)));
        Assert.Single(command.Requests); Assert.False(control.CanRemoveKey); Assert.Equal(Good(), control.Observation);
        command.OnExecute = null; command.Notify(); Assert.True(control.CanRemoveKey);
        control.InvokeRemove(face); Assert.Equal(2, command.Requests.Count);
    }, width: 650, height: 600);

    [Fact]
    public Task MetadataAndReadoutReflectHostNotRequest() => InWindow((window, host) =>
    {
        var (control, _) = Create(window, host);
        Assert.Equal("MODE SELECT", AutomationProperties.GetName(control));
        Assert.Equal("MODE SELECT — REMOVE KEY", AutomationProperties.GetName(Remove(control)));
        Assert.Equal("LOCAL; READY", AutomationProperties.GetHelpText(control));
        AutomationProperties.SetName(control, "Host name"); control.IsInterlocked = true; control.InterlockReason = "Host veto";
        Assert.Equal("Host name", AutomationProperties.GetName(control)); Assert.Equal("LOCAL; BLOCKED; Host veto", AutomationProperties.GetHelpText(control));
        Assert.Equal("BLOCKED", Part<LedMatrixDial>(control, "PART_Status").Text);
        Assert.Equal("LOCAL", Part<LedMatrixDial>(control, "PART_Position").Text); Assert.Equal((double?)-60, Dial(control).ObservedAngle);
    }, width: 650, height: 600);

    private static (KeySwitch Control, RequestCommand Command) Create(Window window, StackPanel host)
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var command = new RequestCommand();
        var control = new KeySwitch { Width = 340, Title = "MODE SELECT", Configuration = Three, Observation = Good(),
            RequestCommand = command, RequestContext = new object(), IsAuthorized = true, AllowedPositionsMask = 7, IsKeyRemovalAuthorized = true };
        host.Children.Add(control); Layout(window);
        Assert.Equal("READY", control.StatusText); Assert.True(control.CanRemoveKey); Assert.Equal(6, control.AvailablePositionsMask);
        return (control, command);
    }
    private static void Layout(Window window) { window.UpdateLayout(); window.UpdateLayout(); }
    private static Point Center(Control control, Window window) => control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
    private static void Click(Window window, Point point) { window.MouseDown(point, MouseButton.Left, RawInputModifiers.None); window.MouseUp(point, MouseButton.Left, RawInputModifiers.None); Layout(window); }
    private static void Tap(Window window, PhysicalKey key) { window.KeyPressQwerty(key, RawInputModifiers.None); window.KeyReleaseQwerty(key, RawInputModifiers.None); }
    private static Button Remove(KeySwitch control) => Part<Button>(control, "PART_Remove");
    private static KeySwitchDial Dial(KeySwitch control) => Part<KeySwitchDial>(control, "PART_Dial");
    private static T Part<T>(Control parent, string name) where T : Control => Assert.Single(parent.GetVisualDescendants().OfType<T>(), p => p.Name == name);
    private sealed class RequestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        internal int Subscribers => CanExecuteChanged?.GetInvocationList().Length ?? 0;
        internal List<KeySwitchRequest> Requests { get; } = [];
        internal Func<KeySwitchRequest, bool>? Query;
        internal Action<KeySwitchRequest>? OnExecute;
        public bool CanExecute(object? parameter) => parameter is KeySwitchRequest request && (Query?.Invoke(request) ?? true);
        public void Execute(object? parameter) { var request = (KeySwitchRequest)parameter!; Requests.Add(request); OnExecute?.Invoke(request); }
        internal void Notify() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
