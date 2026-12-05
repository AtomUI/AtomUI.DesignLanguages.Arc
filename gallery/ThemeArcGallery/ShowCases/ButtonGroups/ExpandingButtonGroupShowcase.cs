using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace ThemeArcGallery.ShowCases.ButtonGroups;

internal static class ExpandingButtonGroupShowcase
{
    private const double ReferenceWidth = 336;
    private const double ReservedWidth = 280;

    internal static Control Create(GalleryPreviewContext context)
    {
        var message = CreateGroup("MessageActions", "Message actions", ButtonGroupSizeType.Middle,
            Item("Reply", "Replied", ArcIcons.Reply()),
            Item("Forward", "Forwarded", ArcIcons.ForwardTurn()),
            Item("Archive", "Archived", ArcIcons.ArchiveBox()),
            Item("Snooze", "Snoozed", ArcIcons.ClockThree()),
            Item("Delete", "Deleted", ArcIcons.Trash(), danger: true));
        var download = Item("Download", "Downloaded", ArcIcons.Download());
        download.Action = async cancellation =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, context.Cancellation);
            await Task.Delay(700, linked.Token);
            return true;
        };
        var file = CreateGroup("FileActions", "File actions", ButtonGroupSizeType.Small,
            download,
            Item("Copy link", "Copied", ArcIcons.HorizontalLink()),
            Item("Rename", "Renamed", ArcIcons.PencilLine()));
        var publish = Item("Publish", "Published", ArcIcons.Globe());
        var page = CreateGroup("PageActions", "Page actions", ButtonGroupSizeType.Middle,
            publish,
            Item("Duplicate", "Duplicated", ArcIcons.Copy()),
            Item("Pin", "Pinned", ArcIcons.Pin()),
            Item("Delete", "Deleted", ArcIcons.Trash(), danger: true));
        page.DefaultExpandedItem = publish;

        var rows = new StackPanel
        {
            Width = ReferenceWidth,
            Spacing = 18,
            Children = { message, file, page }
        };
        var scale = new ScaleTransform();
        var stage = new Border
        {
            Name = "ExpandingButtonGroupPreview",
            MinHeight = 520,
            CornerRadius = new CornerRadius(14),
            Child = new LayoutTransformControl
            {
                Child = rows,
                LayoutTransform = scale,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        stage.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillAlter));
        stage.SizeChanged += (_, e) =>
        {
            if (e.NewSize.Width > 0)
            {
                rows.Width = Math.Clamp(e.NewSize.Width, ReservedWidth, ReferenceWidth);
                scale.ScaleX = scale.ScaleY = Math.Min(1, e.NewSize.Width / rows.Width);
            }
        };
        return stage;
    }

    private static ExpandingButtonGroup CreateGroup(
        string name, string label, ButtonGroupSizeType size, params ExpandingButtonGroupItem[] items)
    {
        var group = new ExpandingButtonGroup { Name = name, SizeType = size };
        AutomationProperties.SetName(group, label);
        foreach (var item in items)
        {
            group.Items.Add(item);
        }
        return group;
    }

    private static ExpandingButtonGroupItem Item(string label, string doneLabel, PathIcon icon, bool danger = false) =>
        new() { Label = label, DoneLabel = doneLabel, Icon = icon, IsDanger = danger };
}
