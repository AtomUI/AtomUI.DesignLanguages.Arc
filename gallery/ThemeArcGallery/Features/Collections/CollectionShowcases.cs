using System.Collections.ObjectModel;
using System.Globalization;
using AtomUI;
using AtomUI.Desktop.Controls;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Button = AtomUI.Desktop.Controls.Button;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using TextBlock = Avalonia.Controls.TextBlock;
using Timeline = AtomUI.Desktop.Controls.Timeline;

namespace ThemeArcGallery.Features.Collections;

internal static partial class CollectionShowcases
{
    internal static Control Reorder(GalleryPreviewContext _)
    {
        var rows = new ObservableCollection<DraftOrderItem>(
        [
            new("outline", "Draft outline"), new("copy", "Copy notes"), new("layout", "Page layout"),
            new("proof", "Proofing"), new("release", "Release checklist")
        ]);
        var list = new ListBox { Width = 360, ItemsSource = rows, Focusable = true };
        var report = Status();
        IPointer? pointer = null;
        DraftOrderItem? held = null;
        var initial = -1;
        var startY = 0d;
        list.ItemTemplate = new FuncDataTemplate<DraftOrderItem>((item, _) => item is null ? null : BuildRow(item));

        list.AddHandler(InputElement.PointerMovedEvent, (_, args) =>
        {
            if (!ReferenceEquals(pointer, args.Pointer) || held is not { } item)
            {
                return;
            }
            var y = args.GetPosition(list).Y;
            if (Math.Abs(y - startY) < 6 && rows.IndexOf(item) == initial)
            {
                return;
            }
            var target = rows.Select((_, index) => (Index: index, Distance: Distance(index, y))).MinBy(row => row.Distance).Index;
            Move(item, target);
            args.Handled = true;
        }, RoutingStrategies.Tunnel);
        list.AddHandler(InputElement.PointerReleasedEvent, (_, args) =>
        {
            if (ReferenceEquals(pointer, args.Pointer))
            {
                Stop(cancel: false);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        list.PointerCaptureLost += (_, args) =>
        {
            if (ReferenceEquals(pointer, args.Pointer))
            {
                Stop(cancel: true);
            }
        };
        list.DetachedFromVisualTree += (_, _) => Stop(cancel: true);
        list.AddHandler(InputElement.KeyDownEvent, (_, args) =>
        {
            if (args.Key == Key.Escape && held is not null)
            {
                Stop(cancel: true);
                args.Handled = true;
            }
            else if (args.KeyModifiers == KeyModifiers.Alt && args.Key is Key.Up or Key.Down &&
                     list.SelectedItem is DraftOrderItem selected)
            {
                var delta = args.Key == Key.Up ? -1 : 1;
                Move(selected, Math.Clamp(rows.IndexOf(selected) + delta, 0, rows.Count - 1));
                FocusRow(selected);
                args.Handled = true;
            }
        }, RoutingStrategies.Tunnel);
        list.SelectedItem = rows[0];
        return Column(list, report);

        Control BuildRow(DraftOrderItem item)
        {
            var grip = Command("⋮⋮");
            grip.Variant = ButtonVariant.Text;
            AutomationProperties.SetName(grip, $"Drag {item.Title}");
            var layout = Row(grip, new TextBlock { Text = item.Title, VerticalAlignment = VerticalAlignment.Center });
            layout.MinHeight = 49;
            AutomationProperties.SetName(layout, item.Title);
            grip.AddHandler(InputElement.PointerPressedEvent, (_, args) =>
            {
                if (pointer is null && args.GetCurrentPoint(list).Properties.IsLeftButtonPressed)
                {
                    list.SelectedItem = item;
                    list.Focus();
                    pointer = args.Pointer;
                    held = item;
                    initial = rows.IndexOf(item);
                    startY = args.GetPosition(list).Y;
                    args.Pointer.Capture(list);
                    args.Handled = true;
                }
            }, RoutingStrategies.Tunnel);
            return layout;
        }

        double Distance(int index, double position)
        {
            var row = list.ContainerFromIndex(index);
            var point = row?.TranslatePoint(new Rect(row.Bounds.Size).Center, list);
            return point.HasValue ? Math.Abs(point.Value.Y - position) : double.MaxValue;
        }

        void Move(DraftOrderItem item, int index)
        {
            var old = rows.IndexOf(item);
            if (old == index)
            {
                return;
            }
            rows.Move(old, index);
            list.SelectedItem = item;
            if (held is not null)
            {
                list.Focus();
            }
            report.Text = $"Moved {item.Title} to position {index + 1}";
        }

        void Stop(bool cancel)
        {
            if (held is not { } item)
            {
                return;
            }
            var captured = pointer;
            held = null;
            pointer = null;
            if (cancel)
            {
                Move(item, initial);
                report.Text = "Order restored";
            }
            captured?.Capture(null);
            if (list.IsAttachedToVisualTree())
            {
                FocusRow(item);
            }
        }

        void FocusRow(DraftOrderItem item)
        {
            list.UpdateLayout();
            if (list.ContainerFromIndex(rows.IndexOf(item))?.Focus() != true)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    if (pointer is null && ReferenceEquals(list.SelectedItem, item) && list.IsAttachedToVisualTree())
                    {
                        list.ContainerFromIndex(rows.IndexOf(item))?.Focus();
                    }
                }, DispatcherPriority.Loaded);
            }
        }
    }

    internal static Control Timeline(GalleryPreviewContext _)
    {
        var timeline = new Timeline { Width = 421 };
        var events = new List<HistoryEvent>
        {
            new(new DateTime(2026, 11, 29, 15, 0, 0), "Draft created"),
            new(new DateTime(2026, 11, 29, 17, 30, 0), "Outline approved"),
            new(new DateTime(2026, 11, 30, 9, 15, 0), "Review requested")
        };
        var next = Command("Append next day");
        next.Click += (_, _) =>
        {
            var day = events.Max(item => item.At).Date.AddDays(1);
            events.Add(new HistoryEvent(day.AddHours(11), "Review handoff"));
            events.Add(new HistoryEvent(day.AddHours(9), "Draft updated"));
            Refresh();
        };
        Refresh();
        return Column(timeline, next);

        void Refresh()
        {
            timeline.Items.Clear();
            foreach (var day in events.OrderBy(item => item.At).GroupBy(item => item.At.Date))
            {
                var group = new StackPanel { Spacing = 5 };
                foreach (var item in day)
                {
                    group.Children.Add(new TextBlock
                    {
                        Text = item.At.ToString("HH:mm", CultureInfo.InvariantCulture) + "  " + item.Label
                    });
                }
                timeline.Items.Add(new TimelineItem
                {
                    Content = Column(new TextBlock { Text = day.Key.ToString("dd MMM yyyy", CultureInfo.InvariantCulture), FontWeight = FontWeight.SemiBold },
                        group)
                });
            }
        }
    }

    private static Border Panel(Control child, double padding = 10)
    {
        var border = new Border
        {
            Child = child, CornerRadius = new CornerRadius(12), BorderThickness = new Thickness(1), Padding = new Thickness(padding)
        };
        border.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        border.Bind(Border.BorderBrushProperty, new DynamicResourceExtension(SharedTokenKind.ColorBorder));
        return border;
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 8 };
        row.Children.AddRange(children);
        return row;
    }

    private static StackPanel Column(params Control[] children)
    {
        var column = new StackPanel { Spacing = 9, HorizontalAlignment = HorizontalAlignment.Left };
        column.Children.AddRange(children);
        return column;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private sealed record DraftOrderItem(string Key, string Title);

    private sealed record HistoryEvent(DateTime At, string Label);
}
