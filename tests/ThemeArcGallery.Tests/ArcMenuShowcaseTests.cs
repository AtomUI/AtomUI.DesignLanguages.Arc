using System.Diagnostics;
using AtomUI;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ContextMenu = AtomUI.Desktop.Controls.ContextMenu;
using DropdownButton = AtomUI.Desktop.Controls.DropdownButton;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace ThemeArcGallery.Tests;

public sealed class ArcMenuShowcaseTests
{
    [AvaloniaFact]
    public async Task DropdownTraversesItemsAndRestoresTheStableAnchor()
    {
        using var host = new Host("dropdown-menu");
        var window = host.Window;
        var anchor = Assert.Single(window.GetVisualDescendants().OfType<DropdownButton>());
        var before = anchor.TranslatePoint(default, window);
        Activate(window, anchor);
        await WaitUntil(window, () => Items(window, "Duplicate draft").Any());
        var first = Assert.Single(Items(window, "Duplicate draft"));
        Assert.True(first.Focus());
        Press(window, PhysicalKey.ArrowDown);
        await WaitUntil(window, () => Assert.Single(Items(window, "Export draft")).IsFocused);
        Press(window, PhysicalKey.Enter);
        await WaitUntil(window, () => Shows(window, "Draft exported") && anchor.IsFocused);
        Assert.Equal(before, anchor.TranslatePoint(default, window));
        Activate(window, anchor);
        await WaitUntil(window, () => Items(window, "Export draft").Any());
        Press(window, PhysicalKey.Escape);
        await WaitUntil(window, () => anchor.Flyout?.IsOpen == false);
        Assert.True(anchor.IsFocused);
    }

