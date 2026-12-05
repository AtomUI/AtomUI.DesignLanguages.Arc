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
}
