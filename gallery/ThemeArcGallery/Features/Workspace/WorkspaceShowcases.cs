using AtomUI;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using DrawerPlacement = AtomUI.Desktop.Controls.DrawerPlacement;
using Expander = AtomUI.Desktop.Controls.Expander;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Workspace;

internal static partial class WorkspaceShowcases
{
    internal static Control Palette(GalleryPreviewContext context)
    {
        var trigger = Button("Open command palette");
        var output = Status();
        var draftOpen = false;
        var compact = false;
        var commands = new[]
        {
            new PaletteCommand("Workspace", "Open editorial draft", "document file", () =>
            {
                draftOpen = true;
                output.Text = "Editorial draft opened";
            }),
            new PaletteCommand("Workspace", "Open review queue", "tasks inbox", () => output.Text = "Review queue opened"),
            new PaletteCommand("Appearance", "Toggle compact layout", "density comfortable", () =>
            {
                compact = !compact;
                output.Text = compact ? "Compact layout enabled" : "Comfortable layout enabled";
            }),
            new PaletteCommand("Draft", "Close editorial draft", "document stop", () =>
            {
                output.Text = draftOpen ? "Editorial draft closed" : "The editorial draft is already closed";
                draftOpen = false;
            })
        };
        var picker = MakePalette(context, trigger, commands);
        trigger.Click += (_, _) => picker.IsOpen = true;
        return Column(new Grid { Children = { trigger, picker } }, output);
    }

