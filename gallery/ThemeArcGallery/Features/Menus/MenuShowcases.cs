using AtomUI;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Avatar = AtomUI.Controls.Avatar;
using Button = AtomUI.Desktop.Controls.Button;
using ContextMenu = AtomUI.Desktop.Controls.ContextMenu;
using MenuFlyout = AtomUI.Desktop.Controls.MenuFlyout;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Menus;

internal static class MenuShowcases
{
    internal static Control Dropdown(GalleryPreviewContext _)
    {
        var status = Status();
        var button = new DropdownButton
        {
            Content = "Draft actions", HorizontalAlignment = HorizontalAlignment.Right,
            OpenIndicator = ArcIcons.MenuChevron()
        };
        var menu = Menu(PlacementMode.BottomEdgeAlignedRight);
        menu.Items.Add(Item("Duplicate draft", () => status.Text = "Draft duplicated"));
        menu.Items.Add(Item("Export draft", () => status.Text = "Draft exported"));
        menu.Items.Add(new MenuItem { Header = "Archive draft", IsEnabled = false });
        button.Flyout = menu;
        return new StackPanel { Spacing = 8, Children = { button, status } };
    }

    internal static Control Context(GalleryPreviewContext _)
    {
        var status = Status();
        var group = new StackPanel { Spacing = 8 };
        foreach (var title in new[] { "Design notes", "Release draft" })
        {
            var row = new Button { Content = title, HorizontalAlignment = HorizontalAlignment.Stretch };
            var context = new ContextMenu { ShouldUseOverlayPopup = true };
            var pinned = false;
            var pin = new MenuItem { Header = "Pin draft" };
            pin.Click += (_, _) =>
            {
                pinned = !pinned;
                row.Content = pinned ? $"{title} · Pinned" : title;
                pin.Header = pinned ? "Unpin draft" : "Pin draft";
                status.Text = pinned ? $"{title} pinned" : $"{title} unpinned";
            };
            context.Items.Add(pin);
            context.Items.Add(Item("Inspect draft", () => status.Text = $"Inspecting {title}"));
            context.Closed += (_, _) =>
            {
                if (row.IsAttachedToVisualTree())
                {
                    row.Focus();
                }
            };
            row.ContextMenu = context;
            row.KeyDown += (_, args) =>
            {
                if (!context.IsOpen && (args.Key == Key.Apps ||
                    args.Key == Key.F10 && args.KeyModifiers.HasFlag(KeyModifiers.Shift)))
                {
                    args.Handled = true;
                    context.Open(row);
                }
            };
            AutomationProperties.SetHelpText(row, "Right-click or press Shift+F10 for draft actions");
            group.Children.Add(row);
        }
        group.Children.Add(status);
        group.MaxWidth = 340;
        group.HorizontalAlignment = HorizontalAlignment.Left;
        return group;
    }

    internal static Control User(GalleryPreviewContext context)
    {
        var portrait = new Avatar { Text = "AS", Size = 28 };
        var identity = new TextBlock { Text = "Ada Sun", VerticalAlignment = VerticalAlignment.Center };
        var status = Status();
        var button = new DropdownButton
        {
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal, Spacing = 8, Children = { portrait, identity }
            },
            OpenIndicator = ArcIcons.MenuChevron(), HorizontalAlignment = HorizontalAlignment.Right
        };
        AutomationProperties.SetName(button, "Account menu for Ada Sun");
        var menu = Menu(PlacementMode.BottomEdgeAlignedRight);
        var profile = Item("Account settings", () => status.Text = "Viewing Ada Sun’s account settings");
        var presence = Item("Set away", () =>
        {
            var away = Equals(identity.Text, "Ada Sun");
            identity.Text = away ? "Ada Sun · Away" : "Ada Sun";
            AutomationProperties.SetName(button, away ? "Account menu for Ada Sun, away" : "Account menu for Ada Sun");
            status.Text = away ? "Availability set to Away" : "Availability set to Available";
        });
        presence.Click += (_, _) => presence.Header = Equals(identity.Text, "Ada Sun") ? "Set away" : "Set available";
        var light = new MenuItem { Header = "Light appearance" };
        var dark = new MenuItem { Header = "Dark appearance" };
        var system = new MenuItem { Header = "Follow system appearance" };
        light.Click += async (_, _) => await SelectTheme(ThemeAppearance.Light, "Light appearance");
        dark.Click += async (_, _) => await SelectTheme(ThemeAppearance.Dark, "Dark appearance");
        system.Click += async (_, _) => await SelectTheme(null, "Following system appearance");
        var sign = new MenuItem { Header = "Sign out of sample" };
        sign.Click += (_, _) =>
        {
            var signingOut = profile.IsEnabled;
            profile.IsEnabled = !signingOut;
            presence.IsEnabled = !signingOut;
            sign.Header = signingOut ? "Sign back in" : "Sign out of sample";
            status.Text = signingOut ? "Signed out of the sample account" : "Signed in to the sample account";
        };

        foreach (var item in new[] { profile, presence, light, dark, system, sign })
        {
            menu.Items.Add(item);
        }
        button.Flyout = menu;
        return new StackPanel { Spacing = 8, Children = { button, status } };

        async Task SelectTheme(ThemeAppearance? appearance, string feedback)
        {
            if (context.Window is GalleryWindow gallery && await gallery.SelectAppearanceAsync(appearance, context.Cancellation))
            {
                status.Text = feedback;
            }
        }
    }

    private static MenuFlyout Menu(PlacementMode placement) => new()
    {
        ShouldUseOverlayPopup = true, RequestedPlacement = placement
    };

    private static MenuItem Item(string header, Action action)
    {
        var item = new MenuItem { Header = header };
        item.Click += (_, _) => action();
        return item;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }
}
