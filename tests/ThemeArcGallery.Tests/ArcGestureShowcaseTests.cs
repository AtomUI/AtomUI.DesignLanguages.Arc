using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;

namespace ThemeArcGallery.Tests;

public sealed class ArcGestureShowcaseTests
{
    [AvaloniaFact]
    public async Task HoldCancelsWhenThePointerLeavesAndSpaceCanConfirmAndRestore()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "hold-to-confirm");
            var hold = ButtonWithText(window, "Hold to archive");
            var undo = ButtonWithText(window, "Restore draft");
            var progress = Assert.Single(window.GetVisualDescendants().OfType<ProgressBar>(),
                item => AutomationProperties.GetName(item) == "Hold progress");
            var origin = hold.TranslatePoint(new Rect(hold.Bounds.Size).Center, window)!.Value;
            window.MouseDown(origin, MouseButton.Left);
            await WaitFor(window, () => progress.Value > .15);
            var track = progress.GetVisualDescendants().OfType<Border>().Single(item => item.Classes.Contains("semantic-track"));
            var rail = progress.GetVisualDescendants().OfType<Border>().Single(item => item.Classes.Contains("semantic-rail"));
            Assert.InRange(track.Bounds.Width, 5, rail.Bounds.Width - 5);
            window.MouseMove(origin + new Vector(0, -100), RawInputModifiers.LeftMouseButton);
            window.MouseUp(origin + new Vector(0, -100), MouseButton.Left);
            Assert.Equal(0, progress.Value);
            Assert.False(undo.IsEnabled);
            Assert.True(hold.Focus());
            Press(window, PhysicalKey.Space);
            Assert.Equal(0, progress.Value);
            Assert.False(undo.IsEnabled);
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            await WaitFor(window, () => progress.Value > 0);
            Assert.False(undo.IsEnabled);
            Assert.True(window.ActivePage!.FindControl<Button>("CopyCodeButton")!.Focus());
            Assert.Equal(0, progress.Value);
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.True(hold.Focus());
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            await WaitFor(window, () => Equals(hold.Content, "Archived"));
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.Equal(1, progress.Value);
            Assert.True(undo.IsEnabled);
            Activate(window, undo);
            Assert.True(hold.IsFocused);
            Assert.Equal(0, progress.Value);
            Assert.Equal("Hold to archive", hold.Content);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task SwipeKeepsVerticalScrollAndTheKeyboardMenuUsesTheSameRowCommand()
    {
        var window = new GalleryWindow { Height = 620 };
        window.Show();
        try
        {
            Select(window, "swipe-actions");
            var scroll = Assert.Single(window.GetVisualDescendants().OfType<ScrollViewer>(),
                view => view.Name == "SwipeActionScroll");
            var row = scroll.GetVisualDescendants().OfType<Grid>().First(item => item.Name == "SwipeRow");
            IPointer? pointer = null;
            row.AddHandler(InputElement.PointerPressedEvent, (_, args) => pointer = args.Pointer,
                RoutingStrategies.Tunnel, handledEventsToo: true);
            var face = row.GetVisualDescendants().OfType<Border>().Single(item => item.Name == "SwipeRowContent");
            var offset = Assert.IsType<TranslateTransform>(face.RenderTransform);
            var more = NamedButton(window, "More actions for Design notes");
            window.SetMotionMode(AtomUI.DesignLanguages.Arc.ArcMotionMode.Reduced);
            var point = row.TranslatePoint(new Point(160, 26), window)!.Value;
            Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
            window.MouseDown(point, MouseButton.Left);
            window.MouseMove(point + new Vector(2, 14), RawInputModifiers.LeftMouseButton);
            window.MouseMove(point + new Vector(92, 14), RawInputModifiers.LeftMouseButton);
            window.MouseUp(point + new Vector(92, 14), MouseButton.Left);
            Assert.Equal(0, offset.X);

            window.MouseDown(point, MouseButton.Left);
            window.MouseMove(point + new Vector(14, 0), RawInputModifiers.LeftMouseButton);
            window.MouseMove(point + new Vector(100, 0), RawInputModifiers.LeftMouseButton);
            Assert.Same(row, pointer?.Captured);
            pointer!.Capture(null);
            Assert.Equal(0, offset.X);
            window.MouseUp(point + new Vector(100, 0), MouseButton.Left);

            window.MouseDown(point, MouseButton.Left);
            window.MouseMove(point + new Vector(14, 0), RawInputModifiers.LeftMouseButton);
            window.MouseMove(point + new Vector(100, 0), RawInputModifiers.LeftMouseButton);
            window.MouseUp(point + new Vector(100, 0), MouseButton.Left);
            Assert.Equal(96, offset.X);
            Assert.NotSame(row, pointer?.Captured);
            var onArchive = row.TranslatePoint(new Point(42, 26), window)!.Value;
            window.MouseDown(onArchive, MouseButton.Left);
            window.MouseUp(onArchive, MouseButton.Left);
            Flush(window);
            Assert.False(row.IsVisible);
            Activate(window, ButtonWithText(window, "Undo row action"));
            Assert.True(row.IsVisible);

            Activate(window, more);
            var popup = Assert.IsType<Flyout>(more.Flyout);
            await WaitFor(window, () => popup.IsOpen && popup.Content is Control { IsVisible: true } body &&
                body.IsAttachedToVisualTree());
            var menuAction = ((StackPanel)popup.Content!).Children.OfType<Button>().Single(button => Equals(button.Content, "Archive"));
            Activate(window, menuAction);
            await WaitFor(window, () => !popup.IsOpen && !row.IsVisible);
            Activate(window, ButtonWithText(window, "Undo row action"));
            Assert.True(row.IsVisible);

            window.MouseWheel(point, new Vector(0, -3));
            await WaitFor(window, () => scroll.Offset.Y > 0);
            var outer = scroll.GetVisualAncestors().OfType<ScrollViewer>().First();
            Assert.True(outer.Extent.Height > outer.Viewport.Height);
            var outerStart = outer.Offset.Y;
            for (var wheel = 0; wheel < 4 && outer.Offset.Y == outerStart; wheel++)
            {
                window.MouseWheel(point, new Vector(0, -3));
                Flush(window);
            }
            Assert.True(outer.Offset.Y > outerStart);
            Assert.Equal(0, offset.X);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task ReactionCountsReverseAndAnEmptyPillReturnsFocusToAnAvailableCommand()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Select(window, "reactions");
            var like = NamedButton(window, "Like, 3 reactions");
            Activate(window, like);
            Assert.Equal("Like, 4 reactions, including yours", AutomationProperties.GetName(like));
            Activate(window, like);
            Assert.Equal("Like, 3 reactions", AutomationProperties.GetName(like));

            var add = ButtonWithText(window, "Add reaction");
            Activate(window, add);
            var popup = Assert.IsType<Flyout>(add.Flyout);
            var picker = Assert.IsAssignableFrom<Control>(popup.Content);
            await WaitFor(window, () => popup.IsOpen && picker.IsAttachedToVisualTree());
            Activate(window, ButtonWithText(window, "Helpful"));
            await WaitFor(window, () => !popup.IsOpen);
            var helpful = NamedButton(window, "Helpful, 1 reaction, including yours");
            Activate(window, helpful);
            Assert.False(helpful.IsVisible);
            Assert.True(NamedButton(window, "Celebrate, 2 reactions").IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    private static Button ButtonWithText(GalleryWindow window, string content) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), item => item.IsEffectivelyVisible && Equals(item.Content, content));

    private static Button NamedButton(GalleryWindow window, string name) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), item => AutomationProperties.GetName(item) == name);

    private static void Select(GalleryWindow window, string slug)
    {
        window.NavigateToPage(slug);
        Flush(window);
    }

    private static void Activate(GalleryWindow window, Button button)
    {
        button.BringIntoView();
        Assert.True(button.Focus());
        Press(window, PhysicalKey.Enter);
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

    private static async Task WaitFor(GalleryWindow window, Func<bool> ready)
    {
        var timer = Stopwatch.StartNew();
        while (!ready() && timer.Elapsed < TimeSpan.FromSeconds(3))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(ready());
    }
}
