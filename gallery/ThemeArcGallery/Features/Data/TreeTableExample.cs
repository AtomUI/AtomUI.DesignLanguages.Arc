using System.Collections.ObjectModel;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using ReactiveUI;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Data;

internal static class TreeTableExample
{
    internal static Control Create(GalleryPreviewContext context)
    {
        var roots = new[]
        {
            new TreeRow("design", "Design", null, ["Palette", "Review notes", "Icons"]),
            new TreeRow("release", "Release", null, ["Review notes", "Checklist", "Publish notes"])
        };
        var visible = new ObservableCollection<TreeRow>();
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        var descending = false;
        var sort = new Button { Content = "Sort Z–A", HorizontalAlignment = HorizontalAlignment.Left };
        var descriptor = DataGridLocalSourceDescriptor.For<TreeRow>(row => DataGridRowKey.FromString(row.Id))
            .Field("name", row => row.Name)
            .Field("kind", row => row.Parent is null ? "Folder" : "Draft");
        var grid = new DataGrid
        {
            Width = 530, Height = 290, HorizontalAlignment = HorizontalAlignment.Left,
            AutoGenerateColumns = false, IsReadOnly = true, CanUserSortColumns = false,
            SelectionMode = DataGridSelectionMode.None
        };
        AutomationProperties.SetName(grid, "Draft tree table");
        grid.Columns.Add(new DataGridTemplateColumn
        {
            Header = "Draft", Width = new DataGridLength(300),
            CellTemplate = new FuncDataTemplate<TreeRow>((row, _) => RowBody(row!))
        });
        grid.Columns.Add(DataShowcases.TextColumn("Kind", "kind", 130));
        DataShowcases.Bind(grid, visible, descriptor);
        sort.Click += (_, _) =>
        {
            descending = !descending;
            sort.Content = descending ? "Sort A–Z" : "Sort Z–A";
            Project();
        };
        Project();
        return new StackPanel { Spacing = 9, Children = { sort, grid, status } };

        Control RowBody(TreeRow row)
        {
            var state = new CheckBox { IsThreeState = row.Parent is null };
            AutomationProperties.SetName(state, $"Select {row.Name}");
            state.Bind(CheckBox.IsCheckedProperty, new Binding(nameof(TreeRow.Checked)) { Source = row, Mode = BindingMode.OneWay });
            state.Click += (_, _) => Check(row);
            var label = new TextBlock { Text = row.Name, VerticalAlignment = VerticalAlignment.Center };
            var content = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8,
                Margin = new Thickness(row.Parent is null ? 0 : 28, 0, 0, 0) };
            if (row.Parent is null)
            {
                var expand = new Button { MinWidth = 32 };
                AutomationProperties.SetName(expand, $"Expand or collapse {row.Name}");
                expand.Bind(Button.ContentProperty, new Binding(nameof(TreeRow.ExpansionLabel)) { Source = row });
                expand.Click += async (_, _) => await Toggle(row);
                content.Children.Add(expand);
            }
            content.Children.Add(state);
            content.Children.Add(label);
            return content;
        }

        async Task Toggle(TreeRow root)
        {
            root.Expanded = !root.Expanded;
            if (root.Expanded && root.Children is null && !root.Loading)
            {
                root.Loading = true;
                status.Text = $"Loading {root.Name}";
                try
                {
                    await Task.Delay(170, context.Cancellation);
                    root.Children = root.ChildNames.Select((name, index) => new TreeRow($"{root.Id}/{index}", name, root, [])
                    {
                        Checked = root.Checked == true
                    }).ToArray();
                    UpdateStatus();
                }
                catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
                {
                    return;
                }
                finally
                {
                    root.Loading = false;
                }
            }
            Project();
        }

        void Check(TreeRow row)
        {
            row.Checked = row.Checked != true;
            if (row.Children is { } children)
            {
                foreach (var child in children)
                {
                    child.Checked = row.Checked;
                }
            }
            if (row.Parent is { Children: { } siblings } parent)
            {
                var checkedCount = siblings.Count(item => item.Checked == true);
                parent.Checked = checkedCount == 0 ? false : checkedCount == siblings.Length ? true : null;
            }
            UpdateStatus();
        }

        void UpdateStatus()
        {
            var count = roots.Where(root => root.Children is not null).SelectMany(root => root.Children!)
                .Count(row => row.Checked == true);
            status.Text = $"{count} loaded drafts selected";
        }

        IEnumerable<TreeRow> Order(IEnumerable<TreeRow> rows) => descending
            ? rows.OrderByDescending(row => row.Name, StringComparer.OrdinalIgnoreCase)
            : rows.OrderBy(row => row.Name, StringComparer.OrdinalIgnoreCase);

        void Project()
        {
            var sorted = Order(roots).SelectMany(root =>
                root.Expanded && root.Children is { } children ? Order(children).Prepend(root) : [root]).ToArray();
            for (var index = 0; index < sorted.Length; index++)
            {
                var current = visible.IndexOf(sorted[index]);
                if (current < 0)
                {
                    visible.Insert(index, sorted[index]);
                }
                else if (current != index)
                {
                    visible.Move(current, index);
                }
            }
            while (visible.Count > sorted.Length)
            {
                visible.RemoveAt(visible.Count - 1);
            }
        }
    }

    internal sealed class TreeRow(string id, string name, TreeRow? parent, string[] childNames) : ReactiveObject
    {
        private bool? _checked = false;
        private bool _expanded;
        private bool _loading;

        public string Id { get; } = id;
        public string Name { get; } = name;
        public string Kind => Parent is null ? "Folder" : "Draft";
        public TreeRow? Parent { get; } = parent;
        public string[] ChildNames { get; } = childNames;
        public TreeRow[]? Children { get; set; }
        public string ExpansionLabel => Loading ? "…" : Expanded ? "−" : "+";

        public bool? Checked
        {
            get => _checked;
            set => this.RaiseAndSetIfChanged(ref _checked, value);
        }

        public bool Expanded
        {
            get => _expanded;
            set
            {
                this.RaiseAndSetIfChanged(ref _expanded, value);
                this.RaisePropertyChanged(nameof(ExpansionLabel));
            }
        }

        public bool Loading
        {
            get => _loading;
            set
            {
                this.RaiseAndSetIfChanged(ref _loading, value);
                this.RaisePropertyChanged(nameof(ExpansionLabel));
            }
        }
    }
}
