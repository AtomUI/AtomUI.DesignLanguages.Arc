using System.Collections.ObjectModel;
using System.Diagnostics;
using ThemeArcGallery.Features.Data;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using TextBlock = Avalonia.Controls.TextBlock;
using TreeView = AtomUI.Desktop.Controls.TreeView;
using TreeViewItem = AtomUI.Desktop.Controls.TreeViewItem;

namespace ThemeArcGallery.Tests;

public sealed class ArcDataShowcaseTests
{
    [AvaloniaFact]
    public async Task TreeKeyboardTargetsTheSameNodesAcrossCollapseAndExpansion()
    {
        using var scene = new GalleryScenario("tree-view");
        var tree = Assert.Single(scene.Controls<TreeView>());
        var branch = Node(scene, "Design");
        scene.Click(Label(scene, "Design")!);
        Assert.True(tree.IsKeyboardFocusWithin);
        scene.Press(PhysicalKey.ArrowRight);
        await scene.Until(() => branch.IsExpanded);
        var leaf = Node(scene, "Review notes");
        var title = Assert.Single(leaf.GetVisualDescendants().OfType<TextBlock>(), label => label.Text == "Review notes");
        await scene.Until(() => scene.Window.InputHitTest(scene.Center(title)) is Visual hit &&
            hit.GetVisualAncestors().Prepend(hit).OfType<TreeViewItem>().FirstOrDefault() == leaf);
        scene.Click(title);
        var selected = Assert.IsType<TreeViewItem>(tree.SelectedItem);
        Assert.Equal(leaf.ItemKey, selected.ItemKey);
        Assert.Equal("workspace/design/notes", leaf.ItemKey!.Value.Value);
        scene.Click(Label(scene, "Design")!);
        scene.Press(PhysicalKey.ArrowLeft);
        await scene.Until(() => !branch.IsExpanded);
        scene.Press(PhysicalKey.ArrowRight);
        await scene.Until(() => branch.IsExpanded);
        Assert.Same(leaf, Node(scene, "Review notes"));
    }

    [AvaloniaFact]
    public async Task PaginationMovesByActualPageItemsAndClampsWhenTotalDrops()
    {
        using var scene = new GalleryScenario("pagination");
        var pager = Assert.Single(scene.Controls<Pagination>());
        Assert.Equal(1, pager.CurrentPage);
        Assert.True(scene.Shows("Revisions 1–5 of 42"));
        var next = Assert.Single(pager.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "2" && text.IsEffectivelyVisible);
        scene.Click(next);
        await scene.Until(() => pager.CurrentPage == 2);
        var last = Assert.Single(pager.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "9" && text.IsEffectivelyVisible);
        scene.Click(last);
        await scene.Until(() => pager.CurrentPage == 9);
        Assert.True(scene.Shows("Revisions 41–42 of 42"));
        scene.Click(Command(scene, "Keep first 12 revisions"));
        await scene.Until(() => pager.CurrentPage == 3);
        Assert.True(scene.Shows("Revisions 11–12 of 12"));
    }

    [AvaloniaFact]
    public void ToolbarAppliesBothFiltersAndResetsTheRealResults()
    {
        using var scene = new GalleryScenario("filter-toolbar");
        var list = Assert.Single(scene.Controls<ListBox>());
        var editor = Assert.Single(scene.Controls<LineEdit>());
        Assert.Equal(4, list.Items.Count);
        Assert.True(editor.Focus());
        scene.Type("draft");
        scene.Click(Assert.Single(scene.Controls<CheckBox>()));
        scene.Click(Command(scene, "Apply filters"));
        Assert.Empty(list.Items);
        Assert.True(scene.Shows("0 matching drafts"));
        scene.Click(Command(scene, "Reset filters"));
        Assert.Equal(4, list.Items.Count);
        Assert.True(editor.IsFocused);
    }

