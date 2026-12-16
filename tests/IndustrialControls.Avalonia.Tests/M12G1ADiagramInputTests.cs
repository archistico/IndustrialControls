using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Diagrams;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M12G1ADiagramInputTests
{
    // G1B: retain the G1A input coverage with corrected acceptance assertions.
    [Theory]
    [InlineData(false, 0, 1, 1)]
    [InlineData(true, 0, -1, 1 / 1.15)]
    [InlineData(false, 1, 0, 1)]
    [InlineData(true, 1, 0, 1)]
    public Task OnlyCtrlVerticalWheelZoomsAndConsumes(bool control, double dx, double dy, double expectedZoom) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, _) = Prepare(window, host);
            var local = new Point(90, 80);
            var anchor = diagram.ToDiagram(local);
            int parentEvents = 0;
            host.PointerWheelChanged += (_, _) => parentEvents++;
            window.MouseWheel(At(window, diagram, local), new Vector(dx, dy),
                control ? RawInputModifiers.Control : RawInputModifiers.None);
            Assert.Equal(expectedZoom, diagram.Zoom, 10);
            Assert.Equal(anchor.X, diagram.ToDiagram(local).X, 9);
            Assert.Equal(anchor.Y, diagram.ToDiagram(local).Y, 9);
            Assert.Equal(control && dy != 0 ? 0 : 1, parentEvents);
        });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public Task OneDipJitterDoesNotChangeGeometry(bool onNode) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            var start = At(window, diagram, onNode ? new Point(45, 40) : new Point(260, 170));
            window.MouseDown(start, MouseButton.Left, RawInputModifiers.None);
            var end = start + new Vector(1, 0);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(20d, node.X);
            Assert.Equal(default(Vector), diagram.PanOffset);
            Assert.Equal(onNode ? node.Id : null, diagram.SelectedElementId);
        });

    [Theory]
    [InlineData(0.5)]
    [InlineData(2.0)]
    public Task NodeDragUsesDiagramUnitsAndPreservesAcquiredState(double zoom) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            diagram.Zoom = zoom;
            var start = At(window, diagram, diagram.ToViewport(node.Bounds.Center));
            window.MouseDown(start, MouseButton.Left, RawInputModifiers.None);
            var end = start + new Vector(12, 8);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(20 + 12 / zoom, node.X, 9);
            Assert.Equal(20 + 8 / zoom, node.Y, 9);
            Assert.Equal(default(Vector), diagram.PanOffset);
            Assert.Equal("OLD VALUE", node.ValueText);
            Assert.Equal(DiagramAlarmSeverity.Warning, node.AlarmSeverity);
            Assert.False(node.IsAlarmAcknowledged);
            window.MouseMove(end + new Vector(10, 0), RawInputModifiers.None);
            Assert.Equal(20 + 12 / zoom, node.X, 9);
        });

    [Fact]
    public Task ClickSelectsWithoutInvokingOrEditing() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            int selections = 0, invocations = 0;
            diagram.SelectionChanged += (_, _) => selections++;
            diagram.ElementInvoked += (_, _) => invocations++;
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseUp(point, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(node.Id, diagram.SelectedElementId);
            Assert.Equal(1, selections);
            Assert.Equal(0, invocations);
            Assert.Equal(20d, node.X);
            Assert.Equal(20d, node.Y);
            Assert.Equal(default(Vector), diagram.PanOffset);
        });

    [Fact]
    public Task PassiveNodeDragDoesNotMoveNodeOrViewport() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host);
            var start = At(window, diagram, node.Bounds.Center);
            window.MouseDown(start, MouseButton.Left, RawInputModifiers.None);
            var end = start + new Vector(12, 8);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(node.Id, diagram.SelectedElementId);
            Assert.Equal(20d, node.X);
            Assert.Equal(20d, node.Y);
            Assert.Equal(default(Vector), diagram.PanOffset);
        });

    [Fact]
    public Task MiddleDragPansWithoutChangingSelectionOrNode() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            diagram.SelectElement(node.Id);
            var start = At(window, diagram, node.Bounds.Center);
            window.MouseDown(start, MouseButton.Middle, RawInputModifiers.None);
            var end = start + new Vector(16, 8);
            window.MouseMove(end, RawInputModifiers.MiddleMouseButton);
            window.MouseUp(end, MouseButton.Middle, RawInputModifiers.None);
            Assert.Equal(new Vector(16, 8), diagram.PanOffset);
            Assert.Equal(node.Id, diagram.SelectedElementId);
            Assert.Equal(20d, node.X);
            Assert.Equal(20d, node.Y);
        });

    [Fact]
    public Task TipRefreshesWhenModelChangesWithoutPointerMove() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host);
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseMove(point, RawInputModifiers.None);
            var before = Assert.IsType<string>(ToolTip.GetTip(diagram));
            Assert.Contains("OLD VALUE", before);
            Assert.Contains("UNACK", before);
            using (diagram.Document!.BeginUpdate())
            {
                node.ValueText = "NEW VALUE";
                node.IsAlarmAcknowledged = true;
            }
            var after = Assert.IsType<string>(ToolTip.GetTip(diagram));
            Assert.Contains("NEW VALUE", after);
            Assert.DoesNotContain("UNACK", after);
            Assert.Contains(" · ACK · ", after);
        });

    [Fact]
    public Task DocumentReplacementCancelsCapturedEdit() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, original) = Prepare(window, host, editing: true);
            var point = At(window, diagram, original.Bounds.Center);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            var replacement = new DiagramNode(original.Id) { X = 100, Y = 100 };
            var document = new DiagramDocument();
            document.Nodes.Add(replacement);
            diagram.Document = document;
            var end = point + new Vector(16, 8);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(20d, original.X);
            Assert.Equal(100d, replacement.X);
            Assert.Equal(100d, replacement.Y);
            Assert.Equal(default(Vector), diagram.PanOffset);
            Assert.Equal(replacement.Id, diagram.SelectedElementId);
        });

    [Fact]
    public Task MiddleButtonJitterDoesNotPan() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseDown(point, MouseButton.Middle, RawInputModifiers.None);
            window.MouseMove(point + new Vector(1, 0), RawInputModifiers.MiddleMouseButton);
            window.MouseUp(point + new Vector(1, 0), MouseButton.Middle, RawInputModifiers.None);
            Assert.Equal(default(Vector), diagram.PanOffset);
            Assert.Equal(20d, node.X);
        });

    [Fact]
    public Task StartedDragKeepsOriginalAnchorWhenReturningInsideThreshold() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseMove(point + new Vector(16, 0), RawInputModifiers.LeftMouseButton);
            Assert.Equal(36d, node.X);
            window.MouseMove(point + new Vector(1, 0), RawInputModifiers.LeftMouseButton);
            Assert.Equal(21d, node.X);
            window.MouseUp(point + new Vector(1, 0), MouseButton.Left, RawInputModifiers.None);
        });

    [Theory]
    [InlineData("remove")]
    [InlineData("hide")]
    [InlineData("replace")]
    [InlineData("pan")]
    [InlineData("exit")]
    [InlineData("detach")]
    public Task HoverTipDoesNotSurviveInvalidation(string operation) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host);
            window.MouseMove(At(window, diagram, node.Bounds.Center), RawInputModifiers.None);
            Assert.Contains("OLD VALUE", Assert.IsType<string>(ToolTip.GetTip(diagram)));
            switch (operation)
            {
                case "remove": diagram.Document!.Nodes.Remove(node); break;
                case "hide": node.IsVisible = false; break;
                case "replace": diagram.Document = new DiagramDocument(); break;
                case "pan": diagram.PanOffset = new Vector(150, 0); break;
                case "exit": window.MouseMove(new Point(0, 0), RawInputModifiers.None); break;
                case "detach": host.Children.Remove(diagram); break;
            }
            Assert.Null(ToolTip.GetTip(diagram));
        });

    [Theory]
    [InlineData("remove")]
    [InlineData("replace")]
    [InlineData("hide")]
    [InlineData("editing")]
    [InlineData("zoom")]
    [InlineData("ancestor-disable")]
    [InlineData("ancestor-hide")]
    [InlineData("detach")]
    public Task InvalidatedDragDoesNotMoveOriginalOrReplacement(string operation) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            var point = At(window, diagram, node.Bounds.Center);
            IPointer? pointer = null;
            window.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, RoutingStrategies.Tunnel);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseMove(point + new Vector(16, 0), RawInputModifiers.LeftMouseButton);
            Assert.Equal(36d, node.X);
            var captured = Assert.IsAssignableFrom<IPointer>(pointer);
            Assert.Same(diagram, captured.Captured);
            var replacement = new DiagramNode(node.Id) { X = 100, Y = 100 };
            switch (operation)
            {
                case "remove": diagram.Document!.Nodes.Remove(node); break;
                case "replace": diagram.Document!.Nodes[0] = replacement; break;
                case "hide": node.IsVisible = false; break;
                case "editing": diagram.IsEditingEnabled = false; break;
                case "zoom": diagram.Zoom = 2; break;
                case "ancestor-disable": host.IsEnabled = false; break;
                case "ancestor-hide": host.IsVisible = false; break;
                case "detach": host.Children.Remove(diagram); break;
            }
            Dispatcher.UIThread.RunJobs();
            Assert.NotSame(diagram, captured.Captured);
            if (operation is "remove" or "hide") Assert.Null(diagram.SelectedElementId);
            if (operation == "replace") Assert.Equal(replacement.Id, diagram.SelectedElementId);
            var end = point + new Vector(32, 8);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(36d, node.X);
            Assert.Equal(20d, node.Y);
            Assert.Equal(100d, replacement.X);
            Assert.Equal(100d, replacement.Y);
            Assert.Equal(default(Vector), diagram.PanOffset);
        });

    [Fact]
    public Task CaptureTransferDoesNotReleaseNewOwner() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            IPointer? pointer = null;
            window.AddHandler(InputElement.PointerPressedEvent, (_, e) => pointer = e.Pointer, RoutingStrategies.Tunnel);
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            var captured = Assert.IsAssignableFrom<IPointer>(pointer);
            Assert.Same(diagram, captured.Captured);
            captured.Capture(host);
            Assert.Same(host, captured.Captured);
            window.MouseMove(point + new Vector(16, 0), RawInputModifiers.LeftMouseButton);
            Assert.Equal(20d, node.X);
            window.MouseUp(point + new Vector(16, 0), MouseButton.Left, RawInputModifiers.None);
            if (captured.Captured == host) captured.Capture(null);
        });

    [Fact]
    public Task SelectionCallbackReplacingDocumentDoesNotStartStaleDrag() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host, editing: true);
            var replacement = new DiagramNode(node.Id) { X = 100, Y = 100 };
            var document = new DiagramDocument();
            document.Nodes.Add(replacement);
            diagram.SelectionChanged += (_, _) => diagram.Document = document;
            var point = At(window, diagram, node.Bounds.Center);
            window.MouseDown(point, MouseButton.Left, RawInputModifiers.None);
            window.MouseMove(point + new Vector(16, 0), RawInputModifiers.LeftMouseButton);
            window.MouseUp(point + new Vector(16, 0), MouseButton.Left, RawInputModifiers.None);
            Assert.Equal(20d, node.X);
            Assert.Equal(100d, replacement.X);
            Assert.Equal(default(Vector), diagram.PanOffset);
        });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task AncestorContextClearsHoverWithoutPointerMovement(bool hide) =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host);
            window.MouseMove(At(window, diagram, node.Bounds.Center), RawInputModifiers.None);
            Assert.Contains("OLD VALUE", Assert.IsType<string>(ToolTip.GetTip(diagram)));
            if (hide) host.IsVisible = false; else host.IsEnabled = false;
            Dispatcher.UIThread.RunJobs();
            Assert.Null(ToolTip.GetTip(diagram));
            if (hide) host.IsVisible = true; else host.IsEnabled = true;
            Dispatcher.UIThread.RunJobs();
            Assert.Null(ToolTip.GetTip(diagram));
        });

    [Fact]
    public Task HiddenSameIdInReplacementDocumentClearsSelection() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var (diagram, node) = Prepare(window, host);
            Assert.True(diagram.SelectElement(node.Id));
            var document = new DiagramDocument();
            document.Nodes.Add(new DiagramNode(node.Id) { IsVisible = false });
            diagram.Document = document;
            Assert.Null(diagram.SelectedElementId);
            Assert.False(diagram.InvokeSelectedElement());
        });

    private static (IndustrialDiagram Diagram, DiagramNode Node) Prepare(Window window, StackPanel host, bool editing = false)
    {
        var node = new DiagramNode("pump")
        {
            X = 20, Y = 20, Width = 50, Height = 40, Label = "Pump", ValueText = "OLD VALUE",
            AlarmSeverity = DiagramAlarmSeverity.Warning, AlarmText = "HOST ALARM"
        };
        var document = new DiagramDocument();
        document.Nodes.Add(node);
        host.Background = Brushes.Transparent;
        var diagram = new IndustrialDiagram
        {
            Width = 300, Height = 200, Document = document, IsEditingEnabled = editing,
            IsAnimationEnabled = false
        };
        host.Children.Add(diagram);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        window.MouseMove(new Point(0, 0), RawInputModifiers.None);
        window.UpdateLayout();
        Assert.Equal(300d, diagram.Bounds.Width);
        Assert.Equal(200d, diagram.Bounds.Height);
        return (diagram, node);
    }

    private static Point At(Window window, IndustrialDiagram diagram, Point local) =>
        diagram.TranslatePoint(local, window) ?? throw new InvalidOperationException("Diagram is not attached.");
}
