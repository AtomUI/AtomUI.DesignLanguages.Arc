using AtomUI;
using AtomUI.Animations;
using AtomUI.Controls.Themes.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using TextBlock = Avalonia.Controls.TextBlock;
using SelectableTextBlock = Avalonia.Controls.SelectableTextBlock;
using ToolTip = Avalonia.Controls.ToolTip;

namespace ThemeArcGallery.Features.Buttons;

internal static class ActionButtonShowcases
{
    internal static Control Action(GalleryPreviewContext context)
    {
        var fail = new CheckBox { Content = "Fail the next save" };
        var error = LiveStatus();
        error.IsVisible = false;
        var save = new ActionButton
        {
            Label = "Save preferences",
            HorizontalAlignment = HorizontalAlignment.Center,
            Action = async cancellation =>
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, context.Cancellation);
                error.IsVisible = false;
                var shouldFail = fail.IsChecked == true;
                fail.IsChecked = false;
                await Task.Delay(500, linked.Token);
                if (shouldFail)
                {
                    throw new InvalidOperationException("Example save failed.");
                }
            }
        };
        save.ActionFailed += (_, _) =>
        {
            error.Text = "Action failed. Try again.";
            error.IsVisible = true;
        };
        save.GetObservable(ArcMotion.ModeProperty).Subscribe(mode =>
        {
            save.IsReducedMotion = mode == ArcMotionMode.Reduced;
            Motion.SetIsEnabled(save, mode != ArcMotionMode.Off);
        });
        var actionSlot = new Border
        {
            MinWidth = 192,
            UseLayoutRounding = false,
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = save
        };
        return new StackPanel { Spacing = 12, Children = { fail, actionSlot, error } };
    }

    internal static Control Copy(GalleryPreviewContext context)
    {
        const string reference = "https://uiarc.dev/components/copy-button";
        var status = LiveStatus();
        var copy = ArcActionButtons.CreateCopy(reference, "Copy link",
            (text, cancellation) => context.Services.CopyTextAsync(context.Window, text, cancellation),
            value => ShowReceipt(status, value, "Copied"));
        return new StackPanel
        {
            Spacing = 12,
            Children = { new SelectableTextBlock { Text = reference }, copy, status }
        };
    }

    internal static Control Swap(GalleryPreviewContext context)
    {
        var status = LiveStatus();
        var active = false;
        var fail = new CheckBox { Content = "Fail the next change" };
        var button = new Button
        {
            Color = ButtonColor.Default, Variant = ButtonVariant.Outlined,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var forward = ArcIcons.Forward();
        var success = ArcIcons.Success();
        _ = new ArcButtonAction(button, async cancellation =>
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, context.Cancellation);
            var shouldFail = fail.IsChecked == true;
            fail.IsChecked = false;
            await Task.Delay(450, linked.Token);
            if (!shouldFail)
            {
                active = !active;
            }
            return !shouldFail;
        }, state =>
        {
            var action = active ? "Stop following" : "Follow updates";
            button.Content = state == ArcButtonActionState.Working ? "Updating" : action;
            AutomationProperties.SetName(button, action);
            button.Icon = active ? success : forward;
            status.Text = state switch
            {
                ArcButtonActionState.Working => "Updating",
                ArcButtonActionState.Succeeded => active ? "Following updates" : "Updates stopped",
                ArcButtonActionState.Failed => "Could not change notifications",
                ArcButtonActionState.Cancelled => "Cancelled",
                _ => null
            };
        });

        return new StackPanel { Spacing = 12, Children = { fail, button, status } };
    }

    internal static Control IconMorph(GalleryPreviewContext _)
    {
        var menu = new TextBlock { Text = "Document actions", IsVisible = false };
        var row = new WrapPanel
        {
            ItemSpacing = 8,
            LineSpacing = 8,
            Children =
            {
                Create(ArcIconMorphKind.Menu, "Open menu", "Close menu", open => menu.IsVisible = open),
                Create(ArcIconMorphKind.Play, "Show pause", "Show play"),
                Create(ArcIconMorphKind.Plus, "Show check mark", "Show plus"),
                Create(ArcIconMorphKind.Copy, "Show copy confirmation", "Show copy sheets"),
                Create(ArcIconMorphKind.Theme, "Show moon", "Show sun"),
                Create(ArcIconMorphKind.Chevron, "Point up", "Point down"),
                Create(ArcIconMorphKind.Bell, "Enable notifications", "Mute notifications"),
                Create(ArcIconMorphKind.Heart, "Like", "Unlike")
            }
        };
        return new StackPanel { Spacing = 12, Children = { row, menu } };

        static Button Create(ArcIconMorphKind kind, string idleLabel, string activeLabel, Action<bool>? apply = null)
        {
            var glyph = new ArcIconMorph(kind);
            var button = new Button { Icon = glyph.Icon, Variant = ButtonVariant.Outlined };
            AutomationProperties.SetName(button, idleLabel);
            ToolTip.SetTip(button, idleLabel);
            button.Click += (_, _) =>
            {
                glyph.IsActive = !glyph.IsActive;
                var next = glyph.IsActive ? activeLabel : idleLabel;
                AutomationProperties.SetName(button, next);
                ToolTip.SetTip(button, next);
                apply?.Invoke(glyph.IsActive);
            };
            return button;
        }
    }

    internal static TextBlock LiveStatus()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }

    private static void ShowReceipt(TextBlock status, string value, string buttonReceipt)
    {
        status.Height = string.IsNullOrEmpty(value) || value == buttonReceipt ? 0 : double.NaN;
        status.Text = value;
    }
}
