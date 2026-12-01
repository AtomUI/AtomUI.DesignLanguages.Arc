using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Dialog = AtomUI.Desktop.Controls.Dialog;
using Drawer = AtomUI.Desktop.Controls.Drawer;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using ToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace ThemeArcGallery.Tests;

public sealed class ArcOverlayShowcaseTests
{
    [AvaloniaTheory]
    [InlineData("dialog", "Review changes", "Keep changes")]
    [InlineData("drawer", "Open inspector", "Close inspector")]
    public async Task StandardOverlayOpensFromTheGalleryAndReturnsFocusAfterEscape(
        string slug, string openLabel, string closeLabel)
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, slug);
            var trigger = Assert.Single(Buttons(window, openLabel));
            Assert.True(trigger.Focus());
            Press(window, PhysicalKey.Enter);
            await WaitFor(window, () => Buttons(window, closeLabel).Any(button => button.IsFocused));
            var closingButton = Assert.Single(Buttons(window, closeLabel));
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => !closingButton.IsAttachedToVisualTree() && trigger.IsFocused);
            Press(window, PhysicalKey.Enter);
            await WaitFor(window, () => Buttons(window, closeLabel).Any(button => button.IsFocused));
            Assert.Single(Buttons(window, closeLabel));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData("dialog", "Review changes", "Keep changes")]
    [InlineData("drawer", "Open inspector", "Close inspector")]
    public async Task ClosingDuringEntryAndLeavingThePageRetiresExactlyOneOverlay(
        string slug, string openLabel, string childLabel)
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, slug);
            var anchor = Assert.Single(Buttons(window, openLabel));
            Assert.True(anchor.Focus());
            Press(window, PhysicalKey.Enter);
            await WaitFor(window, () => Buttons(window, childLabel).Any());
            var bodyButton = Assert.Single(Buttons(window, childLabel));
            if (slug == "dialog")
            {
                var dialog = Assert.Single(window.GetVisualDescendants().OfType<Dialog>());
                dialog.IsOpen = false;
                Flush(window);
                dialog.IsOpen = true;
            }
            else
            {
                var drawer = Assert.IsType<Drawer>(Drawer.GetDrawer(bodyButton));
                drawer.IsOpen = false;
                Flush(window);
                drawer.IsOpen = true;
            }
            await WaitFor(window, () => Buttons(window, childLabel).Any(button => button.IsFocused));
            Assert.Single(Buttons(window, childLabel));
            Select(window, "start");
            await WaitFor(window, () => !window.GetVisualDescendants().OfType<Button>()
                .Any(button => Equals(button.Content, childLabel)));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task PopoverFlipsAtTheFarEdgeAndTheOldInstanceIsReleasedOnReentry()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "popover");
            var anchor = Assert.Single(Buttons(window, "Draft details"));
            var flyout = Assert.IsType<Flyout>(anchor.Flyout);
            var body = Assert.IsType<StackPanel>(flyout.Content);
            Assert.True(anchor.Focus());
            Press(window, PhysicalKey.Enter);
            await WaitFor(window, () => flyout.IsOpen && body.IsAttachedToVisualTree());
            var right = body.TranslatePoint(new Point(body.Bounds.Width, 0), window);
            Assert.NotNull(right);
            Assert.True(right.Value.X <= anchor.TranslatePoint(default, window)!.Value.X);
            flyout.Hide();
            flyout.ShowAt(anchor);
            await WaitFor(window, () => flyout.IsOpen && body.IsAttachedToVisualTree());
            Assert.Single(window.GetVisualDescendants(), visual => ReferenceEquals(visual, body));
            Assert.True(Assert.Single(Buttons(window, "Done")).Focus());
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => !body.IsAttachedToVisualTree() && anchor.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task TooltipHonorsColdDelayAndKeyboardCanDismissIt()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "tooltip");
            var save = Assert.Single(Buttons(window, "Save"));
            var share = Assert.Single(Buttons(window, "Share"));
            window.MouseMove(Center(save, window));
            await Task.Delay(80, TestContext.Current.CancellationToken);
            Assert.False(ToolTip.GetIsOpen(save));
            await WaitFor(window, () => ToolTip.GetIsOpen(save));
            window.MouseMove(Center(share, window));
            await WaitFor(window, () => ToolTip.GetIsOpen(share) && !ToolTip.GetIsOpen(save));
            Assert.True(share.Focus());
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => !ToolTip.GetIsOpen(share));
            window.MouseMove(new Point(110, 90));
            Assert.True(save.Focus());
            Press(window, PhysicalKey.F1);
            await WaitFor(window, () => ToolTip.GetIsOpen(save));
            Press(window, PhysicalKey.Escape);
            Assert.False(ToolTip.GetIsOpen(save));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task HoverCardStaysOpenWhileThePointerMovesToItsActionAndDismissesOutside()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "hover-card");
            var anchor = Assert.Single(Buttons(window, "Design team"));
            var flyout = Assert.IsType<Flyout>(anchor.Flyout);
            window.MouseMove(Center(anchor, window));
            Assert.False(flyout.IsOpen);
            await WaitFor(window, () => flyout.IsOpen && Buttons(window, "Pin team").Any());
            var action = Assert.Single(Buttons(window, "Pin team"));
            var content = Assert.IsType<StackPanel>(flyout.Content);
            Assert.True(content.TranslatePoint(default, window)!.Value.X >= anchor.TranslatePoint(default, window)!.Value.X - 1);
            var cursor = Center(action, window);
            window.MouseMove(cursor);
            await Task.Delay(230, TestContext.Current.CancellationToken);
            Assert.True(flyout.IsOpen);
            window.MouseDown(cursor, MouseButton.Left);
            window.MouseUp(cursor, MouseButton.Left);
            Flush(window);
            Assert.Equal("Unpin team", action.Content);
            window.MouseMove(new Point(110, 90));
            Assert.True(anchor.Focus());
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => !flyout.IsOpen && !action.IsAttachedToVisualTree());
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task BottomSheetDragSnapsWithoutOwningTheContentWheel()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "bottom-sheet");
            var anchor = Assert.Single(Buttons(window, "Open activity"));
            Assert.True(anchor.Focus());
            Press(window, PhysicalKey.Enter);
            await WaitFor(window, () => Buttons(window, "Resize activity sheet").Any(button => button.IsFocused));
            var handle = Assert.Single(Buttons(window, "Resize activity sheet"));
            var drawer = Assert.IsType<Drawer>(Drawer.GetDrawer(handle));
            var scroll = Assert.Single(window.GetVisualDescendants().OfType<ScrollViewer>(), item => item.Name == "ActivityScroll");
            Assert.Equal(45, drawer.DialogSize.Value);
            var origin = Center(handle, window);
            var upward = origin - new Vector(0, window.ClientSize.Height * .42);
            window.MouseDown(origin, MouseButton.Left);
            window.MouseMove(upward, RawInputModifiers.LeftMouseButton);
            window.MouseUp(upward, MouseButton.Left);
            await WaitFor(window, () => drawer.DialogSize.Value == 92);
            var scrollOrigin = scroll.TranslatePoint(new Point(35, 80), window)!.Value;
            Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
            window.MouseWheel(scrollOrigin, new Vector(0, -3));
            await WaitFor(window, () => scroll.Offset.Y > 0);
            Assert.Equal(92, drawer.DialogSize.Value);
            Press(window, PhysicalKey.ArrowDown);
            Assert.Equal(45, drawer.DialogSize.Value);
            Press(window, PhysicalKey.Escape);
            await WaitFor(window, () => !handle.IsAttachedToVisualTree() && anchor.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Select(GalleryWindow window, string slug)
    {
        window.NavigateToPage(slug);
        Flush(window);
    }

    private static IEnumerable<Button> Buttons(GalleryWindow window, string label) =>
        window.GetVisualDescendants().OfType<Button>().Where(button =>
            button.IsEffectivelyVisible && Equals(button.Content, label));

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

    private static async Task WaitFor(GalleryWindow window, Func<bool> condition)
    {
        var watch = Stopwatch.StartNew();
        while (!condition() && watch.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(condition());
    }
}