    [AvaloniaFact]
    public async Task DropdownNearTheBottomFlipsAboveTheSameAnchor()
    {
        var menu = new MenuFlyout { RequestedPlacement = PlacementMode.BottomEdgeAlignedLeft };
        var first = new MenuItem { Header = "Open" };
        menu.Items.Add(first);
        menu.Items.Add(new MenuItem { Header = "Duplicate" });
        var anchor = new DropdownButton { Content = "Draft actions", Flyout = menu };
        var canvas = new Canvas { Children = { anchor } };
        Canvas.SetLeft(anchor, 24);
        Canvas.SetTop(anchor, 187);
        using var host = new ArcTestWindow(canvas, 1, new AtomUI.Desktop.Controls.Window());
        var before = anchor.TranslatePoint(default, host.Window);
        Assert.True(anchor.Focus());
        host.PressKey(PhysicalKey.Enter);
        var elapsed = Stopwatch.StartNew();
        while (!first.IsAttachedToVisualTree() && elapsed.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            host.FlushLayout();
            using var frame = host.Window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(first.IsAttachedToVisualTree());
        Assert.True(first.TranslatePoint(new Point(0, first.Bounds.Height), host.Window)!.Value.Y <= before!.Value.Y + 1);
        Assert.Equal(before, anchor.TranslatePoint(default, host.Window));
    }

    [AvaloniaFact]
    public async Task ContextMenuCommandsActOnTheOpeningRowWithPointerAndKeyboard()
    {
        using var host = new Host("context-menu");
        var window = host.Window;
        var first = ButtonWithText(window, "Design notes");
        var second = ButtonWithText(window, "Release draft");
        var point = Center(second, window);
        window.MouseDown(point, MouseButton.Right);
        window.MouseUp(point, MouseButton.Right);
        var menu = Assert.IsType<ContextMenu>(second.ContextMenu);
        await WaitUntil(window, () => menu.IsOpen && Items(window, "Pin draft").Any());
        Click(window, Assert.Single(Items(window, "Pin draft")));
        await WaitUntil(window, () => !menu.IsOpen && second.IsFocused);
        Assert.Equal("Design notes", first.Content);
        Assert.Equal("Release draft · Pinned", second.Content);

        Assert.True(first.Focus());
        Press(window, PhysicalKey.F10, RawInputModifiers.Shift);
        var keyboardMenu = Assert.IsType<ContextMenu>(first.ContextMenu);
        await WaitUntil(window, () => keyboardMenu.IsOpen && Items(window, "Inspect draft").Any());
        Assert.True(Assert.Single(Items(window, "Inspect draft")).Focus());
        Press(window, PhysicalKey.Escape);
        await WaitUntil(window, () => !keyboardMenu.IsOpen && first.IsFocused);
    }

    [AvaloniaFact]
    public async Task AccountMenuKeepsItsCommandsReachableAndAppliesTheRealThemeManager()
    {
        var manager = Application.Current!.GetThemeManager()!;
        var original = manager.CurrentSelection!;
        using var host = new Host("user-menu", 790);
        var window = host.Window;
        try
        {
            var trigger = Assert.Single(window.GetVisualDescendants().OfType<DropdownButton>());
            Activate(window, trigger);
            await WaitUntil(window, () => Items(window, "Set away").Any());
            Click(window, Assert.Single(Items(window, "Set away")));
            await WaitUntil(window, () => trigger.IsFocused &&
                AutomationProperties.GetName(trigger) == "Account menu for Ada Sun, away");

            Activate(window, trigger);
            await WaitUntil(window, () => Items(window, "Dark appearance").Any());
            var dark = Assert.Single(Items(window, "Dark appearance"));
            var position = dark.TranslatePoint(new Rect(dark.Bounds.Size).BottomRight, window)!.Value;
            Assert.InRange(position.X, 0, window.ClientSize.Width);
            Click(window, dark);
            await WaitUntil(window, () => manager.CurrentTheme?.Variant.Appearance == ThemeAppearance.Dark &&
                Shows(window, "Dark appearance"));

            Activate(window, trigger);
            await WaitUntil(window, () => Items(window, "Follow system appearance").Any());
            Click(window, Assert.Single(Items(window, "Follow system appearance")));
            await WaitUntil(window, () => manager.CurrentSelection?.FollowSystem == true);
            Assert.True(trigger.IsFocused);
            Activate(window, trigger);
            await WaitUntil(window, () => Items(window, "Sign out of sample").Any());
            Click(window, Assert.Single(Items(window, "Sign out of sample")));
            await WaitUntil(window, () => Shows(window, "Signed out of the sample account") && trigger.IsFocused);
            Activate(window, trigger);
            await WaitUntil(window, () => Items(window, "Sign back in").Any());
            Assert.False(Assert.Single(Items(window, "Account settings")).IsEnabled);
            Click(window, Assert.Single(Items(window, "Sign back in")));
            await WaitUntil(window, () => Shows(window, "Signed in to the sample account"));
        }
        finally
        {
            await manager.ApplyAsync(original);
        }
    }

    private sealed class Host : IDisposable
    {
        public readonly GalleryWindow Window = new();

        public Host(string slug, double width = 1080)
        {
            Window.Width = width;
            Window.Show();
            Window.NavigateToPage(slug);
            Flush(Window);
        }

        public void Dispose() => Window.Close();
    }

    private static IEnumerable<MenuItem> Items(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<MenuItem>().Where(item => item.IsEffectivelyVisible && Equals(item.Header, text));

    private static bool Shows(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == text);

    private static Button ButtonWithText(GalleryWindow window, string text) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), item => Equals(item.Content, text));

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(GalleryWindow window, Control control)
    {
        var point = Center(control, window);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Flush(window);
    }

    private static void Activate(GalleryWindow window, Button button)
    {
        Assert.True(button.Focus());
        Press(window, PhysicalKey.Enter);
    }

    private static void Press(GalleryWindow window, PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
    {
        window.KeyPressQwerty(key, modifiers);
        window.KeyReleaseQwerty(key, modifiers);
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
        var timeout = Stopwatch.StartNew();
        while (!predicate() && timeout.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(predicate());
    }
}
