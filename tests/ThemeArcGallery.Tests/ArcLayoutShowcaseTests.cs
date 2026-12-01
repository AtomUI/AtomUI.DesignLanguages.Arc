using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using BreadcrumbItem = AtomUI.Desktop.Controls.BreadcrumbItem;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using Splitter = AtomUI.Desktop.Controls.Splitter;
using TabControl = AtomUI.Desktop.Controls.TabControl;
using TabItem = AtomUI.Desktop.Controls.TabItem;

namespace ThemeArcGallery.Tests;

public sealed class ArcLayoutShowcaseTests
{
    [AvaloniaFact]
    public async Task AccordionReversesWhileMaintainingKeyboardFocusAndSingleSelection()
    {
        using var host = new Host("accordion");
        var window = host.Window;
        var entries = window.GetVisualDescendants().OfType<Expander>().ToArray();
        Assert.Equal(3, entries.Length);
        Assert.True(entries[0].IsExpanded);
        var second = entries[1];
        Assert.True(second.Focus(NavigationMethod.Tab));
        Press(window, PhysicalKey.Enter);
        Assert.True(second.IsExpanded);
        Assert.False(entries[0].IsExpanded);
        await Task.Delay(65, TestContext.Current.CancellationToken);
        Press(window, PhysicalKey.Enter);
        Assert.False(second.IsExpanded);
        Press(window, PhysicalKey.Enter);
        await WaitUntil(window, () => second.IsExpanded && Shows(window, "Editors can invite reviewers. Reviewers can comment and suggest changes."));
        Assert.True(second.IsKeyboardFocusWithin);
        Assert.Single(entries, entry => entry.IsExpanded);
    }

    [AvaloniaFact]
    public async Task TabsKeepSelectedHeaderAndBodyInSyncDuringKeyboardTraversal()
    {
        using var host = new Host("tabs");
        var window = host.Window;
        var tabs = Assert.Single(window.GetVisualDescendants().OfType<TabControl>(), item => item.Name == "DraftTabs");
        var headers = tabs.GetVisualDescendants().OfType<TabItem>().ToArray();
        Assert.Equal(3, headers.Length);
        Assert.True(headers[0].Focus(NavigationMethod.Tab));
        Press(window, PhysicalKey.ArrowRight);
        await WaitUntil(window, () => tabs.SelectedIndex == 1 && Shows(window, "Review notes"));
        Assert.True(headers[1].IsSelected);
        Assert.True(headers[1].IsKeyboardFocusWithin);
    }

    [AvaloniaFact]
    public async Task BreadcrumbOpensAnAncestorAndKeepsTheCurrentItemReadableAtNarrowWidth()
    {
        using var host = new Host("breadcrumb", 790);
        var window = host.Window;
        var design = Assert.Single(window.GetVisualDescendants().OfType<BreadcrumbItem>(), item => Equals(item.Content, "Design"));
        Click(window, design);
        await WaitUntil(window, () => Shows(window, "Current location · Design"));
        var current = Assert.Single(window.GetVisualDescendants().OfType<BreadcrumbItem>(),
            item => AutomationProperties.GetName(item) == "Design, current location");
        var end = current.TranslatePoint(new Rect(current.Bounds.Size).TopRight, window)!.Value.X;
        Assert.InRange(end, 0, window.ClientSize.Width);
        Click(window, NamedButton(window, "Open next level"));
        Assert.True(Shows(window, "Current location · Release draft"));
    }

    [AvaloniaFact]
    public async Task DividerPointerAndKeyboardRespectTheSameMinimum()
    {
        using var host = new Host("resizable-panels");
        var window = host.Window;
        var splitter = Assert.Single(window.GetVisualDescendants().OfType<Splitter>());
        var left = Assert.Single(splitter.Children, item => item.Name == "NavigationPane");
        var right = Assert.Single(splitter.Children, item => item.Name == "EditorPane");
        var dragger = Assert.Single(splitter.GetVisualDescendants().OfType<Control>(), item => item.Classes.Contains("semantic-dragger"));
        var total = left.Bounds.Width + right.Bounds.Width;
        var grip = Center(dragger, window);
        window.MouseDown(grip, MouseButton.Left);
        window.MouseMove(grip - new Vector(130, 0), RawInputModifiers.LeftMouseButton);
        window.MouseUp(grip - new Vector(130, 0), MouseButton.Left);
        await WaitUntil(window, () => Math.Abs(left.Bounds.Width - 96) <= 1);
        Assert.InRange(left.Bounds.Width + right.Bounds.Width, total - 1, total + 1);
        Assert.True(splitter.Focus(NavigationMethod.Tab));
        Press(window, PhysicalKey.ArrowRight);
        await WaitUntil(window, () => left.Bounds.Width >= 111);
        Press(window, PhysicalKey.End);
        await WaitUntil(window, () => Math.Abs(right.Bounds.Width - 96) <= 1);
        Assert.True(splitter.IsFocused);
    }

