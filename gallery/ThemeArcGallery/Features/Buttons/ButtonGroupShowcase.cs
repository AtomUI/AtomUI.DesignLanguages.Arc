using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Buttons;

internal static class ButtonGroupShowcase
{
    internal static Control Create(GalleryPreviewContext context)
    {
        var status = new TextBlock();
        var copy = Command("Copy link");
        copy.Icon = ArcIcons.Copy();
        copy.Click += async (_, _) =>
        {
            try
            {
                var copied = await context.Services.CopyTextAsync(context.Window,
                    "https://uiarc.dev/components/button-group", context.Cancellation);
                if (context.Cancellation.IsCancellationRequested)
                {
                    return;
                }
                if (copied)
                {
                    copy.Icon = ArcIcons.Success();
                    copy.Content = "Copied";
                }
                else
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
        var preview = Command("Preview draft");
        preview.Click += (_, _) => status.Text = "Draft preview opened";
        var split = new SplitButton { Content = "Duplicate draft", OpenIndicator = ArcIcons.MenuChevron() };
        split.Styles.Add(ArcSplitButtonStyles.CreateAnchorStyle());
        var moreActions = new StackPanel { Spacing = 4 };
        var flyout = new Flyout { Content = moreActions };
        split.Flyout = flyout;
        split.Click += (_, _) => status.Text = "Draft duplicated";
        foreach (var name in new[] { "Rename draft", "Archive example" })
        {
            var menuAction = Command(name);
            menuAction.Click += (_, _) =>
            {
                status.Text = name == "Rename draft" ? "Draft renamed" : "Example archived";
                flyout.Hide();
            };
            moreActions.Children.Add(menuAction);
        }

        var zoomOut = Command("−");
        var zoomIn = Command("+");
        var resetZoom = Command("100%");
        AutomationProperties.SetName(zoomOut, "Zoom out");
        AutomationProperties.SetName(zoomIn, "Zoom in");
        AutomationProperties.SetName(resetZoom, "Reset zoom");
        var sheet = new Border
        {
            Width = 120, Height = 68, CornerRadius = new CornerRadius(10), Background = Brushes.GhostWhite,
            BorderBrush = Brushes.SlateGray, BorderThickness = new Thickness(1),
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center
        };
        var zoom = 100;
        zoomOut.Click += (_, _) => SetZoom(zoom - 25);
        zoomIn.Click += (_, _) => SetZoom(zoom + 25);
        resetZoom.Click += (_, _) => SetZoom(100);

        var documentGroup = ArcCommandGroup.Create(copy, preview, split);
        documentGroup.HorizontalAlignment = HorizontalAlignment.Left;
        var zoomGroup = ArcCommandGroup.Create(zoomOut, resetZoom, zoomIn);
        zoomGroup.HorizontalAlignment = HorizontalAlignment.Left;
        return new StackPanel
        {
            Spacing = 12,
            Children =
            {
                new TextBlock { Text = "Document actions", FontWeight = FontWeight.SemiBold },
                documentGroup, status,
                new TextBlock { Text = "Canvas zoom", FontWeight = FontWeight.SemiBold },
                zoomGroup,
                new Border { Height = 150, Child = sheet, ClipToBounds = true }
            }
        };

        void SetZoom(int value)
        {
            zoom = Math.Clamp(value, 50, 200);
            resetZoom.Content = $"{zoom}%";
            sheet.RenderTransform = new ScaleTransform(zoom / 100d, zoom / 100d);
            zoomOut.IsEnabled = zoom > 50;
            zoomIn.IsEnabled = zoom < 200;
        }
    }

    private static Button Command(string content) =>
        new() { Content = content, Color = ButtonColor.Default, Variant = ButtonVariant.Text };
}
