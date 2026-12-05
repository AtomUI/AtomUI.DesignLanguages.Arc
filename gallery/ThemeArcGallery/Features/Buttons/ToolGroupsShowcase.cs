using AtomUI.Icons.AntDesign;
using Avalonia.Controls;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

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
}
