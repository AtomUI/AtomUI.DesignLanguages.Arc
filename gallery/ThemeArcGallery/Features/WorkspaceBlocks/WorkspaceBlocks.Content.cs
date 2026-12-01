using System.Collections.ObjectModel;
using System.Globalization;
using ArcDesktopExamples;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using ThemeArcGallery.Features.Data;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.WorkspaceBlocks;

internal static partial class WorkspaceBlocks
{
    internal static Control Header(GalleryPreviewContext _)
    {
        int[] totals = [26, 17];
        var tabs = new Segmented { ItemsSource = new[] { "Drafts · 26", "Review · 17" }, SelectedIndex = 0 };
        var title = new TextBlock { Text = "Editorial workspace", FontWeight = FontWeight.SemiBold, FontSize = 21 };
        var hero = new StackPanel { Name = "WorkspaceExpandedHeader", Spacing = 8 };
        var members = new AvatarGroup { MaxDisplayCount = 2 };
        members.Children.Add(new AtomUI.Controls.Avatar { Text = "AS" });
        members.Children.Add(new AtomUI.Controls.Avatar { Text = "ML" });
        members.Children.Add(new AtomUI.Controls.Avatar { Text = "TP" });
        AutomationProperties.SetName(members, "3 editorial reviewers");
        var number = new ArcRollingNumber { FontSize = 24, FontWeight = FontWeight.SemiBold };
        number.Bind(ArcRollingNumber.ForegroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorText));
        var label = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        var progress = new ProgressBar { Width = 180, Maximum = 26, IsProgressInfoVisible = false };
        hero.Children.Add(Row(members, number, label));
        hero.Children.Add(progress);
        var status = Status();
        var rows = new StackPanel { Spacing = 7, Margin = new Thickness(2, 6, 13, 6) };
        var viewport = new ScrollViewer
        {
            Name = "WorkspaceContentViewport", Content = rows, VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var header = new StackPanel { Spacing = 7, Children = { title, tabs, hero, status }, Margin = new Thickness(9, 8, 9, 5) };
        var frame = new Grid { Height = 398, Width = 498, RowDefinitions = new RowDefinitions("Auto,*"), Children = { header, viewport } };
        Grid.SetRow(viewport, 1);
        var lastCount = 0;
        viewport.GetObservable(ScrollViewer.OffsetProperty).Subscribe(offset => hero.IsVisible = offset.Y < 52);
        tabs.SelectionChanged += (_, _) => Refresh();
        Refresh();
        return frame;

        void Refresh()
        {
            var index = Math.Clamp(tabs.SelectedIndex, 0, totals.Length - 1);
            var count = totals[index];
            var section = index == 0 ? "Drafts" : "Review";
            status.Text = $"{section} · {count} items";
            number.Show(count.ToString(CultureInfo.InvariantCulture), count.CompareTo(lastCount));
            lastCount = count;
            label.Text = index == 0 ? "drafts in the workspace" : "awaiting review";
            progress.Value = count;
            rows.Children.Clear();
            for (var item = 1; item <= count; item++)
            {
                var row = new Border
                {
                    Child = new TextBlock { Text = $"{(index == 0 ? "Draft" : "Review")} {item:00}" },
                    Padding = new Thickness(9), CornerRadius = new CornerRadius(5)
                };
                row.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
                rows.Children.Add(row);
            }
        }
    }

