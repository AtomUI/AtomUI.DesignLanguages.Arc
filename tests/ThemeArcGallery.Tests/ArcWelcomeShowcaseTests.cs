using ArcDesktopExamples;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcWelcomeShowcaseTests
{
    [AvaloniaFact]
    public async Task MarqueePausesResumesAndStopsOnReducedMotionAndNavigation()
    {
        using var scene = new GalleryScenario("logo-marquee");
        var strip = Assert.Single(scene.Controls<StackPanel>(), item => item.Name == "LogoMarqueeTrack");
        var offset = Assert.IsType<TranslateTransform>(strip.RenderTransform);
        await scene.Until(() => offset.X < -3);
        scene.Click(Command(scene, "Pause marquee"));
        var paused = offset.X;
        await Task.Delay(110, TestContext.Current.CancellationToken);
        Assert.Equal(paused, offset.X);
        scene.Click(Command(scene, "Resume marquee"));
        await scene.Until(() => offset.X < paused - 1);
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.Equal(0, offset.X);
        Assert.True(scene.Shows("Static sequence"));
        Assert.True(scene.Shows("GitHub"));
        Assert.True(scene.Shows("Source"));
        scene.Window.SetMotionMode(ArcMotionMode.Standard);
        scene.Flush();
        await scene.Until(() => offset.X < -1);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        var detached = offset.X;
        await Task.Delay(110, TestContext.Current.CancellationToken);
        Assert.Equal(detached, offset.X);
    }

    [AvaloniaFact]
    public async Task NarrowHeaderKeepsTheMenuAndGainsASolidBackdropAfterInnerScroll()
    {
        using var scene = new GalleryScenario("site-header", width: 790, height: 800);
        var viewport = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Name == "SiteHeaderViewport");
        var backdrop = Assert.Single(scene.Controls<Border>(), item => item.Name == "WelcomeNavigationBackdrop");
        var sections = Assert.Single(scene.Controls<Segmented>());
        var menu = Command(scene, "Workspace menu");
        Assert.True(menu.IsEffectivelyVisible);
        Assert.False(backdrop.IsVisible);
        scene.Window.MouseWheel(scene.Center(viewport), new Vector(0, -3));
        await scene.Until(() => viewport.Offset.Y > 34 && backdrop.IsVisible);
        Select(scene, sections, 2);
        Assert.True(scene.Shows("Activity active"));
        Assert.True(viewport.Offset.Y > 34);

        Assert.True(menu.Focus());
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => MenuCommand()?.IsFocused == true);
        scene.Click(MenuCommand()!);
        await scene.Until(() => menu.IsFocused && scene.Shows("Workspace settings opened"));
        Assert.True(scene.Shows("Workspace settings · Demo preferences"));
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => MenuCommand()?.IsFocused == true);
        scene.Press(PhysicalKey.Escape);
        await scene.Until(() => menu.IsFocused && MenuCommand() is null);

        Button? MenuCommand() => scene.Window.GetVisualDescendants().OfType<Button>()
            .FirstOrDefault(item => Equals(item.Content, "Workspace settings") && item.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public void FooterChangesLayoutKeepsTabOrderAndSubscribesTheEnteredLocalAddress()
    {
        using var scene = new GalleryScenario("site-footer");
        var selector = Assert.Single(scene.Controls<Segmented>());
        Assert.Equal(Orientation.Horizontal, Groups().Orientation);
        Select(scene, selector, 1);
        Assert.Equal(Orientation.Vertical, Groups().Orientation);
        Assert.True(Command(scene, "Drafts").Focus());
        scene.Press(PhysicalKey.Tab);
        Assert.True(Command(scene, "Review queue").IsFocused);
        scene.Click(Command(scene, "Component guide"));
        Assert.True(scene.Shows("Component guide opened in the demo workspace"));
        var email = Assert.Single(scene.Controls<LineEdit>(), edit => AutomationProperties.GetName(edit) == "Footer subscription email");
        var subscribe = Command(scene, "Subscribe to the digest");
        scene.Click(subscribe);
        Assert.True(email.IsKeyboardFocusWithin);
        Assert.True(scene.Shows("Enter a valid email address"));
        scene.Type("reader@example.com");
        scene.Click(subscribe);
        Assert.True(scene.Shows("Demo digest subscription saved"));

        StackPanel Groups() => Assert.Single(scene.Controls<StackPanel>(), item => item.Name == "FooterLinkGroups");
    }

    [AvaloniaFact]
    public async Task HeroSupportsDashboardWorkflowAndTypographyOperations()
    {
        using var scene = new GalleryScenario("hero-section");
        var selector = Assert.Single(scene.Controls<Segmented>());
        var number = Assert.Single(scene.Controls<ArcRollingNumber>());
        var chart = Assert.Single(scene.Controls<ArcPlot>());
        Assert.Equal("28", number.DisplayText);
        var previous = Assert.Single(chart.Layout.Marks).Shape;
        scene.Click(Command(scene, "Record a review"));
        Assert.Equal("29", number.DisplayText);
        Assert.NotSame(previous, Assert.Single(chart.Layout.Marks).Shape);
        Assert.True(scene.Shows("Review recorded"));

        Select(scene, selector, 1);
        var steps = Assert.Single(scene.Controls<Steps>());
        var advance = Command(scene, "Advance workflow");
        scene.Click(advance);
        scene.Click(advance);
        Assert.Equal(2, steps.Current);
        Assert.False(advance.IsEnabled);
        Assert.True(scene.Shows("Publish stage opened"));
        var publish = Assert.Single(steps.GetVisualDescendants().OfType<TextBlock>(), item => item.Text == "Publish");
        Assert.True(publish.TranslatePoint(default, steps)!.Value.X + publish.TextLayout.Width <= steps.Bounds.Width);

        Select(scene, selector, 2);
        scene.Click(Command(scene, "Copy the typography sample"));
        await scene.Until(() => scene.Shows("Typography sample copied"));
        Assert.Equal("Write the headline first.", await scene.Window.Clipboard!.TryGetTextAsync());
    }

    [AvaloniaFact]
    public async Task StatsBandRollsOnActualEntryAndProbesTheCountAtThatTile()
    {
        using var scene = new GalleryScenario("stats-band");
        var viewport = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Name == "StatsBandViewport");
        var band = Assert.Single(scene.Controls<WrapPanel>(), item => item.Name == "WelcomeStatsBand");
        var counters = scene.Controls<ArcRollingNumber>().ToArray();
        Assert.Equal(3, counters.Length);
        Assert.All(counters, number => Assert.Equal("0", number.DisplayText));
        scene.Window.MouseWheel(scene.Center(viewport), new Vector(0, -9));
        await scene.Until(() => counters.Any(number => number.IsRolling));
        await scene.Until(() => counters.All(number => !number.IsRolling));
        Assert.Equal(["28", "14", "86"], counters.Select(number => number.DisplayText));
        Assert.True(viewport.Offset.Y > 0);
        var tile = Assert.IsType<Border>(band.Children[0]);
        scene.Window.MouseMove(scene.Center(tile));
        await scene.Until(() => scene.Shows("Drafts approved · 28 in the current period"));
    }

    [AvaloniaFact]
    public async Task CallToActionCancelsAnOldVariantAndPlaysTheRemainingCommands()
    {
        using var scene = new GalleryScenario("cta-section");
        var variants = Assert.Single(scene.Controls<Segmented>());
        var prepare = Command(scene, "Prepare a review");
        scene.Click(prepare);
        Assert.True(scene.Shows("Preparing review…"));
        Select(scene, variants, 1);
        var reminder = Assert.Single(scene.Controls<ToggleSwitch>());
        scene.Click(reminder);
        scene.Click(Command(scene, "Save review settings"));
        await Task.Delay(720, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.True(scene.Shows("Review reminders enabled"));

        Select(scene, variants, 2);
        scene.Click(Command(scene, "Dismiss notice"));
        Assert.False(scene.Shows("The editorial handoff is available."));
        Assert.True(Command(scene, "Restore notice").IsFocused);
        scene.Click(Command(scene, "Restore notice"));
        Assert.True(scene.Shows("The editorial handoff is available."));

        Select(scene, variants, 0);
        Assert.True(prepare.IsEnabled);
        scene.Click(prepare);
        await scene.Until(() => scene.Shows("Review ready") && prepare.IsEnabled);
    }

    private static void Select(GalleryScenario scene, Segmented selector, int index) =>
        scene.Click(selector.GetVisualDescendants().OfType<SegmentedItem>().ElementAt(index));

    private static Button Command(GalleryScenario scene, string name) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, name) && item.IsEffectivelyVisible);
}
