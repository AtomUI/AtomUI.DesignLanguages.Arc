using System.Diagnostics;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Styling;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.Tests;

public sealed class ArcToolGroupShowcaseTests
{
    [AvaloniaFact]
    public async Task SplitButtonSeparatesItsCommandsAndKeepsTheArrowAnchor()
    {
        var window = Open("split-button");
        try
        {
            var split = Assert.Single(window.GetVisualDescendants().OfType<SplitButton>(),
                control => control.Name == "BasicSplitButton");
            var primary = Part(split, "semantic-primary");
            var arrow = Part(split, "semantic-secondary");
            var before = arrow.TranslatePoint(default, window);
            Click(window, primary);
            Assert.True(Shows(window, "Draft saves: 1"));
            Assert.False(split.Flyout!.IsOpen);
            Click(window, arrow);
            await WaitUntil(window, () => split.Flyout.IsOpen);
            Assert.Equal(before, arrow.TranslatePoint(default, window));
            Assert.True(Shows(window, "Draft saves: 1"));
            Press(window, PhysicalKey.Escape);
            await WaitUntil(window, () => !split.Flyout.IsOpen && arrow.IsFocused);
            Click(window, arrow);
            await WaitUntil(window, () => window.GetVisualDescendants().OfType<MenuItem>()
                .Any(item => Equals(item.Header, "Export draft")));
            Click(window, Assert.Single(window.GetVisualDescendants().OfType<MenuItem>(),
                item => Equals(item.Header, "Export draft")));
            await WaitUntil(window, () => Shows(window, "Draft exported"));
            Assert.False(Shows(window, "Draft saves: 2"));
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task FloatingGroupMovesOneHighlightAndKeyboardExecutesOnlyItsCurrentAction()
    {
        var window = Open("floating-button-group");
        try
        {
            var group = Assert.Single(window.GetVisualDescendants().OfType<FloatingButtonGroup>(),
                control => control.Name == "CanvasTools");
            var actions = group.Items.OfType<FloatingButtonGroupItem>().ToArray();
            var first = actions[0];
            var middle = actions[1];
            var last = actions[^1];
            var canvas = Assert.Single(group.GetVisualDescendants().OfType<Canvas>(), control => control.Name == "PART_HighlightLayer");
            window.MouseMove(Center(first, window));
            var highlight = Assert.Single(canvas.Children.OfType<Border>());
            await WaitUntil(window, () => highlight.Opacity > 0.9);
            var start = Canvas.GetTop(highlight);
            var separator = Assert.Single(group.Items.OfType<FloatingButtonGroupSeparator>());
            Assert.True(separator.Bounds.Width > separator.Bounds.Height);
            window.MouseMove(Center(separator, window));
            Flush(window);
            Assert.Equal(start, Canvas.GetTop(highlight));
            window.MouseMove(Center(last, window));
            await WaitUntil(window, () => Canvas.GetTop(highlight) > start + 30);
            Assert.Same(highlight, Assert.Single(canvas.Children.OfType<Border>()));
            var zoomToFit = actions[2];
            var lockLayer = actions[3];
            Assert.Equal(["Zoom in", "Zoom out", "Zoom to fit", "Lock layer", "Hide layer"],
                actions.Select(item => item.Label));
            Assert.False(zoomToFit.IsActionEnabled);
            Assert.True(middle.Focus());
            window.MouseMove(new Point(150, 40));
            Press(window, PhysicalKey.ArrowDown);
            Assert.True(lockLayer.IsFocused);
            Press(window, PhysicalKey.Space);
            Assert.True(lockLayer.IsModeActive);
            Assert.False(last.IsModeActive);
            Press(window, PhysicalKey.End);
            Assert.True(last.IsFocused);
            Press(window, PhysicalKey.Home);
            Assert.True(first.IsFocused);
            Press(window, PhysicalKey.Space);
            Assert.True(zoomToFit.IsActionEnabled);
            Press(window, PhysicalKey.Space);
            Assert.False(first.IsActionEnabled);
            Click(window, zoomToFit);
            Assert.True(first.IsActionEnabled);
            Assert.False(zoomToFit.IsActionEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public async Task FloatingToolbarPressesOnlyItsHighlightAndKeepsReservedLabelWidth()
    {
        using var scene = new GalleryScenario("floating-button-group");
        var trays = scene.Controls<FloatingButtonGroup>().ToArray();
        Assert.Equal(["EditorActions", "CanvasTools", "MessageActions"], trays.Select(group => group.Name));
        var (group, rail, message) = (trays[0], trays[1], trays[2]);
        var railBounds = BoundsIn(rail, scene.Window);
        var messageBounds = BoundsIn(message, scene.Window);
        Assert.Equal(24, railBounds.Top - BoundsIn(group, scene.Window).Bottom);
        Assert.Equal(24, messageBounds.Left - railBounds.Right);
        Assert.InRange(Math.Abs(messageBounds.Center.Y - railBounds.Center.Y), 0, 0.5);
        Assert.Equal(PlacementMode.Bottom, message.ToolTipPlacement);
        var messageActions = message.Items.OfType<FloatingButtonGroupItem>().ToArray();
        Assert.Equal(["Copy text", "Pin message", "Archive", "Delete"], messageActions.Select(item => item.Label));
        Assert.False(messageActions[^1].IsActionEnabled);
        var pin = messageActions[1];
        Assert.False(AtomUI.Desktop.Controls.ToolTip.GetIsArrowVisible(pin));
        Assert.True(AtomUI.Desktop.Controls.ToolTip.GetIsUseOverlayHost(pin));
        Assert.Equal(8, AtomUI.Desktop.Controls.ToolTip.GetMarginToAnchor(pin));
        var items = group.Items.OfType<FloatingButtonGroupItem>().ToArray();
        var present = Assert.Single(items, item => item.Label == "Present");
        var highlight = Assert.Single(group.GetVisualDescendants().OfType<Border>(), border => border.Name == "PART_Highlight");
        var tray = Assert.Single(group.GetVisualDescendants().OfType<Border>(), border => border.Classes.Contains("semantic-tray"));
        var scale = Assert.IsType<ScaleTransform>(highlight.RenderTransform);
        var original = items.Select(item => BoundsIn(item, scene.Window)).ToArray();
        var originalTray = BoundsIn(tray, scene.Window);
        var toggle = Assert.IsAssignableFrom<IToggleProvider>(ControlAutomationPeer.CreatePeerForElement(present)!.GetProvider<IToggleProvider>());
        var invoked = new List<string>();
        group.ActionInvoked += (_, item) => invoked.Add(item.Label);
        Assert.Equal(ToggleState.Off, toggle.ToggleState);
        Assert.Equal(0d, highlight.Opacity);
        Assert.Equal(2, group.Items.OfType<FloatingButtonGroupSeparator>().Count());
        Assert.Equal(0, tray.BoxShadow.Count);

        scene.Window.MouseMove(scene.Center(present));
        await scene.Until(() => highlight.Opacity == 1 && Math.Abs(scale.ScaleX - 1) < 0.001);
        scene.Window.MouseDown(scene.Center(present), MouseButton.Left);
        await scene.Until(() => Math.Abs(scale.ScaleX - 0.965) < 0.001);
        Assert.Empty(invoked);
        Assert.Equal(original, items.Select(item => BoundsIn(item, scene.Window)).ToArray());

        scene.Window.MouseUp(scene.Center(present), MouseButton.Left);
        await scene.Until(() => present.IsModeActive == true && Math.Abs(scale.ScaleX - 1) < 0.001);
        Assert.Equal(["Stop"], invoked);
        Assert.Equal(ToggleState.On, toggle.ToggleState);
        Assert.Equal("Stop", ControlAutomationPeer.CreatePeerForElement(present)!.GetName());
        Assert.Equal(originalTray, BoundsIn(tray, scene.Window));
        Assert.Equal(original, items.Select(item => BoundsIn(item, scene.Window)).ToArray());

        Assert.True(present.Focus(NavigationMethod.Tab));
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(items[0].IsFocused);
        Assert.True(items[0].Focusable);
        Assert.False(items[1].Focusable);
        Assert.Equal("Undo · ⌘Z", AtomUI.Desktop.Controls.ToolTip.GetTip(items[0]));

        var share = items[3];
        scene.Click(share);
        Assert.Equal("Copied", share.Label);
        Assert.Equal(original, items.Select(item => BoundsIn(item, scene.Window)).ToArray());
        await scene.Until(() => share.Label == "Share");
    }

    [AvaloniaFact]
    public void FloatingToolbarUsesOneTabStopAndReleasesAuthoredItems()
    {
        var first = new FloatingButtonGroupItem { Label = "First", Icon = AtomUI.Controls.Themes.Arc.ArcIcons.Add() };
        var second = new FloatingButtonGroupItem { Label = "Second", Icon = AtomUI.Controls.Themes.Arc.ArcIcons.Copy() };
        var separator = new FloatingButtonGroupSeparator();
        var group = new FloatingButtonGroup { IsIconOnly = true, Items = { first, separator, second } };
        group.Styles.Add(new Style(selector => selector.OfType<FloatingButtonGroup>())
        {
            Children =
            {
                new FloatingButtonGroupTrayStyle { Setters = { new Setter(Visual.OpacityProperty, 0.9d) } },
                new FloatingButtonGroupHighlightStyle { Setters = { new Setter(Border.ZIndexProperty, 4) } },
                new FloatingButtonGroupItemStyle { Setters = { new Setter(Visual.OpacityProperty, 0.8d) } },
                new FloatingButtonGroupSeparatorStyle { Setters = { new Setter(Visual.OpacityProperty, 0.7d) } }
            }
        });
        second.Styles.Add(new Style(selector => selector.OfType<FloatingButtonGroupItem>())
        {
            Children =
            {
                new FloatingButtonGroupItemIconStyle { Setters = { new Setter(Visual.OpacityProperty, 0.6d) } },
                new FloatingButtonGroupItemContentStyle { Setters = { new Setter(Visual.OpacityProperty, 0.5d) } }
            }
        });
        var before = new Button { Content = "Before" };
        var after = new Button { Content = "After" };
        var other = new FloatingButtonGroup();
        using var host = new ArcTestWindow(new StackPanel { Children = { before, group, after, other } }, 1);
        Assert.Equal(AutomationControlType.ToolBar, ControlAutomationPeer.CreatePeerForElement(group)!.GetAutomationControlType());
        Assert.Equal(0.9, Assert.Single(group.GetVisualDescendants().OfType<Border>(),
            border => border.Classes.Contains("semantic-tray")).Opacity);
        Assert.Equal(4, Assert.Single(group.GetVisualDescendants().OfType<Border>(), border => border.Name == "PART_Highlight").ZIndex);
        Assert.Equal(0.8, first.Opacity);
        Assert.Equal(0.7, separator.Opacity);
        Assert.Equal(0.6, Assert.Single(second.GetVisualDescendants().OfType<Control>(),
            control => control.Classes.Contains("semantic-icon")).Opacity);
        Assert.Equal(0.5, Assert.Single(second.GetVisualDescendants().OfType<Control>(),
            control => control.Classes.Contains("semantic-content")).Opacity);
        Assert.True(first.IsIconOnly);
        Assert.True(before.Focus());
        host.PressKey(PhysicalKey.Tab);
        Assert.True(first.IsFocused);
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(second.IsFocused);
        host.PressKey(PhysicalKey.Tab);
        Assert.True(after.IsFocused);
        host.Window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.Shift);
        host.Window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.Shift);
        host.FlushLayout();
        Assert.True(second.IsFocused);

        group.Items.Remove(first);
        group.Items.Remove(separator);
        other.Items.Add(first);
        other.Items.Add(separator);
        host.FlushLayout();
        Assert.False(first.IsIconOnly);
        Assert.Equal(1, first.Opacity);
        Assert.Equal(1, separator.Opacity);
        group.IsIconOnly = false;
        group.IsIconOnly = true;
        Assert.False(first.IsIconOnly);
    }

    private static Rect BoundsIn(Control control, Visual relativeTo) =>
        new(control.TranslatePoint(default, relativeTo)!.Value, control.Bounds.Size);

    [AvaloniaFact]
    public async Task ExpandingGroupReflowsItsNeighborsAndResetsTheReceipt()
    {
        using var scene = new GalleryScenario("expanding-button-group");
        var groups = scene.Controls<ExpandingButtonGroup>().ToArray();
        Assert.Equal(["MessageActions", "FileActions", "PageActions"], groups.Select(group => group.Name));
        Assert.Equal(["Reply", "Download", "Publish"], groups.Select(group => group.ExpandedItem?.Label));
        var message = groups[0];
        var actions = message.Items.OfType<ExpandingButtonGroupItem>().ToArray();
        Assert.Equal(["Reply", "Forward", "Archive", "Snooze", "Delete"], actions.Select(item => item.Label));
        var archive = actions[2];
        var forward = actions[1];
        var origin = message.TranslatePoint(default, scene.Window);
        var width = archive.Bounds.Width;
        var neighbor = forward.TranslatePoint(default, scene.Window)!.Value.X;
        scene.Window.MouseMove(scene.Center(archive));
        await scene.Until(() => archive.IsExpanded && archive.Bounds.Width > width + 30 &&
            forward.TranslatePoint(default, scene.Window)!.Value.X < neighbor - 25);
        Assert.Equal(origin, message.TranslatePoint(default, scene.Window));
        await scene.Until(() => Math.Abs(actions[0].Bounds.Width - width) < 1);
        Assert.Same(archive, message.ExpandedItem);
        var receiptWidth = archive.Bounds.Width;

        scene.Window.MouseMove(new Point(120, 44));
        await scene.Until(() => actions[0].IsExpanded);
        Assert.True(actions[0].Focus(NavigationMethod.Tab));
        scene.Press(PhysicalKey.ArrowRight);
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(archive.IsFocused);
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => ContentOf(archive) == "Archived");
        await scene.Until(() => Math.Abs(archive.Bounds.Width - receiptWidth) < 1);
        Assert.Equal("Archive", ControlAutomationPeer.CreatePeerForElement(archive)!.GetName());
        await scene.Until(() => ContentOf(archive) == "Archive");
        Assert.True(archive.IsFocused);
        Assert.True(archive.IsExpanded);

        actions[^1].IsActionEnabled = false;
        scene.Press(PhysicalKey.End);
        Assert.True(actions[^1].IsFocused);
        Assert.True(actions[^1].IsExpanded);
        scene.Press(PhysicalKey.Space);
        Assert.Equal("Delete", ContentOf(actions[^1]));
        scene.Press(PhysicalKey.ArrowRight);
        Assert.True(actions[0].IsFocused);
    }

    [AvaloniaFact]
    public async Task ExpandingGroupRevealsBeforeActivatingOnTouchAndShowsDownloadProgress()
    {
        using var scene = new GalleryScenario("expanding-button-group");
        var file = Assert.Single(scene.Controls<ExpandingButtonGroup>(), group => group.Name == "FileActions");
        var actions = file.Items.OfType<ExpandingButtonGroupItem>().ToArray();
        var download = actions[0];
        var copy = actions[1];
        var calls = new List<string>();
        file.ActionInvoking += (_, item) => calls.Add(item.Label);
        Tap(scene.Center(copy));
        Assert.Same(copy, file.ExpandedItem);
        Assert.Empty(calls);
        Tap(new Point(330, 440));
        Assert.Same(download, file.ExpandedItem);
        await scene.Until(() => copy.Bounds.Width == 28);
        Tap(scene.Center(copy));
        Assert.Same(copy, file.ExpandedItem);
        Assert.Empty(calls);
        await scene.Until(() => copy.Bounds.Width > 70);
        Tap(scene.Center(copy));
        Assert.Equal(["Copy link"], calls);
        Assert.Equal("Copied", ContentOf(copy));
        await scene.Until(() => ContentOf(copy) == "Copy link");

        await scene.Until(() => download.IsExpanded && download.Bounds.Width > 80);
        Tap(scene.Center(download));
        Assert.True(download.IsBusy);
        Tap(scene.Center(download));
        Assert.Equal(["Copy link", "Download"], calls);
        Assert.Equal("Download", ContentOf(download));
        await scene.Until(() => !download.IsBusy && ContentOf(download) == "Downloaded");
        Assert.True(download.IsExpanded);

        void Tap(Point point)
        {
            using var contact = scene.Window.TouchBegin(point);
            scene.Window.TouchEnd(contact, point);
            scene.Flush();
        }
    }

    [AvaloniaFact]
    public void ExpandingGroupRemembersItsSingleTabEntry()
    {
        var first = new ExpandingButtonGroupItem { Label = "First" };
        var disabled = new ExpandingButtonGroupItem { Label = "Disabled", IsActionEnabled = false };
        var group = new ExpandingButtonGroup { Items = { first, disabled } };
        var before = new Button { Content = "Before" };
        var after = new Button { Content = "After" };
        using var host = new ArcTestWindow(new StackPanel { Children = { before, group, after } }, 1);

        Assert.True(before.Focus());
        host.PressKey(PhysicalKey.Tab);
        Assert.True(first.IsFocused);
        host.PressKey(PhysicalKey.ArrowRight);
        Assert.True(disabled.IsFocused);
        Assert.Same(disabled, group.ExpandedItem);
        host.PressKey(PhysicalKey.Tab);
        Assert.True(after.IsFocused);
        Assert.Same(first, group.ExpandedItem);

        host.Window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.Shift);
        host.Window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.Shift);
        host.FlushLayout();
        Assert.True(disabled.IsFocused);
        Assert.Same(disabled, group.ExpandedItem);
    }

    private static string? ContentOf(ExpandingButtonGroupItem item) =>
        Assert.Single(item.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>(),
            presenter => presenter.Name == "PART_Content").Content as string;

    private static GalleryWindow Open(string slug)
    {
        var window = new GalleryWindow();
        window.Show();
        window.NavigateToPage(slug);
        Flush(window);
        return window;
    }

    private static bool Shows(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.Text == text);

    private static Button Part(SplitButton split, string part) =>
        Assert.Single(split.GetVisualDescendants().OfType<Button>(), button => button.Classes.Contains(part));

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(GalleryWindow window, Control button)
    {
        var center = Center(button, window);
        window.MouseDown(center, MouseButton.Left);
        window.MouseUp(center, MouseButton.Left);
        Flush(window);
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

    private static async Task WaitUntil(GalleryWindow window, Func<bool> predicate)
    {
        var clock = Stopwatch.StartNew();
        while (!predicate() && clock.Elapsed < TimeSpan.FromSeconds(2.5))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(predicate());
    }
}
