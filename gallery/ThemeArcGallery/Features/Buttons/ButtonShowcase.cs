using AtomUI;
using AtomUI.Controls;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Buttons;

internal static class ButtonShowcase
{
    internal static Control Create(GalleryPreviewContext context)
    {
        var variantStatus = new TextBlock();
        var primary = Action("Save changes", ButtonVariant.Solid);
        var outline = Action("Cancel", ButtonVariant.Outlined);
        var ghost = Action("Remind me later", ButtonVariant.Text);
        var danger = Action("Delete draft", ButtonVariant.Outlined);
        danger.Color = ButtonColor.Danger;
        primary.Click += (_, _) => variantStatus.Text = "Changes saved";
        outline.Click += (_, _) => variantStatus.Text = "Changes cancelled";
        ghost.Click += (_, _) => variantStatus.Text = "Draft kept for later";
        danger.Click += (_, _) => variantStatus.Text = "Example draft deleted";

        var add = Action("Add item", ButtonVariant.Outlined);
        add.Icon = ArcIcons.Add();
        var next = Action("Continue", ButtonVariant.Outlined);
        next.Icon = ArcIcons.Forward();
        next.IconPlacement = ButtonIconPlacement.End;
        var iconOnly = Action(null, ButtonVariant.Outlined);
        iconOnly.Icon = ArcIcons.Add();
        AutomationProperties.SetName(iconOnly, "Add item");
        add.Click += (_, _) => variantStatus.Text = "Item added";
        next.Click += (_, _) => variantStatus.Text = "Continued";
        iconOnly.Click += (_, _) => variantStatus.Text = "Item added";
        var sizes = Row();
        foreach (var size in new[] { CustomizableSizeType.Small, CustomizableSizeType.Middle, CustomizableSizeType.Large })
        {
            var action = Action("Add item", ButtonVariant.Outlined);
            action.SizeType = size;
            action.Click += (_, _) => variantStatus.Text = $"Item added ({size})";
            sizes.Children.Add(action);
        }

        var title = new LineEdit { Text = "Project notes", PlaceholderText = "Draft title", MaxWidth = 360 };
        title.HorizontalAlignment = HorizontalAlignment.Left;
        title.Width = 360;
        AutomationProperties.SetName(title, "Draft title");
        var save = Action("Save draft", ButtonVariant.Solid);
        var cancel = Action("Cancel", ButtonVariant.Outlined);
        var status = new TextBlock();
        var revision = 0;
        var savedTitle = title.Text;
        title.TextChanged += (_, _) =>
        {
            revision++;
            save.IsEnabled = !string.IsNullOrWhiteSpace(title.Text);
            if (!save.IsLoading)
            {
                save.Content = "Save draft";
            }
        };
        save.Click += async (_, _) =>
        {
            if (save.IsLoading || !save.IsEnabled)
            {
                return;
            }
            var requestedRevision = revision;
            var draftTitle = title.Text;
            save.IsLoading = true;
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(450), context.Cancellation);
                savedTitle = draftTitle;
                save.Content = requestedRevision == revision ? "Saved" : "Save draft";
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            finally
            {
                save.IsLoading = false;
            }
        };
        cancel.Click += (_, _) => title.Text = savedTitle;

        var copy = Action("Copy reference link", ButtonVariant.Outlined);
        copy.Icon = ArcIcons.Copy();
        var attach = Action("Attach files", ButtonVariant.Outlined);
        var remove = Action("Remove attachments", ButtonVariant.Outlined);
        remove.IsEnabled = false;
        copy.Click += async (_, _) =>
        {
            try
            {
                var copied = await context.Services.CopyTextAsync(context.Window,
                    "https://uiarc.dev/components/button", context.Cancellation);
                if (copied && !context.Cancellation.IsCancellationRequested)
                {
                    copy.Icon = ArcIcons.Success();
                    copy.Content = "Copied";
                }
                else if (!context.Cancellation.IsCancellationRequested)
                {
                    status.Text = "Clipboard unavailable";
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception)
            {
                if (!context.Cancellation.IsCancellationRequested)
                {
                    status.Text = "Clipboard unavailable";
                }
            }
        };
        attach.Click += async (_, _) =>
        {
            if (attach.IsLoading)
            {
                return;
            }
            attach.IsLoading = true;
            try
            {
                var files = await context.Services.PickFilesAsync(context.Window, true, context.Cancellation);
                try
                {
                    if (files.Count > 0 && !context.Cancellation.IsCancellationRequested)
                    {
                        remove.IsEnabled = true;
                        status.Text = string.Join(", ", files.Select(file => file.Name));
                    }
                }
                finally
                {
                    foreach (var file in files)
                    {
                        file.Dispose();
                    }
                }
            }
            catch (OperationCanceledException) when (context.Cancellation.IsCancellationRequested)
            {
            }
            catch (Exception)
            {
                if (!context.Cancellation.IsCancellationRequested)
                {
                    status.Text = "File picker unavailable";
                }
            }
            finally
            {
                attach.IsLoading = false;
            }
        };
        remove.Click += (_, _) =>
        {
            status.Text = null;
            remove.IsEnabled = false;
        };

        return new StackPanel
        {
            Spacing = 12,
            Children =
            {
                SectionTitle("Variants"), Row(primary, outline, ghost, danger), variantStatus,
                SectionTitle("Icons and sizes"), Row(add, next, iconOnly), sizes,
                SectionTitle("Save a draft"), title, Row(save, cancel),
                SectionTitle("Desktop commands"), Row(copy, attach, remove), status
            }
        };
    }

    private static Button Action(string? label, ButtonVariant variant) =>
        new() { Content = label, Color = ButtonColor.Default, Variant = variant };

    private static TextBlock SectionTitle(string value) => new() { Text = value, FontWeight = FontWeight.SemiBold };

    private static WrapPanel Row(params Control[] children)
    {
        var row = new WrapPanel { ItemSpacing = 8, LineSpacing = 8 };
        foreach (var child in children)
        {
            row.Children.Add(child);
        }
        return row;
    }
}
