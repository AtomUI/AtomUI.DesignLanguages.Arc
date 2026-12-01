using ArcDesktopExamples;
using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;
using ToggleSwitch = AtomUI.Desktop.Controls.ToggleSwitch;

namespace ThemeArcGallery.Tests;

public sealed class ArcWorkspaceBlocksTests
{
    [AvaloniaFact]
    public async Task PlanComparisonUpdatesAllPricesAndMovesTheSelectedColumn()
    {
        using var scene = new GalleryScenario("plan-comparison");
        var yearly = Assert.Single(scene.Controls<ToggleSwitch>());
        var plans = Assert.Single(scene.Controls<Segmented>());
        Assert.True(scene.Shows("$12.00"));
        Assert.True(scene.Shows("$24.00"));
        Assert.True(scene.Shows("$42.00"));
        Assert.True(scene.Shows("Team selected · $24.00 billed monthly"));
        scene.Click(yearly);
        Assert.True(scene.Shows("$9.60"));
        Assert.True(scene.Shows("$19.20"));
        Assert.True(scene.Shows("$33.60"));
        Assert.True(scene.Shows("Team selected · $230.40 billed yearly"));
        Select(scene, plans, 2);
        await IndicatorAt(scene, plans, 2);
        var active = Assert.Single(scene.Controls<Border>(), control => AutomationProperties.GetName(control) == "Studio comparison column");
        Assert.Equal(3, Grid.GetColumn(active));
        Assert.True(scene.Shows("Studio selected · $403.20 billed yearly"));
    }

