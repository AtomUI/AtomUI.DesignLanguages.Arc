using System.Globalization;
using ArcDesktopExamples;
using AtomUI.Controls.Arc;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Controls.DesignTokens;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using ReactiveUI;

namespace ThemeArcGallery.ShowCases.ButtonGroups;

internal sealed partial class ButtonGroupShowcase : UserControl
{
    private const string Reference = "https://uiarc.dev/components/button-group";
    private static readonly TimeSpan ReceiptDuration = TimeSpan.FromMilliseconds(1800);

    internal ButtonGroupShowcase(GalleryPreviewContext context)
    {
        InitializeComponent();
        CardTheme.Config = new ThemeConfigBuilder()
            .WithControl(ShowCaseItemTokens.Identity, new ControlThemeConfigBuilder()
                .WithToken(nameof(ShowCaseItemToken.CardShadow), "none")
                .Build())
            .Build();
        Actions.Children.Add(CreateDocumentActions(context));
        Actions.Children.Add(CreateZoomControls());
        Actions.Children.Add(CreateEditorActions(context.Cancellation));
    }

    internal void UpdateLanguage(Func<string, string> translate, GalleryPage page)
    {
        ShowcaseHeader.Title = translate(page.Title);
        ShowcaseHeader.Category = translate(ArcGalleryRoutes.CategoryLabel(page.Slug));
        ShowcaseHeader.Description = translate(page.Description);
        ReferenceExample.Title = translate(page.Title);
    }

    private static ButtonGroup CreateDocumentActions(GalleryPreviewContext context)
    {
        var share = new ButtonGroupItem
        {
            Label = "Share", Icon = ArcIcons.Link(), ReservedLabels = ["Share", "Copied", "Failed"]
        };
        var sharing = false;
        share.Click += async (_, _) =>
        {
            if (sharing)
            {
                return;
            }

            sharing = true;
            try
            {
                bool copied;
                try
                {
                    copied = await context.Services.CopyTextAsync(context.Window, Reference, context.Cancellation);
                }
                catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception)
                {
                    copied = false;
                }

                if (!context.Cancellation.IsCancellationRequested)
                {
                    await ShowReceiptAsync(share, copied ? "Copied" : "Failed", copied ? ArcIcons.Success : ArcIcons.Link,
                        ArcIcons.Link, context.Cancellation);
                }
            }
            finally
            {
                sharing = false;
            }
        };

        var duplicate = new ButtonGroupItem
        {
            Label = "Duplicate", Icon = ArcIcons.Duplicate(), ReservedLabels = ["Duplicate", "Duplicated"]
        };
        duplicate.Click += async (_, _) => await ShowReceiptAsync(duplicate, "Duplicated", ArcIcons.Success,
            ArcIcons.Duplicate, context.Cancellation);

        var archive = new ButtonGroupItem
        {
            Label = "Archive", Icon = ArcIcons.Archive(), ReservedLabels = ["Archive", "Restore"]
        };
        var archived = false;
        var deleted = false;
        void UpdateArchive()
        {
            archive.Label = archived || deleted ? "Restore" : "Archive";
            archive.Icon = archived || deleted ? ArcIcons.RestoreArchive() : ArcIcons.Archive();
            share.IsActionEnabled = duplicate.IsActionEnabled = !deleted;
        }

        archive.Click += (_, _) =>
        {
            archived = !archived && !deleted;
            deleted = false;
            UpdateArchive();
        };

        var pinned = false;
        var pin = new ButtonGroupAction { Label = "Pin to sidebar", Icon = new PushpinOutlined() };
        pin.Command = ReactiveCommand.Create(() =>
        {
            pinned = !pinned;
            pin.Label = pinned ? "Unpin from sidebar" : "Pin to sidebar";
        });
        var group = CreateGroup("DocumentActionsGroup", "Document actions", share, duplicate, archive);
        group.MoreActionsLabel = "More actions";
        group.MoreActions =
        [
            pin,
            new ButtonGroupAction
            {
                Label = "Delete", Icon = new DeleteOutlined(), IsDanger = true,
                Command = ReactiveCommand.Create(() => { deleted = true; UpdateArchive(); })
            }
        ];
        return group;
    }

    private static ButtonGroup CreateZoomControls()
    {
        const int minimum = 25;
        const int maximum = 400;
        var zoomOut = new ButtonGroupItem { Label = "Zoom out", Icon = ArcIcons.Minus(), IsIconOnly = true };
        var zoomIn = new ButtonGroupItem { Label = "Zoom in", Icon = ArcIcons.Add(), IsIconOnly = true };
        var counter = new ArcRollingNumber();
        AutomationProperties.SetAccessibilityView(counter, AccessibilityView.Raw);
        var reset = new ButtonGroupItem { Label = "Zoom 100%, reset to 100%", Content = counter, MinWidth = 68 };
        var zoom = 100;
        counter.Show("100%");

        void SetZoom(int value)
        {
            var next = Math.Clamp(value, minimum, maximum);
            var label = next.ToString(CultureInfo.CurrentUICulture) + "%";
            counter.Show(label, Math.Sign(next - zoom));
            reset.Label = $"Zoom {label}, reset to 100%";
            zoom = next;
            zoomOut.IsActionEnabled = zoom > minimum;
            zoomIn.IsActionEnabled = zoom < maximum;
        }

        zoomOut.Click += (_, _) => SetZoom(zoom - 25);
        zoomIn.Click += (_, _) => SetZoom(zoom + 25);
        reset.Click += (_, _) => SetZoom(100);

        var group = CreateGroup("ZoomActionsGroup", "Zoom", zoomOut, reset, zoomIn);
        group.SizeType = ButtonGroupSizeType.Small;
        return group;
    }

    private static ButtonGroup CreateEditorActions(CancellationToken cancellation)
    {
        var save = new ButtonGroupItem
        {
            Label = "Save", Icon = ArcIcons.Save(), ReservedLabels = ["Save", "Saved"]
        };
        save.Click += async (_, _) => await ShowReceiptAsync(save, "Saved", ArcIcons.Success, ArcIcons.Save, cancellation);

        var preview = new ButtonGroupItem
        {
            Label = "Preview", Icon = ArcIcons.Preview(), ReservedLabels = ["Preview", "Edit"]
        };
        preview.Click += (_, _) =>
        {
            var editing = preview.Label == "Edit";
            preview.Label = editing ? "Preview" : "Edit";
            preview.Icon = editing ? ArcIcons.Preview() : ArcIcons.Edit();
        };

        var group = CreateGroup("EditorActionsGroup", "Editor actions", save, preview);
        group.Variant = ButtonGroupVariant.Solid;
        return group;
    }

    private static ButtonGroup CreateGroup(string name, string label, params ButtonGroupItem[] items)
    {
        var group = new ButtonGroup
        {
            Name = name,
            CornerRadius = new CornerRadius(14),
            HorizontalAlignment = HorizontalAlignment.Center
        };
        AutomationProperties.SetName(group, label);
        foreach (var item in items)
        {
            item.FontSize = 13;
            group.Items.Add(item);
        }
        return group;
    }

    private static async Task ShowReceiptAsync(ButtonGroupItem item, string label,
        Func<PathIcon> receiptIcon, Func<PathIcon> originalIcon, CancellationToken cancellation)
    {
        if (cancellation.IsCancellationRequested || item.Label == label)
        {
            return;
        }
        var originalLabel = item.Label;
        item.Label = label;
        item.Icon = receiptIcon();
        try
        {
            await Task.Delay(ReceiptDuration, cancellation);
            item.Label = originalLabel;
            item.Icon = originalIcon();
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
    }

}
