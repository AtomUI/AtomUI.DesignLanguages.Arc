using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Icons.AntDesign;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Button = AtomUI.Desktop.Controls.Button;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;
using TextBlock = Avalonia.Controls.TextBlock;
using ToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace ThemeArcGallery.Features.Buttons;

internal static class ToolGroupsShowcase
{
    internal static Control Split(GalleryPreviewContext _)
    {
        var status = ActionButtonShowcases.LiveStatus();
        var count = 0;
        var split = new SplitButton { Name = "BasicSplitButton", Content = "Save draft" };
        split.Click += (_, _) => status.Text = $"Draft saves: {++count}";
        var plain = new MenuItem { Header = "Save a copy", Icon = new CopyOutlined() };
        var alternate = new MenuItem { Header = "Export draft", Icon = new ExportOutlined() };
        split.Flyout = new MenuFlyout
        {
            ShouldUseOverlayPopup = true,
            Items = { plain, alternate }
        };
        plain.Click += (_, _) => status.Text = "Copy saved";
        alternate.Click += (_, _) => status.Text = "Draft exported";
        return new StackPanel { Spacing = 8, Children = { split, status } };
    }

    internal static Control Floating(GalleryPreviewContext _)
    {
        var status = ActionButtonShowcases.LiveStatus();
        var alignment = new[] { "Move up", "Duplicate", "Add below" };
        var controls = new[]
        {
            Action(alignment[0], new ArcIconMorph(ArcIconMorphKind.Chevron, initiallyActive: true).Icon),
            Action(alignment[1], ArcIcons.Copy()),
            Action(alignment[2], ArcIcons.Add())
        };
        var counts = new int[alignment.Length];
        for (var i = 0; i < controls.Length; i++)
        {
            var index = i;
            controls[i].Click += (_, _) => status.Text = $"{alignment[index]}: {++counts[index]}";
        }
        var group = ArcCommandGroup.Create(Orientation.Vertical, controls);
        group.HorizontalAlignment = HorizontalAlignment.Left;
        return new StackPanel { Spacing = 8, Children = { group, status } };
    }

    internal static Control Expanding(GalleryPreviewContext context)
    {
        return ArcExpandingCommandGroup.Create(
            new(Action("Save", ArcIcons.Success()), "Save", "Saved", Complete),
            new(Action("Duplicate draft", ArcIcons.Copy()), "Duplicate draft", "Duplicated", Complete),
            new(Action("Add note", ArcIcons.Add()), "Add note", "Added", Complete));

        async Task<bool> Complete(CancellationToken cancellation)
        {
            using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellation, context.Cancellation);
            await Task.Delay(220, linked.Token);
            return true;
        }
    }

    private static Button Action(string label, PathIcon icon)
    {
        var button = new Button { Icon = icon, Variant = ButtonVariant.Text };
        AutomationProperties.SetName(button, label);
        ToolTip.SetTip(button, label);
        ToolTip.SetShowDelay(button, 500);
        return button;
    }
}