    internal static Dialog MakePalette(GalleryPreviewContext context, Button trigger, IReadOnlyList<PaletteCommand> commands,
                                       Func<string, string>? translate = null, string title = "Command palette",
                                       string placeholder = "Find a command", string emptyMessage = "No matching commands")
    {
        translate ??= text => text;
        var search = new SearchEdit { PlaceholderText = translate(placeholder), IsAllowClear = true };
        var results = new ListBox { Height = 229 };
        var empty = new TextBlock { Text = translate(emptyMessage), IsVisible = false };
        var body = new StackPanel { Spacing = 9, Children = { search, results, empty } };
        var dialog = new Dialog
        {
            Title = translate(title), DialogHostType = DialogHostType.Overlay, IsModal = true,
            IsMaskClosable = true, StandardButtons = default,
            PlacementTarget = trigger, OverlayScope = context.Window, HostWidth = 470, Content = body
        };
        var matches = Array.Empty<PaletteResult>();
        results.ItemTemplate = new FuncDataTemplate<PaletteResult>((row, _) =>
        {
            if (row is null)
            {
                return null;
            }
            var choice = Button(translate(row.Command.Title));
            choice.HorizontalAlignment = HorizontalAlignment.Stretch;
            choice.HorizontalContentAlignment = HorizontalAlignment.Left;
            choice.Variant = ButtonVariant.Text;
            choice.Click += (_, _) => Execute(row.Command);
            return row.FirstInGroup
                ? Column(new TextBlock { Text = translate(row.Command.Group), FontWeight = FontWeight.SemiBold }, choice)
                : choice;
        });
        search.GetObservable(SearchEdit.TextProperty).Subscribe(value => Refresh(value));
        dialog.Opened += (_, _) =>
        {
            search.PlaceholderText = translate(placeholder);
            empty.Text = translate(emptyMessage);
            search.Text = string.Empty;
            Refresh(string.Empty);
            search.Focus();
        };
        dialog.Closed += (_, _) =>
        {
            if (!context.Cancellation.IsCancellationRequested)
            {
                trigger.Focus();
            }
        };
        body.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            switch (args.Key)
            {
                case Key.Escape:
                    if (!string.IsNullOrEmpty(search.Text))
                    {
                        search.Text = string.Empty;
                        search.Focus();
                    }
                    else
                    {
                        dialog.IsOpen = false;
                    }
                    break;
                case Key.Up or Key.Down when matches.Length > 0:
                    var delta = args.Key == Key.Up ? -1 : 1;
                    results.SelectedIndex = (results.SelectedIndex + delta + matches.Length) % matches.Length;
                    results.ContainerFromIndex(results.SelectedIndex)?.BringIntoView();
                    break;
                case Key.Enter when results.SelectedItem is PaletteResult result:
                    Execute(result.Command);
                    break;
                default:
                    return;
            }
            args.Handled = true;
        }, RoutingStrategies.Tunnel);
        return dialog;

        void Refresh(string? query)
        {
            var needle = query?.Trim();
            var filtered = commands.Where(command => string.IsNullOrEmpty(needle) ||
                command.Title.Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                translate(command.Title).Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                command.Keywords.Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                command.Group.Contains(needle, StringComparison.OrdinalIgnoreCase) ||
                translate(command.Group).Contains(needle, StringComparison.OrdinalIgnoreCase));
            matches = filtered.GroupBy(command => command.Group).SelectMany(group => group.Select((command, index) =>
                new PaletteResult(command, index == 0))).ToArray();
            results.ItemsSource = matches;
            results.SelectedIndex = matches.Length == 0 ? -1 : 0;
            results.IsVisible = matches.Length > 0;
            empty.IsVisible = matches.Length == 0;
        }

        void Execute(PaletteCommand item)
        {
            dialog.IsOpen = false;
            item.Execute();
        }
    }

    internal static Control Notifications(GalleryPreviewContext context)
    {
        var trigger = Button("Open notifications");
        var readAll = Button("Mark all read");
        var back = Button("Back to notices");
        var detailTitle = new TextBlock { FontWeight = FontWeight.SemiBold };
        var detailBody = new TextBlock { TextWrapping = TextWrapping.Wrap, MaxWidth = 335 };
        var detail = Column(detailTitle, detailBody, back);
        var host = new ContentControl();
        var receipt = Status();
        var choices = new Dictionary<string, Button>(StringComparer.Ordinal);
        var notices = new[]
        {
            new Notice("review", "Today", "Ada", "Review requested", "The launch draft is waiting for approval."),
            new Notice("asset", "Today", "Morgan", "Cover updated", "The revised cover is ready for final review."),
            new Notice("archive", "Earlier", "Ada", "Draft archived", "The old outline was moved to the archive.") { Read = true }
        };
        var groups = new StackPanel { Spacing = 8 };
        string? selected = null;
        foreach (var group in notices.GroupBy(notice => notice.Group))
        {
            var list = new StackPanel { Spacing = 6 };
            foreach (var notice in group)
            {
                var avatar = new AtomUI.Controls.Avatar { Text = notice.Sender[..1], Width = 30, Height = 30 };
                var entry = Button(notice.Title);
                entry.Name = $"Notice_{notice.Key}";
                entry.HorizontalAlignment = HorizontalAlignment.Stretch;
                choices.Add(notice.Key, entry);
                entry.Click += (_, _) =>
                {
                    selected = notice.Key;
                    notice.Read = true;
                    Update();
                    detailTitle.Text = notice.Title;
                    detailBody.Text = notice.Message;
                    host.Content = detail;
                    host.UpdateLayout();
                    back.Focus();
                };
                list.Children.Add(Row(avatar, new TextBlock { Text = notice.Sender, VerticalAlignment = VerticalAlignment.Center }, entry));
            }
            groups.Children.Add(new Expander { Header = group.Key, Content = list, IsExpanded = group.Key == "Today" });
        }
        host.Content = groups;
        readAll.Click += (_, _) =>
        {
            foreach (var notice in notices)
            {
                notice.Read = true;
            }
            Update();
            if (ReferenceEquals(host.Content, groups))
            {
                choices[selected ?? notices[0].Key].Focus();
            }
            else
            {
                back.Focus();
            }
        };
        back.Click += (_, _) =>
        {
            host.Content = groups;
            host.UpdateLayout();
            if (selected is { } key)
            {
                choices[key].Focus();
            }
        };
        var body = Column(receipt, readAll, host);
        var drawer = new Drawer
        {
            Title = "Notifications", OpenOn = context.Window, Placement = DrawerPlacement.Right,
            DialogSize = new Dimension(425), IsShowCloseButton = true, IsShowMask = true, IsCloseOnMaskClick = true, Content = body
        };
        trigger.Click += (_, _) => drawer.IsOpen = true;
        drawer.Opened += (_, _) => choices[notices[0].Key].Focus();
        drawer.Closed += (_, _) =>
        {
            if (!context.Cancellation.IsCancellationRequested)
            {
                trigger.Focus();
            }
        };
        body.KeyDown += (_, args) =>
        {
            if (args.Key == Key.Escape)
            {
                drawer.IsOpen = false;
                args.Handled = true;
            }
        };
        Update();
        return new Grid { Children = { trigger, drawer } };

        void Update()
        {
            var unread = notices.Count(notice => !notice.Read);
            trigger.Content = unread == 0 ? "Open notifications" : $"Open notifications · {unread}";
            receipt.Text = unread == 0 ? "All notifications read" : $"{unread} unread";
            readAll.IsEnabled = unread > 0;
            foreach (var notice in notices)
            {
                var entry = choices[notice.Key];
                entry.Content = notice.Read ? notice.Title : $"{notice.Title} · New";
                AutomationProperties.SetName(entry, notice.Read ? notice.Title : $"{notice.Title}, unread");
            }
        }
    }

    private static Button Button(string content) => new() { Content = content, HorizontalAlignment = HorizontalAlignment.Left };

    private static StackPanel Column(params Control[] children)
    {
        var result = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        result.Children.AddRange(children);
        return result;
    }

    private static WrapPanel Row(params Control[] children)
    {
        var result = new WrapPanel { ItemSpacing = 8 };
        result.Children.AddRange(children);
        return result;
    }

    private static TextBlock Status()
    {
        var output = new TextBlock();
        AutomationProperties.SetLiveSetting(output, AutomationLiveSetting.Polite);
        return output;
    }

    internal sealed record PaletteCommand(string Group, string Title, string Keywords, Action Execute);

    private sealed record PaletteResult(PaletteCommand Command, bool FirstInGroup);

    private sealed record Notice(string Key, string Group, string Sender, string Title, string Message)
    {
        internal bool Read { get; set; }
    }
}
