using Avalonia;
using System.Collections.ObjectModel;
using AtomUI.Desktop.Controls;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using TextBlock = Avalonia.Controls.TextBlock;
using TreeView = AtomUI.Desktop.Controls.TreeView;
using TreeViewItem = AtomUI.Desktop.Controls.TreeViewItem;

namespace ThemeArcGallery.Features.Data;

internal static class DataShowcases
{
    internal static Control Tree(GalleryPreviewContext _)
    {
        var root = new TreeViewItem { Header = "Workspace", ItemKey = "workspace", IsExpanded = true };
        var design = new TreeViewItem { Header = "Design", ItemKey = "workspace/design" };
        design.Items.Add(new TreeViewItem { Header = "Review notes", ItemKey = "workspace/design/notes" });
        design.Items.Add(new TreeViewItem { Header = "Palette", ItemKey = "workspace/design/palette" });
        root.Items.Add(design);
        root.Items.Add(new TreeViewItem { Header = "Release draft", ItemKey = "workspace/release" });
        var tree = new TreeView { Width = 315, Height = 235, Items = { root } };
        var status = Status();
        tree.SelectionChanged += (_, _) =>
        {
            if (tree.SelectedItem is TreeViewItem node)
            {
                status.Text = $"Selected · {node.Header}";
            }
        };
        return Column(tree, status);
    }

    internal static Control Pager(GalleryPreviewContext _)
    {
        var pager = new Pagination { Total = 42, PageSize = 5, CurrentPage = 1 };
        var rows = new TextBlock();
        var toggle = new Button { Content = "Keep first 12 revisions" };
        toggle.Click += (_, _) =>
        {
            pager.Total = pager.Total == 42 ? 12 : 42;
            toggle.Content = pager.Total == 42 ? "Keep first 12 revisions" : "Restore all revisions";
            Refresh();
        };
        pager.GetObservable(Pagination.CurrentPageProperty).Subscribe(_ => Refresh());
        return Column(pager, rows, toggle);

        void Refresh()
        {
            var first = (pager.CurrentPage - 1) * pager.PageSize + 1;
            var end = Math.Min(pager.Total, first + pager.PageSize - 1);
            rows.Text = $"Revisions {first}–{end} of {pager.Total}";
        }
    }

    internal static Control Filters(GalleryPreviewContext _)
    {
        var source = new[]
        {
            ("Design review", true), ("Release checklist", false),
            ("Review notes", true), ("Published draft", false)
        };
        var text = new LineEdit { Width = 200, PlaceholderText = "Filter by title", IsAllowClear = true };
        var upcoming = new CheckBox { Content = "Pending only" };
        var apply = new Button { Content = "Apply filters" };
        var reset = new Button { Content = "Reset filters" };
        var rows = new ListBox { Width = 300, MaxHeight = 200 };
        var status = Status();
        apply.Click += (_, _) => ApplyFilters();
        text.EnterPressed += (_, args) => { ApplyFilters(); args.Handled = true; };
        reset.Click += (_, _) =>
        {
            text.Clear();
            upcoming.IsChecked = false;
            ApplyFilters();
            text.Focus();
        };
        ApplyFilters();
        return Column(new WrapPanel { ItemSpacing = 8, LineSpacing = 8, Children = { text, upcoming, apply, reset } }, status, rows);

        void ApplyFilters()
        {
            var query = text.Text?.Trim() ?? string.Empty;
            var results = source.Where(row => row.Item1.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                                              (upcoming.IsChecked != true || row.Item2))
                                .Select(row => row.Item1).ToArray();
            rows.ItemsSource = results;
            status.Text = results.Length == 1 ? "1 matching draft" : $"{results.Length} matching drafts";
        }
    }

    internal static Control Sortable(GalleryPreviewContext _)
    {
        var items = new ObservableCollection<ReviewRow>(
            Enumerable.Range(1, 96).Select(index => new ReviewRow($"DR-{index:D3}",
                new[] { "Atlas", "Beacon", "Cedar", "Delta" }[index % 4],
                new[] { "Ada", "Morgan", "Theo" }[index % 3], 30 + index % 23,
                index % 2 == 0 ? "Pending approval" : "Ready to publish")));
        var descriptor = DataGridLocalSourceDescriptor.For<ReviewRow>(row => DataGridRowKey.FromString(row.Id))
            .Field("id", row => row.Id)
            .Field("title", row => row.Title)
            .Field("owner", row => row.Owner)
            .Field("score", row => row.Score)
            .Field("status", row => row.Status);
        var grid = new DataGrid
        {
            Height = 315, MaxWidth = 640, HorizontalAlignment = HorizontalAlignment.Left,
            AutoGenerateColumns = false, IsReadOnly = true, CanUserSortColumns = true, LeftFrozenColumnCount = 1,
            SelectionMode = DataGridSelectionMode.Single, SelectTriggerType = DataGridSelectTriggerType.Row
        };
        grid.Columns.Add(TextColumn("ID", "id", 115));
        grid.Columns.Add(TextColumn("Title", "title", 170));
        grid.Columns.Add(TextColumn("Owner", "owner", 146));
        grid.Columns.Add(TextColumn("Score", "score", 94));
        grid.Columns.Add(TextColumn("Status", "status", 183));
        Bind(grid, items, descriptor);
        AutomationProperties.SetName(grid, "Sortable draft reviews");
        var status = Status();
        grid.SelectionChanged += (_, _) => status.Text = $"{grid.Selection.ExplicitKeys.Length} selected";
        return new StackPanel { Spacing = 8, Children = { grid, status } };
    }

    internal static Control TreeTable(GalleryPreviewContext context) => TreeTableExample.Create(context);

    internal static DataGridTextColumn TextColumn(string header, string field, double width) => new()
    {
        Header = header, FieldId = new DataGridFieldId(field), Width = new DataGridLength(width),
        Binding = new Binding(char.ToUpperInvariant(field[0]) + field[1..])
    };

    internal static void Bind<T>(DataGrid grid, ObservableCollection<T> rows, DataGridLocalSourceDescriptor<T> descriptor)
    {
        DataGridLocalSource<T>? source = null;
        grid.AttachedToVisualTree += (_, _) =>
        {
            source = DataGridLocalSource.Create(rows, descriptor);
            grid.ItemsSource = source;
        };
        grid.DetachedFromVisualTree += (_, _) =>
        {
            grid.ItemsSource = null;
            source?.Dispose();
            source = null;
        };
    }

    private sealed record ReviewRow(string Id, string Title, string Owner, int Score, string Status);

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }
}
