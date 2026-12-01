using System.Text.Json;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;
using TextBox = Avalonia.Controls.TextBox;
using TreeView = AtomUI.Desktop.Controls.TreeView;
using TreeViewItem = AtomUI.Desktop.Controls.TreeViewItem;

namespace ThemeArcGallery.Features.Documents;

internal static partial class DocumentShowcases
{
    internal const string CodeSample = """
        const string status = "ready";
        if (status == "ready")
        {
            Console.WriteLine("Draft review ready");
        }
        """;

    internal static Control Code(GalleryPreviewContext context)
    {
        var copy = Command("Copy snippet");
        var status = Status();
        var code = new TextArea
        {
            Text = CodeSample, FontFamily = ArcTypography.Code, IsReadOnly = true,
            Lines = 5, TextWrapping = TextWrapping.NoWrap, MinWidth = 365
        };
        AutomationProperties.SetName(code, "C# example");
        copy.Click += async (_, _) => await CopyAsync(context, CodeSample, status, "Snippet copied");
        return Column(Commands(new TextBlock { Text = "C#", VerticalAlignment = VerticalAlignment.Center }, copy), code, status);
    }

    internal static Control Json(GalleryPreviewContext context)
    {
        using var document = JsonDocument.Parse("""
            {
              "workspace": {
                "title": "Editorial desk",
                "review": { "owner": "Morgan", "status": "in progress" },
                "changes": [
                  "brief", "goals", "outline", "copy", "art", "spacing", "type", "contrast",
                  "screens", "table", "links", "legal", "comments", "handoff", "release", "archive"
                ]
              }
            }
            """);
        var root = JsonEntry.Create("Document", "", document.RootElement.Clone());
        var array = root.Children[0].Children.Single(entry => entry.Name == "changes");
        var search = new LineEdit { Width = 245, PlaceholderText = "Find a key, value, or path" };
        var find = Command("Find in JSON");
        var tree = new TreeView { Height = 240, MinWidth = 365 };
        var earlier = Command("Previous JSON page");
        var later = Command("Next JSON page");
        var copyValue = Command("Copy JSON value");
        var copyPath = Command("Copy JSON path");
        var pageStatus = Status();
        var selectionStatus = Status();
        var serviceStatus = Status();
        var entries = new Dictionary<string, TreeViewItem>(StringComparer.Ordinal);
        JsonEntry? selected = null;
        const int pageSize = 6;
        var page = 0;
        var lastPage = (array.Children.Count - 1) / pageSize;

        tree.SelectionChanged += (_, _) =>
        {
            selected = (tree.SelectedItem as TreeViewItem)?.Tag as JsonEntry;
            copyValue.IsEnabled = copyPath.IsEnabled = selected is not null;
            if (selected is { } entry)
            {
                selectionStatus.Text = entry.Path.Length == 0 ? "Document selected" : $"Selected · {entry.Path}";
            }
        };
        earlier.Click += (_, _) => ChangePage(-1);
        later.Click += (_, _) => ChangePage(1);
        find.Click += (_, _) => Find();
        search.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Enter)
            {
                Find();
                args.Handled = true;
            }
        };
        copyValue.Click += async (_, _) =>
        {
            if (selected is { } entry)
            {
                await CopyAsync(context, entry.Value.GetRawText(), serviceStatus, "Value copied");
            }
        };
        copyPath.Click += async (_, _) =>
        {
            if (selected is { } entry)
            {
                await CopyAsync(context, entry.Path, serviceStatus, "Path copied");
            }
        };
        Refresh();
        return Column(Commands(search, find), tree, Commands(earlier, later, pageStatus),
            Commands(copyValue, copyPath), selectionStatus, serviceStatus);

        void ChangePage(int delta)
        {
            page = Math.Clamp(page + delta, 0, lastPage);
            Refresh(array.Path);
        }

        void Refresh(string? selectedPath = null)
        {
            var open = entries.Values.Where(item => item.IsExpanded).Select(item => item.ItemKey).ToHashSet();
            entries.Clear();
            tree.Items.Clear();
            tree.Items.Add(MakeItem(root));
            copyValue.IsEnabled = copyPath.IsEnabled = false;
            earlier.IsEnabled = page > 0;
            later.IsEnabled = page < lastPage;
            pageStatus.Text = $"Changes {page * pageSize + 1}–{Math.Min((page + 1) * pageSize, array.Children.Count)} of {array.Children.Count}";
            selectionStatus.Text = null;
            serviceStatus.Text = null;
            if (selectedPath is { } path && entries.TryGetValue(path, out var item))
            {
                ExpandPath(path);
                tree.SelectedItem = item;
            }

            TreeViewItem MakeItem(JsonEntry entry)
            {
                var item = new TreeViewItem
                {
                    Header = entry.Value.ValueKind switch
                    {
                        JsonValueKind.Object => $"{entry.Name} {{…}}",
                        JsonValueKind.Array => $"{entry.Name} [{entry.Children.Count}]",
                        _ => $"{entry.Name} · {entry.Value.GetRawText()}"
                    },
                    ItemKey = entry.Path, Tag = entry,
                    IsExpanded = entry == root || open.Contains(entry.Path)
                };
                entries.Add(entry.Path, item);
                var children = entry == array ? entry.Children.Skip(page * pageSize).Take(pageSize) : entry.Children;
                foreach (var child in children)
                {
                    item.Items.Add(MakeItem(child));
                }
                return item;
            }
        }

        void ExpandPath(string path)
        {
            for (var end = path.LastIndexOf('/'); end >= 0; end = path.LastIndexOf('/', end - 1))
            {
                entries[path[..end]].IsExpanded = true;
                if (end == 0)
                {
                    break;
                }
            }
        }

        void Find()
        {
            var query = search.Text?.Trim();
            if (string.IsNullOrEmpty(query))
            {
                return;
            }
            var match = root.Descendants().FirstOrDefault(entry =>
                entry.Path.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (entry.Children.Count == 0 && entry.Value.GetRawText().Contains(query, StringComparison.OrdinalIgnoreCase)));
            if (match is null)
            {
                selectionStatus.Text = "No matching JSON node";
                return;
            }
            var childIndex = array.Children.IndexOf(match);
            if (childIndex >= 0 && childIndex / pageSize != page)
            {
                page = childIndex / pageSize;
                Refresh(match.Path);
            }
            else
            {
                ExpandPath(match.Path);
                tree.SelectedItem = entries[match.Path];
            }
            entries[match.Path].BringIntoView();
        }
    }

    internal static Control Mention(GalleryPreviewContext _)
    {
        var people = new[] { new MentionOption { Header = "Ada Wong", Value = "ada" }, new MentionOption { Header = "Morgan Chen", Value = "morgan" } };
        var channels = new[] { new MentionOption { Header = "Design", Value = "design" }, new MentionOption { Header = "Review", Value = "review" } };
        var tokens = people.Select(option => "@" + option.Value).Concat(channels.Select(option => "#" + option.Value))
            .ToHashSet(StringComparer.Ordinal);
        var editor = new Mentions
        {
            Width = 380, Lines = 3, TriggerPrefix = ["@", "#"], OptionsSource = people,
            PlaceholderText = "Use @ for people or # for channels", ShouldUseOverlayPopup = true
        };
        var status = Status();
        editor.CandidateTriggered += (_, args) => editor.OptionsSource = args.TriggerChar == "#" ? channels : people;
        editor.GetObservable(Mentions.ValueProperty).Subscribe(value => status.Text = value);
        editor.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Source is not TextBox input)
            {
                return;
            }
            var presenter = input.GetVisualDescendants().OfType<TextPresenter>().FirstOrDefault();
            if (presenter is not null && !string.IsNullOrEmpty(presenter.GetValue(TextPresenter.PreeditTextProperty)))
            {
                if (editor.IsDropDownOpen && args.Key == Key.Enter)
                {
                    args.Handled = true;
                }
                return;
            }
            if (input.SelectionStart != input.SelectionEnd || args.Key is not (Key.Back or Key.Delete))
            {
                return;
            }
            var text = input.Text ?? string.Empty;
            var caret = input.CaretIndex;
            var point = args.Key == Key.Back ? caret - 1 : caret;
            if (args.Key == Key.Back && point >= 0 && text[point] == ' ')
            {
                point--;
            }
            if (point < 0 || point >= text.Length || char.IsWhiteSpace(text[point]))
            {
                return;
            }
            var start = point;
            while (start > 0 && !char.IsWhiteSpace(text[start - 1]))
            {
                start--;
            }
            var end = point + 1;
            while (end < text.Length && !char.IsWhiteSpace(text[end]))
            {
                end++;
            }
            if (tokens.Contains(text[start..end]))
            {
                input.SelectionStart = start;
                input.SelectionEnd = end < text.Length && text[end] == ' ' ? end + 1 : end;
                input.SelectedText = string.Empty;
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        return Column(editor, status);
    }

    private static async Task CopyAsync(GalleryPreviewContext context, string text, TextBlock status, string success)
    {
        try
        {
            var copied = await context.Services.CopyTextAsync(context.Window, text, context.Cancellation);
            if (!context.Cancellation.IsCancellationRequested)
            {
                status.Text = copied ? success : "Clipboard unavailable";
            }
        }
        catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
        {
        }
        catch (Exception) when (!context.Cancellation.IsCancellationRequested)
        {
            status.Text = "Clipboard unavailable";
        }
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static WrapPanel Commands(params Control[] controls)
    {
        var panel = new WrapPanel { ItemSpacing = 8 };
        panel.Children.AddRange(controls);
        return panel;
    }

    private static StackPanel Column(params Control[] controls)
    {
        var panel = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        panel.Children.AddRange(controls);
        return panel;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private sealed record JsonEntry(string Name, string Path, JsonElement Value, List<JsonEntry> Children)
    {
        internal static JsonEntry Create(string name, string path, JsonElement value)
        {
            var children = value.ValueKind switch
            {
                JsonValueKind.Object => value.EnumerateObject().Select(property => Create(property.Name,
                    $"{path}/{property.Name.Replace("~", "~0", StringComparison.Ordinal).Replace("/", "~1", StringComparison.Ordinal)}",
                    property.Value)).ToList(),
                JsonValueKind.Array => value.EnumerateArray().Select((item, index) =>
                    Create($"[{index}]", $"{path}/{index}", item)).ToList(),
                _ => []
            };
            return new JsonEntry(name, path, value, children);
        }

        internal IEnumerable<JsonEntry> Descendants()
        {
            foreach (var child in Children)
            {
                yield return child;
                foreach (var descendant in child.Descendants())
                {
                    yield return descendant;
                }
            }
        }
    }
}
