using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using Expander = AtomUI.Desktop.Controls.Expander;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcFeedbackShowcaseTests
{
    [AvaloniaFact]
    public void AlertActionAndCloseKeepTheWarningAndFocusTargetsConsistent()
    {
        using var scene = new GalleryScenario("alert");
        var warning = Assert.Single(scene.Controls<Alert>());
        var restore = Command(scene, "Restore warning");
        Assert.True(warning.IsShowIcon);
        Assert.False(restore.IsEnabled);
        scene.Click(Assert.IsType<Button>(warning.ExtraAction));
        Assert.True(scene.Shows("Draft history opened"));
        var before = scene.Center(restore).Y;
        var close = Assert.IsType<IconButton>(Part(warning, "PART_CloseBtn"));
        Assert.Equal(new Size(16, 16), Part(close, "IconPresenter").Bounds.Size);
        var hit = Assert.IsAssignableFrom<Visual>(scene.Window.InputHitTest(scene.Center(close)));
        Assert.Contains(close, hit.GetSelfAndVisualAncestors());
        scene.Click(close);
        Assert.False(warning.IsVisible);
        Assert.True(restore.IsEnabled);
        Assert.True(restore.IsFocused);
        Assert.True(scene.Center(restore).Y < before);
        scene.Click(restore);
        Assert.True(warning.IsVisible);
        Assert.False(restore.IsEnabled);
    }

    [AvaloniaFact]
    public async Task ToastPausesOnHoverExpiresAndDisposesWithItsPage()
    {
        using var scene = new GalleryScenario("toast");
        var show = Command(scene, "Show saved receipt");
        scene.Click(show);
        await scene.Until(() => Cards().Length == 1 && Cards()[0].Bounds.Height > 0);
        var first = Cards()[0];
        await scene.Until(() => scene.Window.InputHitTest(scene.Center(first)) is Visual hit &&
                                (ReferenceEquals(hit, first) || hit.GetVisualAncestors().Contains(first)));
        scene.Window.MouseMove(scene.Center(first));
        scene.Flush();
        Assert.True(first.IsPointerOver);
        await Task.Delay(2400, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Same(first, Assert.Single(Cards()));
        scene.Window.MouseMove(new Point(400, 80));
        await Task.Delay(1100, TestContext.Current.CancellationToken);
        await scene.Until(() => Cards().Length == 0);
        Assert.True(scene.Shows("Receipt 1 closed"));

        for (var index = 0; index < 4; index++)
        {
            scene.Click(show);
        }
        await scene.Until(() => Cards().Length == 3);
        Assert.Equal(["Draft saved · 3", "Draft saved · 4", "Draft saved · 5"], Cards().Select(card => card.Message).Order());
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.Empty(Cards());
        Assert.Empty(scene.Window.GetVisualDescendants().OfType<WindowMessageManager>());

        MessageCard[] Cards() => scene.Window.GetVisualDescendants().OfType<MessageCard>().ToArray();
    }

    [AvaloniaFact]
    public async Task ProgressRunsToCompletionAndCancelsAnUnfinishedRunOnRouteChange()
    {
        using var scene = new GalleryScenario("progress");
        var run = Command(scene, "Start review check");
        var bar = Assert.Single(scene.Controls<ProgressBar>());
        scene.Click(run);
        Assert.False(run.IsEnabled);
        Assert.True(scene.Shows("Checking draft"));
        await scene.Until(() => bar.Value is > 0 and < 100);
        var percentage = Assert.IsType<TextBlock>(bar.ProgressInfoContent);
        var labelSlot = Part(bar, "PART_ProgressIndicator");
        Assert.Equal($"{bar.Value / 100:P0}", percentage.Text);
        Assert.True(percentage.TextLayout.Width <= labelSlot.Bounds.Width);
        await scene.Until(() => run.IsEnabled && bar.Value == 100 && scene.Shows("Review check complete"));
        Assert.Equal($"{1d:P0}", percentage.Text);
        scene.Click(run);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        await scene.Until(() => run.IsEnabled);
        Assert.Equal(0, bar.Value);
    }

    [AvaloniaFact]
    public async Task SkeletonKeepsTheSpaceThroughLoadAndStopsInReducedMotionAndOnExit()
    {
        using var scene = new GalleryScenario("skeleton");
        var skeleton = Assert.Single(scene.Controls<Skeleton>());
        var load = Command(scene, "Load draft review");
        var frame = Assert.IsType<Border>(skeleton.GetVisualParent());
        var before = scene.Center(load);
        var reservedHeight = frame.Bounds.Height;
        Assert.True(skeleton.IsLoading && skeleton.IsActive);
        scene.Window.SetMotionMode(ArcMotionMode.Reduced);
        scene.Flush();
        Assert.False(skeleton.IsActive);
        Assert.True(skeleton.IsLoading);
        scene.Click(load);
        await scene.Until(() => !skeleton.IsLoading && scene.Shows("Draft review ready"));
        Assert.Equal(reservedHeight, frame.Bounds.Height);
        Assert.InRange(scene.Center(load).Y, before.Y - 1, before.Y + 1);
        scene.Window.SetMotionMode(ArcMotionMode.Standard);
        scene.Flush();
        scene.Click(load);
        Assert.True(skeleton.IsLoading && skeleton.IsActive);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        await scene.Until(() => load.IsEnabled);
        Assert.False(skeleton.IsActive);
    }

    [AvaloniaFact]
    public async Task NotificationStackExpandsAndClosesTheCardThatThePointerHits()
    {
        using var scene = new GalleryScenario("toast-stack");
        scene.Click(Command(scene, "Show review notices"));
        await scene.Until(() => Cards().Length == 4 && Cards().Any(card => card.Bounds.Height > 0));
        var manager = Assert.Single(scene.Window.GetVisualDescendants().OfType<WindowNotificationManager>());
        var presenter = Assert.Single(manager.GetVisualDescendants().OfType<Control>(),
            element => element.GetType().Name == "FeedbackStackPresenter");
        var collapsed = AvaloniaPropertyRegistry.Instance.FindRegistered(presenter, "IsCollapsed")!;
        Assert.Equal(true, presenter.GetValue(collapsed));
        var newest = Assert.Single(Cards(), card => card.Title == "Publish review");
        await scene.Until(() => newest.Bounds.Height > 0);
        scene.Window.MouseMove(scene.Center(newest));
        await scene.Until(() => Equals(false, presenter.GetValue(collapsed)));
        var second = Assert.Single(Cards(), card => card.Title == "Design review");
        await scene.Until(() => Math.Abs(scene.Center(second).Y - scene.Center(newest).Y) > second.Bounds.Height);
        scene.Click(Part(second, "PART_CloseButton"));
        await scene.Until(() => Cards().Length == 3);
        Assert.True(scene.Shows("Design review dismissed"));
        Assert.DoesNotContain(Cards(), card => card.Title == "Design review");
        scene.Window.MouseMove(new Point(450, 90));
        await scene.Until(() => Equals(true, presenter.GetValue(collapsed)));
        scene.Window.NavigateToPage("start");
        scene.Flush();
        Assert.Empty(Cards());
        Assert.Empty(scene.Window.GetVisualDescendants().OfType<WindowNotificationManager>());

        NotificationCard[] Cards() => scene.Window.GetVisualDescendants().OfType<NotificationCard>().ToArray();
    }

    [AvaloniaFact]
    public void UsageSegmentsPreserveTheirTotalAndStopAtCapacity()
    {
        using var scene = new GalleryScenario("usage-meter");
        var bars = scene.Controls<Border>().Where(item => item.Name?.StartsWith("UsageSegment") == true).ToArray();
        var allocate = Command(scene, "Allocate 10 more");
        AssertWidths(58, 12, 30);
        scene.Click(allocate);
        AssertWidths(68, 12, 20);
        scene.Click(allocate);
        scene.Click(allocate);
        AssertWidths(88, 12, 0);
        Assert.True(scene.Shows("Used 88 · Reserved 12 · Available 0"));
        Assert.False(allocate.IsEnabled);

        void AssertWidths(params int[] percentages)
        {
            Assert.Equal(325, bars.Sum(bar => bar.Bounds.Width), 0);
            for (var index = 0; index < percentages.Length; index++)
            {
                Assert.InRange(bars[index].Bounds.Width, 3.25 * percentages[index] - 1, 3.25 * percentages[index] + 1);
            }
        }
    }

    [AvaloniaFact]
    public async Task ChecklistKeepsSummaryProgressAndFocusThroughCollapse()
    {
        using var scene = new GalleryScenario("onboarding-checklist");
        var checklist = Assert.Single(scene.Controls<Expander>());
        var meter = Assert.Single(scene.Controls<ProgressBar>());
        var items = scene.Controls<CheckBox>().ToArray();
        scene.Click(items[0]);
        Assert.True(items[1].Focus());
        scene.Press(PhysicalKey.Space);
        Assert.Equal(2, meter.Value);
        scene.Press(PhysicalKey.Space);
        Assert.Equal(1, meter.Value);
        Assert.Equal("1 of 3 complete", checklist.Header);
        var before = checklist.Bounds.Height;
        scene.Click(Part(checklist, "PART_ExpandButton"));
        await scene.Until(() => !checklist.IsExpanded && checklist.Bounds.Height < before);
        Assert.True(scene.Shows("1 of 3 complete"));
        scene.Click(Part(checklist, "PART_ExpandButton"));
        await scene.Until(() => checklist.IsExpanded && checklist.Bounds.Height == before);
        Assert.True(items[0].IsChecked);
    }

    [AvaloniaFact]
    public void StepperKeepsStatusAndCommandsInSyncAcrossBoundaries()
    {
        using var scene = new GalleryScenario("stepper");
        var steps = Assert.Single(scene.Controls<Steps>());
        var earlier = Command(scene, "Previous step");
        var next = Command(scene, "Next step");
        Assert.False(earlier.IsEnabled);
        scene.Click(next);
        Assert.Equal(1, steps.Current);
        Assert.Equal([StepsStatus.Finish, StepsStatus.Process, StepsStatus.Wait],
            steps.Items.Cast<StepsItem>().Select(item => item.EffectiveStatus));
        scene.Click(next);
        Assert.False(next.IsEnabled);
        Assert.True(scene.Shows("Step 3 of 3 · Publish"));
        scene.Click(earlier);
        Assert.True(scene.Shows("Step 2 of 3 · Review"));
        Assert.True(next.IsEnabled);
    }

    [AvaloniaFact]
    public void CookiePreferencesSeparateSavedAndCancelledEditsAndRestoreFocus()
    {
        using var scene = new GalleryScenario("cookie-consent");
        scene.Click(Command(scene, "Manage preferences"));
        var first = scene.Controls<ToggleSwitch>().ToArray();
        Assert.True(first[0].IsFocused);
        scene.Click(first[0]);
        scene.Click(Command(scene, "Save preferences"));
        Assert.True(scene.Shows("Analytics on · Personalization off"));
        var reopen = Command(scene, "Reopen preferences");
        Assert.True(reopen.IsFocused);
        scene.Click(reopen);
        Assert.True(first[0].IsChecked);
        Assert.False(first[1].IsChecked);
        scene.Click(first[1]);
        scene.Click(Command(scene, "Cancel changes"));
        scene.Click(reopen);
        Assert.True(first[0].IsChecked);
        Assert.False(first[1].IsChecked);
    }

    [AvaloniaFact]
    public async Task AnnouncementRotatesManuallyPausesAndStopsItsCountdownWhenDismissed()
    {
        using var scene = new GalleryScenario("announcement-bar");
        scene.Click(Command(scene, "Next announcement"));
        Assert.True(scene.Shows("Review closes in"));
        var counter = Assert.Single(scene.Controls<TextBlock>(), text => text.Text?.StartsWith("0") == true && text.Text.Length == 5);
        var before = counter.Text;
        await scene.Until(() => counter.Text != before);
        scene.Click(Command(scene, "Pause rotation"));
        Assert.True(Command(scene, "Resume rotation").IsEnabled);
        var dismiss = Command(scene, "Dismiss announcement");
        var bar = Assert.Single(dismiss.GetVisualAncestors().OfType<Border>(), item => item.ClipToBounds && item.Child is StackPanel);
        scene.Click(dismiss);
        await scene.Until(() => bar.Bounds.Height == 0);
        var onDismiss = counter.Text;
        var restore = Command(scene, "Restore announcements");
        Assert.True(restore.IsFocused);
        await Task.Delay(1100, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Equal(onDismiss, counter.Text);
        scene.Click(restore);
        Assert.True(bar.Bounds.Height > 0);
        Assert.NotEqual(onDismiss, counter.Text);
        scene.Window.NavigateToPage("start");
        scene.Flush();
        var onExit = counter.Text;
        await Task.Delay(1100, TestContext.Current.CancellationToken);
        scene.Flush();
        Assert.Equal(onExit, counter.Text);
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption));

    private static Control Part(Control parent, string name) =>
        Assert.Single(parent.GetVisualDescendants().OfType<Control>(), item => item.Name == name);
}