    [AvaloniaFact]
    public async Task ScrollEdgesTrackTheNativeViewportAndWheelChainsToTheParent()
    {
        using var host = new Host("scroll-area", 1000, 570);
        var window = host.Window;
        var inner = Assert.Single(window.GetVisualDescendants().OfType<ScrollViewer>(), viewer => viewer.Name == "RevisionScroll");
        var outer = inner.GetVisualAncestors().OfType<ScrollViewer>().First();
        var top = Assert.Single(window.GetVisualDescendants().OfType<Border>(), element => element.Name == "TopFade");
        var bottom = Assert.Single(window.GetVisualDescendants().OfType<Border>(), element => element.Name == "BottomFade");
        Assert.Equal(250, inner.Bounds.Height);
        Assert.True(inner.Extent.Height > inner.Viewport.Height);
        Assert.Contains(inner.GetVisualDescendants().OfType<ScrollBar>(), bar => bar.IsEffectivelyVisible && bar.Orientation == Orientation.Vertical);
        Assert.False(top.IsHitTestVisible);
        Assert.False(bottom.IsHitTestVisible);
        Assert.Equal(0, top.Height);
        Assert.True(bottom.Height > 0);
        var point = inner.TranslatePoint(new Point(80, 110), window)!.Value;
        window.MouseWheel(point, new Vector(0, -2));
        await WaitUntil(window, () => inner.Offset.Y > 0 && top.Height > 0);
        Assert.Equal(0, outer.Offset.Y);
        for (var index = 0; index < 14 && bottom.Height > 0; index++)
        {
            window.MouseWheel(point, new Vector(0, -3));
            Flush(window);
        }
        Assert.Equal(0, bottom.Height, 1);
        window.MouseWheel(point, new Vector(0, -3));
        await WaitUntil(window, () => outer.Offset.Y > 0);
    }

    [AvaloniaFact]
    public async Task ExpandableTextOnlyOffersOverflowAndItsFinalHeightCanBeReversed()
    {
        using var host = new Host("expandable-text");
        var window = host.Window;
        var toggle = Assert.Single(window.GetVisualDescendants().OfType<Button>(), item =>
            item.IsEffectivelyVisible && Equals(item.Content, "Read more"));
        var body = Assert.Single(window.GetVisualDescendants().OfType<TextBlock>(), text => text.Text?.StartsWith("A release draft") == true);
        var viewport = Assert.IsType<Border>(body.Parent);
        var before = viewport.Bounds.Height;
        Assert.Equal(3, body.MaxLines);
        Click(window, toggle);
        Assert.Equal(0, body.MaxLines);
        await WaitUntil(window, () => viewport.Bounds.Height > before + 17);
        var delivered = false;
        toggle.AddHandler(InputElement.PointerPressedEvent, (_, _) => delivered = true,
            RoutingStrategies.Tunnel, handledEventsToo: true);
        var pressPoint = Center(toggle, window);
        window.MouseDown(pressPoint, MouseButton.Left);
        var releasePoint = Center(toggle, window);
        window.MouseMove(releasePoint, RawInputModifiers.LeftMouseButton);
        window.MouseUp(releasePoint, MouseButton.Left);
        Flush(window);
        Assert.True(delivered, $"The toggle moved from {pressPoint} to {releasePoint} before the press arrived.");
        Assert.True(body.MaxLines == 3,
            $"Click from {pressPoint} to {releasePoint} left {toggle.Content}; viewport={viewport.Bounds.Height}, initial={before}");
        await WaitUntil(window, () => Math.Abs(viewport.Bounds.Height - before) <= 1);
        Assert.Equal(3, body.MaxLines);
        Assert.True(Shows(window, "This note fits on one line."));
    }

    private sealed class Host : IDisposable
    {
        public readonly GalleryWindow Window = new();

        public Host(string slug, double width = 1080, double height = 730)
        {
            Window.Width = width;
            Window.Height = height;
            Window.Show();
            Window.NavigateToPage(slug);
            Flush(Window);
        }

        public void Dispose() => Window.Close();
    }

    private static bool Shows(GalleryWindow window, string text) =>
        window.GetVisualDescendants().OfType<TextBlock>().Any(item => item.IsEffectivelyVisible && item.Text == text);

    private static Button NamedButton(GalleryWindow window, string text) =>
        Assert.Single(window.GetVisualDescendants().OfType<Button>(), control => Equals(control.Content, text));

    private static Point Center(Control control, GalleryWindow window) =>
        control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(GalleryWindow window, Control control)
    {
        var point = Center(control, window);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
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
