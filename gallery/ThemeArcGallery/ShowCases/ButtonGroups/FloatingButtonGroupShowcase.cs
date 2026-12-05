using AtomUI;
using AtomUI.Controls.Arc;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;

namespace ThemeArcGallery.ShowCases.ButtonGroups;

internal static class FloatingButtonGroupShowcase
{
    private const double TrayGap = 24;
    private const double CompactEditorWidth = 224;

    internal static Control Create(GalleryPreviewContext _)
    {
        var editor = CreateEditorActions();
        var canvas = CreateCanvasTools();
        var message = CreateMessageActions();
        canvas.HorizontalAlignment = message.HorizontalAlignment = HorizontalAlignment.Center;
        canvas.VerticalAlignment = message.VerticalAlignment = VerticalAlignment.Center;
        var tools = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Center,
            Spacing = TrayGap,
            Children = { canvas, message }
        };

        var compactScale = new ScaleTransform();
        var editorHost = new LayoutTransformControl
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            LayoutTransform = compactScale,
            Child = editor
        };
        var content = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = TrayGap,
            Children = { editorHost, tools }
        };
        var stage = new Border
        {
            Name = "FloatingButtonGroupPreview",
            MinHeight = 520,
            CornerRadius = new CornerRadius(14),
            Child = content
        };
        stage.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillAlter));
        stage.SizeChanged += (_, e) =>
        {
            var width = e.NewSize.Width;
            editor.IsIconOnly = width < 360;
            compactScale.ScaleX = compactScale.ScaleY = Math.Min(1, width / CompactEditorWidth);
            tools.Orientation = width < 215 ? Orientation.Vertical : Orientation.Horizontal;
        };
        return stage;
    }

    private static FloatingButtonGroup CreateEditorActions()
    {
        var undo = IconAction("Undo", ArcIcons.UndoTurn(), "⌘Z");
        var redo = IconAction("Redo", ArcIcons.RedoTurn(), "⇧⌘Z");
        var undoCount = 3;
        var redoCount = 0;
        redo.IsActionEnabled = false;
        undo.Click += (_, _) =>
        {
            undo.IsActionEnabled = --undoCount > 0;
            redo.IsActionEnabled = ++redoCount > 0;
        };
        redo.Click += (_, _) =>
        {
            redo.IsActionEnabled = --redoCount > 0;
            undo.IsActionEnabled = ++undoCount > 0;
        };

        var comment = IconAction("Comment", ArcIcons.CommentBubble(), "C");
        comment.IsModeActive = false;
        comment.Click += (_, _) => comment.IsModeActive = comment.IsModeActive != true;
        var share = new FloatingButtonGroupItem
        {
            Label = "Share", Icon = ArcIcons.HorizontalLink(), ReservedLabels = ["Share", "Copied"]
        };
        AddReceipt(share, "Copied");
        var present = new FloatingButtonGroupItem
        {
            Label = "Present", Icon = ArcIcons.Play(), IsModeActive = false, ReservedLabels = ["Present", "Stop"]
        };
        present.Click += (_, _) =>
        {
            var presenting = present.IsModeActive != true;
            present.IsModeActive = presenting;
            present.Label = presenting ? "Stop" : "Present";
            present.Icon = presenting ? ArcIcons.Stop() : ArcIcons.Play();
        };
        var group = new FloatingButtonGroup
        {
            Name = "EditorActions",
            Items = { undo, redo, new FloatingButtonGroupSeparator(), comment, share, new FloatingButtonGroupSeparator(), present }
        };
        AutomationProperties.SetName(group, "Editor actions");
        return group;
    }

    private static FloatingButtonGroup CreateCanvasTools()
    {
        var zoomIn = IconAction("Zoom in", ArcIcons.ZoomIn());
        var zoomOut = IconAction("Zoom out", ArcIcons.ZoomOut());
        var fit = IconAction("Zoom to fit", ArcIcons.Scan());
        var zoom = 2;
        SetZoom(zoom);
        zoomIn.Click += (_, _) => SetZoom(zoom + 1);
        zoomOut.Click += (_, _) => SetZoom(zoom - 1);
        fit.Click += (_, _) => SetZoom(2);

        var lockLayer = IconAction("Lock layer", ArcIcons.Lock());
        lockLayer.IsModeActive = false;
        lockLayer.Click += (_, _) => lockLayer.IsModeActive = lockLayer.IsModeActive != true;
        var hideLayer = IconAction("Hide layer", ArcIcons.Preview());
        hideLayer.IsModeActive = false;
        hideLayer.Click += (_, _) =>
        {
            var hidden = hideLayer.IsModeActive != true;
            hideLayer.IsModeActive = hidden;
            hideLayer.Icon = hidden ? ArcIcons.EyeOff() : ArcIcons.Preview();
        };

        var group = new FloatingButtonGroup
        {
            Name = "CanvasTools",
            Orientation = Orientation.Vertical,
            IsIconOnly = true,
            Items = { zoomIn, zoomOut, fit, new FloatingButtonGroupSeparator(), lockLayer, hideLayer }
        };
        AutomationProperties.SetName(group, "Canvas tools");
        return group;

        void SetZoom(int level)
        {
            zoom = level;
            zoomIn.IsActionEnabled = zoom < 4;
            zoomOut.IsActionEnabled = zoom > 0;
            fit.IsActionEnabled = zoom != 2;
        }
    }

    private static FloatingButtonGroup CreateMessageActions()
    {
        var copy = IconAction("Copy text", ArcIcons.Copy());
        AddReceipt(copy, "Copied");
        var pin = IconAction("Pin message", ArcIcons.Pin());
        pin.IsModeActive = false;
        pin.Click += (_, _) => pin.IsModeActive = pin.IsModeActive != true;
        var archive = IconAction("Archive", ArcIcons.ArchiveBox());
        AddReceipt(archive, "Archived");
        var delete = IconAction("Delete", ArcIcons.Trash());
        delete.IsActionEnabled = false;

        var group = new FloatingButtonGroup
        {
            Name = "MessageActions",
            Variant = FloatingButtonGroupVariant.Floating,
            SizeType = ButtonGroupSizeType.Small,
            IsIconOnly = true,
            ToolTipPlacement = PlacementMode.Bottom,
            Items = { copy, pin, archive, new FloatingButtonGroupSeparator(), delete }
        };
        AutomationProperties.SetName(group, "Message actions");
        return group;
    }

    private static FloatingButtonGroupItem IconAction(string label, PathIcon icon, string? shortcut = null) =>
        new() { Label = label, Icon = icon, Shortcut = shortcut, IsIconOnly = true };

    private static void AddReceipt(FloatingButtonGroupItem item, string receipt)
    {
        var label = item.Label;
        var icon = item.Icon;
        IDisposable? timer = null;
        item.Click += (_, _) =>
        {
            timer?.Dispose();
            item.Label = receipt;
            item.Icon = ArcIcons.Success();
            timer = DispatcherTimer.RunOnce(() =>
            {
                item.Label = label;
                item.Icon = icon;
                timer = null;
            }, TimeSpan.FromMilliseconds(1600));
        };
        item.DetachedFromVisualTree += (_, _) =>
        {
            if (timer is not null)
            {
                timer?.Dispose();
                timer = null;
                item.Label = label;
                item.Icon = icon;
            }
        };
    }
}
