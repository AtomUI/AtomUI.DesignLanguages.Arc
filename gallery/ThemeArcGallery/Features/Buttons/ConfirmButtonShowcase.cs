using ArcDesktopExamples;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;

namespace ThemeArcGallery.Features.Buttons;

internal static class ConfirmButtonShowcase
{
    internal static Control Create(GalleryPreviewContext context)
    {
        var mode = new ComboBox { ItemsSource = new[] { "Press", "Hold", "Countdown" }, SelectedIndex = 0, Width = 160 };
        AutomationProperties.SetName(mode, "Confirmation method");
        var fail = new CheckBox { Content = "Fail the next discard" };
        var controls = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            Children = { mode, fail }
        };
        var confirm = ConfirmDraftExample.Create(() => (ArcConfirmationMethod)mode.SelectedIndex, DiscardAsync, RestoreAsync);
        return new StackPanel { Spacing = 10, Children = { controls, confirm } };

        async Task<bool> DiscardAsync(CancellationToken cancellation)
        {
            var shouldFail = fail.IsChecked == true;
            fail.IsChecked = false;
            await RestoreAsync(cancellation);
            return !shouldFail;
        }

        async Task<bool> RestoreAsync(CancellationToken cancellation)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, context.Cancellation);
            await Task.Delay(350, linked.Token);
            return true;
        }
    }
}