    [AvaloniaFact]
    public async Task ChangelogFiltersByTypeAndCopiesTheOpenedVersion()
    {
        using var scene = new GalleryScenario("changelog-feed");
        var filter = Assert.Single(scene.Controls<Segmented>());
        Assert.True(scene.Shows("December 2026"));
        Select(scene, filter, 2);
        Assert.False(scene.Shows("December 2026"));
        Assert.True(scene.Shows("November 2026"));
        Assert.True(scene.Shows("October 2026"));
        var entry = Assert.Single(scene.Controls<Expander>(), tile => Equals(tile.Header, "Version 1.2.1 · Fixes"));
        var disclosure = Assert.Single(entry.GetVisualDescendants().OfType<Control>(), child => child.Name == "PART_ExpandButton");
        scene.Click(disclosure);
        await scene.Until(() => FileCopy() is { Bounds.Height: > 0 } ready &&
                                scene.Window.InputHitTest(scene.Center(ready)) is Visual hit &&
                                hit.GetSelfAndVisualAncestors().Contains(ready));
        scene.Click(FileCopy()!);
        await scene.Until(() => scene.Shows("Copied version 1.2.1"));
        var copied = await scene.Window.Clipboard!.TryGetTextAsync();
        Assert.Equal("Version 1.2.1\nNovember 2026\nCorrected focus restoration after closing an inspector.", copied);
        Select(scene, filter, 0);
        Assert.True(entry.IsExpanded);
        Assert.True(scene.Shows("December 2026"));

        Button? FileCopy() => scene.Controls<Button>().FirstOrDefault(button =>
            Equals(button.Content, "Copy version 1.2.1") && button.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task HeaderCompactsOnRealInnerScrollAndPreservesTheActiveTab()
    {
        using var scene = new GalleryScenario("page-header");
        var hero = Assert.Single(scene.Controls<StackPanel>(), item => item.Name == "WorkspaceExpandedHeader");
        var viewport = Assert.Single(scene.Controls<ScrollViewer>(), item => item.Name == "WorkspaceContentViewport");
        var tabs = Assert.Single(scene.Controls<Segmented>());
        var count = Assert.Single(scene.Controls<ArcRollingNumber>());
        var initialHeight = viewport.Bounds.Height;
        Assert.True(hero.IsVisible);
        Assert.Equal("26", count.DisplayText);
        scene.Window.MouseWheel(scene.Center(viewport), new Vector(0, -4));
        await scene.Until(() => viewport.Offset.Y >= 52 && !hero.IsVisible);
        Assert.True(viewport.Bounds.Height > initialHeight);
        Assert.True(scene.Shows("Drafts · 26 items"));
        Select(scene, tabs, 1);
        await IndicatorAt(scene, tabs, 1);
        Assert.Equal("17", count.DisplayText);
        Assert.Equal(1, tabs.SelectedIndex);
        Assert.True(scene.Shows("Review · 17 items"));
        scene.Window.MouseWheel(scene.Center(viewport), new Vector(0, 12));
        await scene.Until(() => viewport.Offset.Y == 0 && hero.IsVisible);
        await IndicatorAt(scene, tabs, 1);
        Assert.Equal(1, tabs.SelectedIndex);
        Assert.Equal("17", count.DisplayText);
    }

    [AvaloniaFact]
    public async Task EmptyVariantsKeepDistinctIllustrationsAndRestoreTheirOwnData()
    {
        using var scene = new GalleryScenario("empty-states");
        var selector = Assert.Single(scene.Controls<Segmented>());
        var pictures = new HashSet<Type>();
        var titles = new[] { "No drafts", "No matching drafts", "Activity could not load", "Workspace offline" };
        var actions = new[] { "Create draft", "Clear filters", "Retry activity", "Reconnect" };
        var receipts = new[] { "Draft created", "Filters cleared", "Activity loaded", "Workspace reconnected" };
        var records = new[] { "Release notes", "Design review", "Review requested", "Latest workspace update" };
        for (var index = 0; index < titles.Length; index++)
        {
            if (index != 0)
            {
                Select(scene, selector, index);
            }
            await IndicatorAt(scene, selector, index);
            var empty = Assert.Single(scene.Controls<Empty>());
            Assert.True(pictures.Add(empty.Image!.GetType()));
            Assert.True(scene.Shows(titles[index]));
            scene.Click(Command(scene, actions[index]));
            Assert.True(scene.Shows(receipts[index]));
            Assert.True(scene.Shows(records[index]));
            scene.Click(Command(scene, "Reset this example"));
            Assert.True(Command(scene, actions[index]).IsFocused);
        }
    }

    [AvaloniaFact]
    public async Task ComparisonGridMaintainsHighlightedColumnAlignmentAtNarrowWidth()
    {
        using var scene = new GalleryScenario("comparison-table", width: 790, height: 800);
        var grid = Assert.Single(scene.Controls<DataGrid>());
        await scene.Until(() => Header() is not null && Text(scene, "Reviewers") is not null);
        var frozen = Text(scene, "Capability")!;
        var position = frozen.TranslatePoint(default, scene.Window)!.Value;
        Assert.True(grid.Bounds.Width < 570);
        var last = DataGridRowKey.FromString("resource-23");
        Assert.True(await grid.ScrollIntoViewAsync(last, grid.Columns[^1], TestContext.Current.CancellationToken));
        await scene.Until(() => Text(scene, "Version archive") is not null && Text(scene, "Studio") is not null);
        Assert.Equal(position.X, Text(scene, "Capability")!.TranslatePoint(default, scene.Window)!.Value.X, 0);
        Assert.Equal(position.Y, Text(scene, "Capability")!.TranslatePoint(default, scene.Window)!.Value.Y, 0);
        Assert.True(await grid.ScrollIntoViewAsync(last, grid.Columns[2], TestContext.Current.CancellationToken));
        await scene.Until(() => Header() is not null && HighlightedAtEnd() is not null);
        var cell = HighlightedAtEnd()!;
        Assert.Equal(ColumnX(Header()!), ColumnX(cell), 1);
        Assert.NotNull(cell.Background);
        Assert.Equal(Header()!.Background, cell.Background);

        Border? Header() => scene.Controls<Border>().FirstOrDefault(item => item.Name == "RecommendedHeader" && item.IsEffectivelyVisible);

        Border? HighlightedAtEnd() => Text(scene, "Version archive")?.GetVisualAncestors().OfType<DataGridRow>().FirstOrDefault()
            ?.GetVisualDescendants().OfType<Border>().FirstOrDefault(item => item.Name == "RecommendedCell" && item.IsEffectivelyVisible);

        double ColumnX(Border item) => item.TranslatePoint(default, scene.Window)!.Value.X;
    }

    private static void Select(GalleryScenario scene, Segmented selector, int index) =>
        scene.Click(selector.GetVisualDescendants().OfType<SegmentedItem>().ElementAt(index));

    private static Task IndicatorAt(GalleryScenario scene, Segmented selector, int index)
    {
        var selected = selector.GetVisualDescendants().OfType<SegmentedItem>().ElementAt(index);
        var thumb = Assert.Single(selector.GetVisualDescendants().OfType<SegmentedThumb>());
        return scene.Until(() => Math.Abs(scene.Center(selected).X -
            thumb.TranslatePoint(thumb.ThumbBounds.Center, scene.Window)!.Value.X) <= 1.5);
    }

    private static Button Command(GalleryScenario scene, string caption) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, caption) && item.IsEffectivelyVisible);

    private static TextBlock? Text(GalleryScenario scene, string label) =>
        scene.Controls<TextBlock>().FirstOrDefault(item => item.Text == label && item.IsEffectivelyVisible);
}