    internal static Control EmptyStates(GalleryPreviewContext _)
    {
        var states = new[]
        {
            new Recovery("Drafts", "No drafts", "Create a first draft for the review queue.", "Create draft",
                "Draft created", "Release notes", () => new InboxOutlined()),
            new Recovery("Search", "No matching drafts", "Clear the current filter to see your drafts again.", "Clear filters",
                "Filters cleared", "Design review", () => new FileSearchOutlined()),
            new Recovery("Activity", "Activity could not load", "Try the local activity request again.", "Retry activity",
                "Activity loaded", "Review requested", () => new ExclamationCircleOutlined()),
            new Recovery("Offline", "Workspace offline", "Reconnect the demo workspace to view its most recent entry.", "Reconnect",
                "Workspace reconnected", "Latest workspace update", () => new CloudOutlined())
        };
        var selector = new Segmented { ItemsSource = states.Select(state => state.Mode).ToArray(), SelectedIndex = 0 };
        var host = new ContentControl { MinWidth = 380 };
        selector.SelectionChanged += (_, _) => ShowState();
        ShowState();
        return Column(selector, host);

        void ShowState()
        {
            var selected = states[Math.Clamp(selector.SelectedIndex, 0, states.Length - 1)];
            var icon = selected.Artwork();
            icon.Width = 48;
            icon.Height = 48;
            var restore = Command(selected.Action);
            var empty = new Empty
            {
                Image = icon, Footer = restore,
                Description = new StackPanel
                {
                    Spacing = 6,
                    Children =
                    {
                        new TextBlock { Text = selected.Title, FontWeight = FontWeight.SemiBold, TextAlignment = TextAlignment.Center },
                        new TextBlock { Text = selected.Detail, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center }
                    }
                }
            };
            restore.Click += (_, _) =>
            {
                var again = Command("Reset this example");
                again.Click += (_, _) =>
                {
                    host.Content = empty;
                    host.UpdateLayout();
                    restore.Focus();
                };
                host.Content = Column(new TextBlock { Text = selected.Result, FontWeight = FontWeight.SemiBold },
                    new ListBox { Width = 375, ItemsSource = new[] { selected.Entry } }, again);
                host.UpdateLayout();
                again.Focus();
            };
            host.Content = empty;
        }
    }

    internal static Control Table(GalleryPreviewContext _)
    {
        var names = new[]
        {
            "Reviewers", "Private projects", "Approval rules", "Draft history", "Email notices", "Summary export",
            "Reviewer notes", "Tags", "Design fields", "Revision labels", "Hosted previews", "Workspace themes",
            "Duplicated drafts", "Saved filters", "Review calendar", "Activity history", "Rich text export",
            "Pinned sections", "Team reports", "Audit trail", "Cover library", "Data import", "Review limits", "Version archive"
        };
        var rows = new ObservableCollection<ComparisonRow>(names.Select((name, index) =>
            new ComparisonRow($"resource-{index:D2}", name, index % 3 == 1 ? "Limited" : "Included",
                index % 4 == 2 ? "Advanced" : "Included", "Advanced")));
        var descriptor = DataGridLocalSourceDescriptor.For<ComparisonRow>(row => DataGridRowKey.FromString(row.Id))
            .Field("feature", row => row.Feature).Field("starter", row => row.Starter)
            .Field("team", row => row.Team).Field("studio", row => row.Studio);
        var grid = new DataGrid
        {
            Height = 280, MaxWidth = 570, MinWidth = 395, HorizontalAlignment = HorizontalAlignment.Stretch,
            AutoGenerateColumns = false, IsReadOnly = true, CanUserSortColumns = false, LeftFrozenColumnCount = 1
        };
        grid.Columns.Add(DataShowcases.TextColumn("Capability", "feature", 160));
        grid.Columns.Add(DataShowcases.TextColumn("Starter", "starter", 153));
        grid.Columns.Add(new DataGridTemplateColumn
        {
            Header = Highlight("Team", "RecommendedHeader"), FieldId = new DataGridFieldId("team"),
            Width = new DataGridLength(154), HeaderContentHorizontalAlignment = HorizontalAlignment.Stretch,
            CellTemplate = new FuncDataTemplate<ComparisonRow>((row, _) => row is null ? null
                : Highlight(row.Team, "RecommendedCell"))
        });
        grid.Columns.Add(DataShowcases.TextColumn("Studio", "studio", 179));
        DataShowcases.Bind(grid, rows, descriptor);
        AutomationProperties.SetName(grid, "Feature comparison by plan");
        return new Grid { Children = { grid } };

        static Border Highlight(string text, string name)
        {
            var cell = new Border
            {
                Name = name, Child = new TextBlock { Text = text }, Padding = new Thickness(9, 3),
                VerticalAlignment = VerticalAlignment.Stretch, HorizontalAlignment = HorizontalAlignment.Stretch
            };
            cell.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
            return cell;
        }
    }

    private sealed record Recovery(string Mode, string Title, string Detail, string Action, string Result, string Entry,
                                   Func<PathIcon> Artwork);

    private sealed record ComparisonRow(string Id, string Feature, string Starter, string Team, string Studio);
}
