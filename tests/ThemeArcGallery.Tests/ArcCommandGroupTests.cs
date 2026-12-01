using System.Diagnostics;
using AtomUI;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ButtonVariant = AtomUI.Desktop.Controls.ButtonVariant;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class ArcCommandGroupTests
{
    [AvaloniaFact]
    public void RealPointerAndArrowKeysNavigateTheSameCommands()
    {
        var buttons = new[] { "A", "B", "C" }.Select(label =>
            new Button { Content = label, Width = 80, Variant = ButtonVariant.Text }).ToArray();
        var group = ArcCommandGroup.Create(buttons);
        group.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
        using var host = new ArcTestWindow(new StackPanel { Children = { group } }, 1,
            new AtomUI.Desktop.Controls.Window());
        var grid = Assert.IsType<Grid>(Assert.IsType<Border>(group).Child);
        var overlay = Assert.Single(grid.Children.OfType<Canvas>());
        Assert.False(overlay.IsHitTestVisible);
        var marker = Assert.IsType<Border>(Assert.Single(overlay.Children));
        Assert.False(marker.IsVisible);
        host.MoveTo(buttons[0]);
        Assert.True(marker.IsVisible);
        Assert.True(buttons[0].IsPointerOver);
        host.MoveTo(buttons[1]);
        Assert.True(buttons[1].IsPointerOver);
        host.MoveTo(buttons[2]);
        Assert.True(buttons[2].IsPointerOver);
        host.MoveTo(buttons[1]);
        Assert.True(buttons[1].IsPointerOver);
        Assert.False(marker.IsHitTestVisible);

        Assert.True(buttons[0].Focus());
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(buttons[1].IsFocused);
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(buttons[2].IsFocused);
        host.PressKey(PhysicalKey.ArrowLeft);
        Assert.True(buttons[1].IsFocused);
    }

    [AvaloniaFact]
    public async Task GalleryGroupScrollsZoomsAndClosesItsMenuWithEscape()
    {
        var cancellation = TestContext.Current.CancellationToken;
        var window = new GalleryWindow { Height = 550 };
        window.Show();
        try
        {
            window.NavigateToPage("button-group");
            Flush(window);
            var split = Assert.Single(window.GetVisualDescendants().OfType<SplitButton>());
            var arrow = Assert.Single(split.GetVisualDescendants().OfType<Button>(),
                button => button.Classes.Contains("semantic-secondary"));
            var center = arrow.TranslatePoint(new Rect(arrow.Bounds.Size).Center, window);
            Assert.NotNull(center);
            var before = arrow.Bounds;
            window.MouseDown(center.Value, MouseButton.Left);
            window.MouseUp(center.Value, MouseButton.Left);
            await WaitFor(window, () => split.Flyout?.IsOpen == true, cancellation);
            Assert.Equal(before, arrow.Bounds);
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => split.Flyout?.IsOpen == false, cancellation);
            Assert.True(arrow.IsFocused || split.IsKeyboardFocusWithin);

            var scroller = Assert.Single(window.GetVisualDescendants().OfType<ScrollViewer>(),
                control => control.Content is StackPanel);
            var origin = scroller.TranslatePoint(new Point(360, 295), window);
            Assert.NotNull(origin);
            window.MouseWheel(origin.Value, new Vector(0, -3));
            Flush(window);
            Assert.True(scroller.Offset.Y > 0);

            var zoomIn = Assert.Single(window.GetVisualDescendants().OfType<Button>(),
                button => AutomationProperties.GetName(button) == "Zoom in");
            var readout = Assert.Single(window.GetVisualDescendants().OfType<Button>(),
                button => AutomationProperties.GetName(button) == "Reset zoom");
            zoomIn.BringIntoView();
            Assert.True(zoomIn.Focus());
            Press(window, PhysicalKey.Enter);
            Assert.Equal("125%", readout.Content);
            var sheet = Assert.Single(window.GetVisualDescendants().OfType<Border>(),
                border => border.Width == 120 && border.Height == 68);
            Assert.Equal(1.25, Assert.IsType<ScaleTransform>(sheet.RenderTransform).ScaleX);
        }
        finally
        {
            window.Close();
        }
    }

    private static void Press(GalleryWindow window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Flush(window);
    }

    private static void Flush(GalleryWindow window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static async Task WaitFor(GalleryWindow window, Func<bool> condition, CancellationToken cancellation)
    {
        var elapsed = Stopwatch.StartNew();
        while (!condition() && elapsed.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(TimeSpan.FromMilliseconds(16), cancellation);
            Flush(window);
        }
        Assert.True(condition());
    }
}
