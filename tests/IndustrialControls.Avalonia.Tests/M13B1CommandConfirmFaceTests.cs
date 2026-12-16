using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Themes;
using static IndustrialControls.Avalonia.Tests.OperatorAndLifecycleTests;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class M13B1CommandConfirmFaceTests
{
    // Public test signatures deliberately use primitive inputs: the preview enum is internal.
    [Theory]
    [InlineData(360, 0, false, "UNAVAILABLE", false, false, true)]
    [InlineData(360, 1, false, "READY", true, false, true)]
    [InlineData(360, 2, false, "ARMED", false, true, true)]
    [InlineData(360, 3, false, "DISPATCHING", false, false, true)]
    [InlineData(360, 2, true, "BLOCKED", false, false, true)]
    [InlineData(280, 0, false, "UNAVAILABLE", false, false, true)]
    [InlineData(280, 1, false, "READY", true, false, true)]
    [InlineData(280, 2, false, "ARMED", false, true, true)]
    [InlineData(280, 3, false, "DISPATCHING", false, false, true)]
    [InlineData(280, 2, true, "BLOCKED", false, false, true)]
    public Task StatePresentationDoesNotDispatch(double width, int state, bool blocked, string text, bool arm, bool execute, bool matrix) => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new CommandConfirmFace { Width = width, Title = "PUMP START REQUEST", PreviewState = (CommandConfirmState)state,
            IsBlocked = blocked, InterlockReason = "HOST INTERLOCK" };
        host.Children.Add(face); window.UpdateLayout(); window.UpdateLayout();
        var armButton = Part<IlluminatedPushButton>(face, "PART_Arm");
        var executeButton = Part<IlluminatedPushButton>(face, "PART_Execute");
        var cancel = Part<Button>(face, "PART_Cancel");
        Assert.Equal(arm, armButton.IsEnabled);
        Assert.Equal(execute, executeButton.IsEnabled);
        Assert.Equal(execute, cancel.IsEnabled);
        Assert.Equal(execute, armButton.IsLampOn);
        Assert.False(executeButton.IsLampOn);
        Assert.Null(armButton.Command); Assert.Null(executeButton.Command); Assert.Null(cancel.Command);
        Assert.False(face.IsHitTestVisible);
        Assert.False(face.Focusable);
        foreach (var part in new Control[] { armButton, executeButton, cancel })
        {
            Assert.False(part.Focusable);
            Assert.False(part.IsHitTestVisible);
            Assert.False(part.Focus());
        }
        Assert.Equal(text, face.StatusText);
        Assert.Equal(blocked ? "HOST INTERLOCK" : "", Part<TextBlock>(face, "PART_Reason").Text);
        CheckStatus(face, text, matrix);
        CheckGeometry(face);
    }, width: 600, height: 500);

    [Fact]
    public Task NarrowHostUsesCompleteFallbackAndRestoresMatrix() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new CommandConfirmFace { Width = 270, MinWidth = 270, Title = "PUMP START REQUEST", PreviewState = CommandConfirmState.Dispatching };
        host.Children.Add(face); window.UpdateLayout(); window.UpdateLayout();
        CheckStatus(face, "DISPATCHING", matrix: false); CheckGeometry(face);
        face.Width = 480; window.UpdateLayout(); window.UpdateLayout();
        CheckStatus(face, "DISPATCHING", matrix: true); CheckGeometry(face);
        face.Width = 270; window.UpdateLayout(); window.UpdateLayout();
        CheckStatus(face, "DISPATCHING", matrix: false); CheckGeometry(face);
        var bounds = MainParts(face).Select(p => Relative(p, face)).ToArray();
        face.PreviewState = CommandConfirmState.Ready; window.UpdateLayout(); window.UpdateLayout();
        CheckStatus(face, "READY", matrix: true); CheckGeometry(face);
        Assert.Equal(bounds, MainParts(face).Select(p => Relative(p, face)).ToArray());
        face.PreviewState = CommandConfirmState.Dispatching; window.UpdateLayout(); window.UpdateLayout();
        CheckStatus(face, "DISPATCHING", matrix: false); CheckGeometry(face);
        Assert.Equal(bounds, MainParts(face).Select(p => Relative(p, face)).ToArray());
    }, width: 600, height: 500);

    [Fact]
    public Task StateChangesDoNotMoveButtonsOrStatusWindow() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new CommandConfirmFace { Width = 360, Title = "PUMP START REQUEST", PreviewState = CommandConfirmState.Ready };
        host.Children.Add(face); window.UpdateLayout(); window.UpdateLayout();
        var parts = MainParts(face);
        var bounds = parts.Select(p => Relative(p, face)).ToArray();
        var size = face.Bounds.Size;
        foreach (var state in Enum.GetValues<CommandConfirmState>())
        {
            face.PreviewState = state; window.UpdateLayout(); window.UpdateLayout();
            Assert.Equal(bounds, parts.Select(p => Relative(p, face)).ToArray());
            Assert.Equal(size, face.Bounds.Size);
        }
        CheckGeometry(face);
    }, width: 600, height: 500);

    [Fact]
    public Task LongHostReasonWrapsWithoutChangingReadoutOrButtons() => InWindow((window, host) =>
    {
        window.Styles.Add(new IndustrialControlsTheme());
        var face = new CommandConfirmFace { Width = 280, Title = "PUMP START REQUEST", IsBlocked = true };
        host.Children.Add(face); window.UpdateLayout(); window.UpdateLayout();
        var parts = MainParts(face);
        var bounds = parts.Select(p => Relative(p, face)).ToArray();
        const string reason = "Host denies request: pressure feedback is unavailable; verify the independent sensor quality before issuing a new request. ΔP / 位置";
        face.InterlockReason = reason; window.UpdateLayout(); window.UpdateLayout();
        Assert.Equal(reason, Part<TextBlock>(face, "PART_Reason").Text);
        Assert.Equal(bounds, parts.Select(p => Relative(p, face)).ToArray());
        CheckStatus(face, "BLOCKED", matrix: true); CheckGeometry(face);
    }, width: 600, height: 700);

    private static void CheckStatus(CommandConfirmFace face, string text, bool matrix)
    {
        var dial = Part<LedMatrixDial>(face, "PART_Status");
        var fallback = Part<TextBlock>(face, "PART_StatusFallback");
        Assert.Equal(matrix, dial.IsEffectivelyVisible);
        Assert.Equal(!matrix, fallback.IsEffectivelyVisible);
        Assert.Equal(text, fallback.Text); Assert.Equal(text, dial.Text);
        Assert.Equal(LedMatrixSize.Font7x9, dial.MatrixSize);
        if (matrix)
        {
            Assert.Equal(0, dial.CharacterSpacing);
            Assert.Equal(30d, dial.Bounds.Height, 2);
            var layout = LedMatrixLayout.CreateStandard(text.Length, dial.CharacterSpacing, dial.Bounds.Width, dial.Bounds.Height);
            Assert.Equal(3.2, layout.Pitch);
            Assert.Equal(text.Length, layout.Cells); Assert.False(layout.IsTruncated);
        }
    }

    private static Control[] MainParts(CommandConfirmFace face) =>
        [Part<TextBlock>(face, "PART_Title"), Part<IlluminatedPushButton>(face, "PART_Arm"),
         Part<IlluminatedPushButton>(face, "PART_Execute"), Part<Border>(face, "PART_StatusWindow"), Part<Button>(face, "PART_Cancel")];

    private static void CheckGeometry(CommandConfirmFace face)
    {
        var parts = MainParts(face).Append(Part<TextBlock>(face, "PART_Reason")).Select(p => Relative(p, face)).ToArray();
        Assert.All(parts, p => Assert.True(p.Width > 0 && p.Height > 0 && p.Left >= -.5 && p.Top >= -.5 &&
            p.Right <= face.Bounds.Width + .5 && p.Bottom <= face.Bounds.Height + .5));
        Assert.True(parts[0].Bottom <= parts[1].Top + .5);
        Assert.True(parts[1].Right <= parts[2].Left + .5);
        Assert.True(Math.Max(parts[1].Bottom, parts[2].Bottom) <= parts[3].Top + .5);
        Assert.True(parts[3].Bottom <= parts[4].Top + .5);
        Assert.True(parts[4].Bottom <= parts[5].Top + .5);
        foreach (var button in face.GetVisualDescendants().OfType<IlluminatedPushButton>())
            Assert.Equal(new Size(74, 74), Part<Grid>(button, "PART_Bezel").Bounds.Size);
    }

    private static Rect Relative(Control part, Control owner) => new(part.TranslatePoint(default, owner)!.Value, part.Bounds.Size);
    private static T Part<T>(Control parent, string name) where T : Control =>
        Assert.Single(parent.GetVisualDescendants().OfType<T>(), p => p.Name == name);
}
