using AtomUI;
using System.Diagnostics;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using Avatar = AtomUI.Controls.Avatar;
using AvatarGroup = AtomUI.Desktop.Controls.AvatarGroup;
using Button = AtomUI.Desktop.Controls.Button;
using Card = AtomUI.Desktop.Controls.Card;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using CountBadge = AtomUI.Desktop.Controls.CountBadge;
using Empty = AtomUI.Desktop.Controls.Empty;
using Expander = AtomUI.Desktop.Controls.Expander;
using ListBox = AtomUI.Desktop.Controls.ListBox;

namespace ThemeArcGallery.Tests;

public sealed class ArcContentShowcaseTests
{
    [AvaloniaFact]
    public async Task AvatarLoadsItsSourceThenReusesItAndFallsBackAtTheConfiguredSize()
    {
        using var host = new GalleryHost("avatar");
        var window = host.Window;
        await WaitUntil(window, () => Shows(window, "Profile loaded") && Shows(window, "Fallback image shown"));
        var avatar = Assert.Single(window.GetVisualDescendants().OfType<Avatar>(),
            item => AutomationProperties.GetName(item) == "Ada Sun, online");
        var fallback = Assert.Single(window.GetVisualDescendants().OfType<Avatar>(),
            item => AutomationProperties.GetName(item) == "Morgan Lee");
        Assert.Equal(ImageLoadState.Loaded, avatar.LoadState);
        Assert.Equal(new Size(36, 36), avatar.Bounds.Size);
        Assert.Equal(new Size(48, 48), fallback.Bounds.Size);
        Activate(window, FindButton(window, "Load again"));
        await WaitUntil(window, () => Shows(window, "Profile loaded from cache"));
        Assert.Equal(ImageLoadState.Loaded, avatar.LoadState);
    }

    [AvaloniaFact]
    public async Task AvatarGroupKeepsTheOverlapAndUpdatesTheOverflowAndName()
    {
        using var host = new GalleryHost("avatar-group");
        var window = host.Window;
        var group = Assert.Single(window.GetVisualDescendants().OfType<AvatarGroup>());
        await WaitUntil(window, () => Shows(window, "+1"));
        var first = group.Children[0];
        var second = group.Children[1];
        var distance = second.TranslatePoint(default, group)!.Value.X - first.TranslatePoint(default, group)!.Value.X;
        Assert.InRange(distance, 0, first.Bounds.Width - 1);
        Activate(window, FindButton(window, "Add member"));
        await WaitUntil(window, () => Shows(window, "+2"));
        Assert.Equal("Team members, 4 total, 2 more", AutomationProperties.GetName(group));
        Activate(window, FindButton(window, "Remove member"));
        await WaitUntil(window, () => Shows(window, "+1"));
        Assert.Equal(3, group.Children.Count);
    }

    [AvaloniaFact]
    public async Task BadgeUpdatesTheCountAndKeepsItsMeaningWhenAppearanceChanges()
    {
        using var host = new GalleryHost("badge");
        var window = host.Window;
        var badge = Assert.Single(window.GetVisualDescendants().OfType<CountBadge>());
        Assert.True(Shows(window, "Published"));
        Activate(window, FindButton(window, "Add notifications"));
        await WaitUntil(window, () => Shows(window, "9+"));
        Assert.Equal("12 notifications", AutomationProperties.GetName(badge));
        var manager = Avalonia.Application.Current!.GetThemeManager()!;
        var original = manager.CurrentSelection!;
        var toDark = window.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Light;
        try
        {
            await GalleryShellTests.ChangeAppearanceAsync(window, toDark ? AtomUI.Theme.ThemeAppearance.Dark
                : AtomUI.Theme.ThemeAppearance.Light, TestContext.Current.CancellationToken);
            Assert.Equal(12, badge.Count);
            Assert.True(Shows(window, "Published"));
        }
        finally
        {
            await manager.ApplyAsync(original);
        }
    }

    [AvaloniaFact]
    public async Task CardHoverChangesTheSurfaceAndClosingTheDetailsRestoresItsOwnFocus()
    {
        using var host = new GalleryHost("card");
        var window = host.Window;
        var card = Assert.Single(window.GetVisualDescendants().OfType<Card>());
        var original = card.BoxShadow;
        window.MouseMove(card.TranslatePoint(new Point(14, 14), window)!.Value);
        await WaitUntil(window, () => card.IsPointerOver && card.BoxShadow != original);
        var button = FindButton(window, "View details");
        Activate(window, button);
        await WaitUntil(window, () => button.Flyout!.IsOpen && FindButton(window, "Close details").IsFocused);
        Press(window, PhysicalKey.Escape);
        await WaitUntil(window, () => !button.Flyout!.IsOpen && button.IsFocused);
    }

    [AvaloniaFact]
    public async Task ExpandableCardReservesTheFinalHeightAfterReversal()
    {
        using var host = new GalleryHost("expandable-card");
        var window = host.Window;
        var expander = Assert.Single(window.GetVisualDescendants().OfType<Expander>(), item => item.Name == "DraftCardDetails");
        var toggle = Assert.Single(expander.GetVisualDescendants().OfType<Control>(), item => item.Name == "PART_ExpandButton");
        var next = FindButton(window, "Open next draft");
        var original = next.TranslatePoint(default, window)!.Value.Y;
        Click(window, toggle);
        Assert.True(expander.IsExpanded);
        await WaitUntil(window, () => next.TranslatePoint(default, window)!.Value.Y > original + 45);
        Click(window, toggle);
        Assert.False(expander.IsExpanded);
        Click(window, toggle);
        Assert.True(expander.IsExpanded);
        await WaitUntil(window, () => next.TranslatePoint(default, window)!.Value.Y > original + 45);
        Click(window, toggle);
        await WaitUntil(window, () => !expander.IsExpanded && Math.Abs(next.TranslatePoint(default, window)!.Value.Y - original) <= 1);
    }

    [AvaloniaFact]
    public async Task EmptyStateRestoresRealListItemsAndFocusInBothDirections()
    {
        using var host = new GalleryHost("empty-state");
        var window = host.Window;
        Assert.Contains(window.GetVisualDescendants().OfType<Empty>(), item => item.IsEffectivelyVisible);
        Assert.True(Shows(window, "No drafts yet"));
        Activate(window, FindButton(window, "Restore sample drafts"));
        await WaitUntil(window, () => Shows(window, "Release notes") && Shows(window, "Design review"));
        var clear = FindButton(window, "Clear sample drafts");
        Assert.True(clear.IsFocused);
        Activate(window, clear);
        Assert.True(FindButton(window, "Restore sample drafts").IsFocused);
        Assert.Contains(window.GetVisualDescendants().OfType<Empty>(), item => item.IsEffectivelyVisible);
    }

    private sealed class GalleryHost : IDisposable
    {
        public readonly GalleryWindow Window = new();

        public GalleryHost(string slug)
        {
            Window.Show();
            Window.NavigateToPage(slug);
            Flush(Window);
        }

        public void Dispose() => Window.Close();
    }

    private static Button FindButton(GalleryWindow window, string content) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), item => Equals(item.Content, content));

    private static bool Shows(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == text);

    private static void Click(GalleryWindow window, Control control)
    {
        var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Flush(window);
    }

    private static void Activate(GalleryWindow window, Button button)
    {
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

    private static async Task WaitUntil(GalleryWindow window, Func<bool> predicate)
    {
        var clock = Stopwatch.StartNew();
        while (!predicate() && clock.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(predicate());
    }
}