    [AvaloniaFact]
    public async Task SortableTableKeepsTheSelectedKeyAndFrozenHeaderThroughRecycling()
    {
        using var scene = new GalleryScenario("sortable-data-table");
        var grid = Assert.Single(scene.Controls<DataGrid>());
        await scene.Until(() => Label(scene, "DR-005") is not null);
        var idHeader = Label(scene, "ID")!;
        var left = idHeader.TranslatePoint(default, scene.Window)!.Value.X;
        var row = Label(scene, "DR-005")!.GetVisualAncestors().OfType<DataGridRow>().First();
        scene.Click(Label(scene, "DR-005")!);
        var key = DataGridRowKey.FromString("DR-005");
        Assert.Contains(key, grid.Selection.ExplicitKeys);
        Assert.True(row.IsSelected);

        scene.Click(Label(scene, "Title")!);
        await scene.Until(() => grid.Columns[1].SortState.Direction.HasValue);
        Assert.Contains(key, grid.Selection.ExplicitKeys);
        Assert.True(await grid.ScrollIntoViewAsync(DataGridRowKey.FromString("DR-095"), grid.Columns[^1],
            TestContext.Current.CancellationToken));
        await scene.Until(() => Label(scene, "DR-095") is not null && Label(scene, "Status") is not null);
        Assert.Equal(left, Label(scene, "ID")!.TranslatePoint(default, scene.Window)!.Value.X, 0);
        Assert.Equal(left, Label(scene, "DR-095")!.TranslatePoint(default, scene.Window)!.Value.X, 0);
        Assert.Null(Label(scene, "DR-005"));
        Assert.Contains(key, grid.Selection.ExplicitKeys);
        Assert.InRange(grid.GetVisualDescendants().OfType<DataGridRow>().Count(), 1, 30);
        Assert.True(await grid.ScrollIntoViewAsync(key, grid.Columns[0], TestContext.Current.CancellationToken));
        await scene.Until(() => Label(scene, "DR-005")?.GetVisualAncestors().OfType<DataGridRow>().FirstOrDefault()?.IsSelected == true);
    }

    [AvaloniaFact]
    public async Task LargeTableKeepsRealizedRowsBoundedAndReleasesItsSourceOnDetach()
    {
        const int rowCount = 4096;
        var items = new ObservableCollection<LargeTableRow>(
            Enumerable.Range(1, rowCount).Select(index => new LargeTableRow($"DR-{index:0000}")));
        var descriptor = DataGridLocalSourceDescriptor.For<LargeTableRow>(row => DataGridRowKey.FromString(row.Id))
            .Field("id", row => row.Id);
        var grid = new DataGrid { Height = 180, AutoGenerateColumns = false, IsReadOnly = true };
        grid.Columns.Add(DataShowcases.TextColumn("ID", "id", 115));
        DataShowcases.Bind(grid, items, descriptor);
        var timer = Stopwatch.StartNew();
        using (var host = new ArcTestWindow(grid, 1, new AtomUI.Desktop.Controls.Window()))
        {
            var initial = timer.ElapsedMilliseconds;
            Assert.InRange(RealizedCount(), 1, 30);
            Assert.True(grid.Focus());
            foreach (var (key, id) in new[] { (PhysicalKey.End, "DR-4096"), (PhysicalKey.Home, "DR-0001") })
            {
                timer.Restart();
                host.Window.KeyPressQwerty(key, RawInputModifiers.Control);
                host.Window.KeyReleaseQwerty(key, RawInputModifiers.Control);
                while (!Shows(id) && timer.Elapsed < TimeSpan.FromSeconds(2))
                {
                    await Task.Delay(16, TestContext.Current.CancellationToken);
                    host.FlushLayout();
                }
                Assert.True(Shows(id), id);
                var realized = RealizedCount();
                Assert.InRange(realized, 1, 30);
                TestContext.Current.TestOutputHelper?.WriteLine(
                    $"rows={rowCount}; realized={realized}; target={id}; initial={initial} ms; seek={timer.ElapsedMilliseconds} ms");
            }
        }
        Assert.Null(grid.ItemsSource);

        bool Shows(string id) => grid.GetVisualDescendants().OfType<TextBlock>().Any(text => text.Text == id);

        int RealizedCount() => grid.GetVisualDescendants().OfType<DataGridRow>().Count();
    }

