using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using ProgressBar = AtomUI.Desktop.Controls.ProgressBar;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Gestures;

internal static class HoldToConfirmShowcase
{
    internal static Control Create(GalleryPreviewContext _)
    {
        var duration = TimeSpan.FromMilliseconds(1200);
        var button = new Button
        {
            Content = "Hold to archive",
            Icon = ArcIcons.Forward(),
            Variant = ButtonVariant.Solid,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var progress = new ProgressBar { Width = 144, Maximum = 1, IsProgressInfoVisible = false, IsMotionEnabled = false, HorizontalAlignment = HorizontalAlignment.Left };
        var reset = new Button { Content = "Restore draft", Variant = ButtonVariant.Outlined, IsEnabled = false };
        var action = new ArcButtonHold(button, duration, value => progress.Value = value, () =>
        {
            button.Content = "Archived";
            button.Icon = ArcIcons.Success();
            reset.IsEnabled = true;
        });
        AutomationProperties.SetHelpText(button, "Hold the button, Space, or Enter for 1.2 seconds");
        AutomationProperties.SetName(progress, "Hold progress");
        reset.Click += (_, _) =>
        {
            action.Reset();
            button.Content = "Hold to archive";
            button.Icon = ArcIcons.Forward();
            button.Focus();
            reset.IsEnabled = false;
        };
        return new StackPanel
        {
            Spacing = 10,
            Children =
            {
                new TextBlock { Text = "Hold the button, Space, or Enter for 1.2 seconds." },
                new WrapPanel { ItemSpacing = 8, Children = { button, reset } },
                progress
            }
        };
    }
}
