using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using IndustrialControls.Avalonia.Controls;
using IndustrialControls.Avalonia.Demo;

namespace IndustrialControls.Avalonia.Tests;

[Collection(nameof(OperatorAndLifecycleTests))]
public sealed class MatrixRenderingTests
{
    [Theory]
    [InlineData(1.0, 0)]
    [InlineData(1.25, 1)]
    [InlineData(1.5, 3)]
    [InlineData(2.0, 8)]
    public Task RasterMatchesFontAndClearsOldCells(double scale, int spacing) =>
        OperatorAndLifecycleTests.InWindow((_, _) =>
        {
            var layout = LedMatrixLayout.CreateStandard(200, spacing, 360, 30);
            var grid = new LedMatrixRaster.Grid(layout.GridColumns, 7 + spacing, scale, .6);
            using var raster = new LedMatrixRaster(grid);
            foreach (var text in new[] { "READY 123456789012345", "µΩ 09", "A", "" })
            {
                var current = LedMatrixLayout.CreateStandard(text.Length, spacing, 360, 30);
                raster.Update(text, current, Colors.Red, true);
                for (int col = 0; col < grid.Columns; col++)
                for (int row = 0; row < 9; row++)
                {
                    int cell = col / grid.Step;
                    bool lit = cell < current.Cells && LedMatrixFont.IsLit(
                        LedMatrixFont.Glyph(current.CharacterAt(text, cell)), LedMatrixSize.Font7x9, col % grid.Step, row);
                    int x = (int)((col + .5) * grid.Pitch), y = (int)((row + .5) * grid.Pitch + grid.Offset);
                    int pixel = raster.Pixels[y * grid.Width + x];
                    Assert.Equal(lit, ((pixel >> 16) & 255) > 128);
                }
            }
        });

    [Fact]
    public Task RepaintReusesBitmapUntilVisibleChangesAndReleasesOnDetach() =>
        OperatorAndLifecycleTests.InWindow((window, host) =>
        {
            var dial = new LedMatrixDial { Width = 320, Height = 30, Text = "RUN" };
            host.Children.Add(dial);
            window.UpdateLayout();
            using var surface = new RenderTargetBitmap(new PixelSize(320, 30));
            using var context = surface.CreateDrawingContext();
            dial.Render(context);
            dial.Render(context);
            Assert.Equal(1, dial.RasterUpdates);
            dial.Text = "RUn";
            dial.Render(context);
            Assert.Equal(2, dial.RasterUpdates);
            dial.Brightness = .4;
            dial.Render(context);
            dial.LedBrush = Brushes.Blue;
            dial.Render(context);
            Assert.Equal(4, dial.RasterUpdates);
            dial.Brightness = 0;
            dial.Render(context);
            dial.Text = "OFF";
            dial.Render(context);
            Assert.Equal(5, dial.RasterUpdates);
            host.Children.Clear();
            Assert.Equal(0, dial.RasterUpdates);
        });

    [Fact]
    public async Task DesktopCatalogStartsMaximizedAndRestoresPreviousStateAfterFullscreen()
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(App));
        await session.Dispatch(() =>
        {
            var window = App.CreateCatalogWindow();
            try
            {
                Assert.Equal(WindowStartupLocation.CenterScreen, window.WindowStartupLocation);
                window.Show();
                Assert.Equal(WindowState.Maximized, window.WindowState);
                window.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.F11 });
                Assert.Equal(WindowState.FullScreen, window.WindowState);
                window.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
                Assert.Equal(WindowState.Maximized, window.WindowState);
                window.WindowState = WindowState.Normal;
                window.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.F11 });
                Assert.Equal(WindowState.FullScreen, window.WindowState);
                window.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.F11 });
                Assert.Equal(WindowState.Normal, window.WindowState);
            }
            finally { window.Close(); }
        }, TestContext.Current.CancellationToken);
    }
}