    private sealed record LargeTableRow(string Id);

    [AvaloniaFact]
    public async Task TreeTableLoadsOnceAndRetainsChecksThroughSortAndCollapse()
    {
        using var scene = new GalleryScenario("tree-table");
        await scene.Until(() => FindNamed<Button>(scene, "Expand or collapse Design") is not null);
        Assert.Null(FindNamed<CheckBox>(scene, "Select Icons"));
        scene.Click(FindNamed<Button>(scene, "Expand or collapse Design")!);
        await scene.Until(() => FindNamed<CheckBox>(scene, "Select Icons") is not null);
        scene.Click(FindNamed<CheckBox>(scene, "Select Icons")!);
        await scene.Until(() => FindNamed<CheckBox>(scene, "Select Design")?.IsChecked is null &&
            FindNamed<CheckBox>(scene, "Select Icons")?.IsChecked == true);
        var sort = Command(scene, "Sort Z–A");
        scene.Click(sort);
        Assert.Equal("Sort A–Z", sort.Content);
        await scene.Until(() => Label(scene, "Review notes") is { } notes &&
            Label(scene, "Icons") is { } icons && scene.Center(notes).Y < scene.Center(icons).Y);
        const string expandName = "Expand or collapse Design";
        await scene.Until(() => FindNamed<Button>(scene, expandName) is { } ready && Hits(scene, ready));
        var expand = FindNamed<Button>(scene, expandName)!;
        var model = Assert.IsType<ThemeArcGallery.Features.Data.TreeTableExample.TreeRow>(
            expand.GetVisualAncestors().OfType<DataGridRow>().First().DataContext);
        scene.Click(expand);
        await scene.Until(() => FindNamed<CheckBox>(scene, "Select Icons") is null);
        Assert.False(model.Expanded);
        Assert.True(Assert.Single(model.Children!, child => child.Name == "Icons").Checked);
        await scene.Until(() => FindNamed<Button>(scene, expandName) is { } ready && Hits(scene, ready));
        scene.Click(FindNamed<Button>(scene, expandName)!);
        Assert.True(model.Expanded);
        var grid = Assert.Single(scene.Controls<DataGrid>());
        await scene.Until(() => FindNamed<CheckBox>(scene, "Select Palette") is not null);
        scene.Window.MouseWheel(scene.Center(grid), new Vector(0, -4));
        await scene.Until(() => FindNamed<CheckBox>(scene, "Select Icons")?.IsChecked == true);
        Assert.Null(model.Checked);
    }

    private static TreeViewItem Node(GalleryScenario scene, string name) =>
        Assert.Single(scene.Controls<TreeViewItem>(), item => Equals(item.Header, name));

    private static Button Command(GalleryScenario scene, string text) =>
        Assert.Single(scene.Controls<Button>(), item => Equals(item.Content, text));

    private static TextBlock? Label(GalleryScenario scene, string text) =>
        scene.Controls<TextBlock>().FirstOrDefault(item => item.IsEffectivelyVisible && item.Text == text);

    private static T? FindNamed<T>(GalleryScenario scene, string name) where T : Control =>
        scene.Controls<T>().FirstOrDefault(item => item.IsEffectivelyVisible && AutomationProperties.GetName(item) == name);

    private static bool Hits(GalleryScenario scene, Control target) =>
        scene.Window.InputHitTest(scene.Center(target)) is Visual hit && (hit == target || target.IsVisualAncestorOf(hit));
}
