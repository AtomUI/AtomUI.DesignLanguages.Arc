using AtomUI.Controls;
using AtomUI.Controls.Commons;
using AtomUI.Controls.Themes.Arc;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avatar = AtomUI.Controls.Avatar;
using Button = AtomUI.Desktop.Controls.Button;
using Expander = AtomUI.Desktop.Controls.Expander;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using TextBlock = Avalonia.Controls.TextBlock;
using ToolTip = AtomUI.Desktop.Controls.ToolTip;

namespace ThemeArcGallery.Features.Content;

internal static class ContentShowcases
{
    private static readonly byte[] Profile = Convert.FromBase64String(
        "iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAIAAAD8GO2jAAAAcUlEQVR4nO3T2w2AIAyFYdZxCVdhUddgBefwlUhpD8RWSE7S1/5fwiVd5XadRGAb4DhzPR8Dr/qQYQNiHTcMQKmDBoHlAfdXpBjIIgq0Brj19xGZN4wwXQCsm4YMDNV1QwAm6ooRDkzXewYBAgQCfvIDFjY87fKh0FEAAAAASUVORK5CYII=");

    internal static Control Avatar(GalleryPreviewContext _)
    {
        var image = new BytesImageSource(Profile, "Sample profile");
        var loaded = Person("Ada Sun, online", "AS");
        var bad = Person("Morgan Lee", "ML", 48);
        var progress = new TextBlock();
        AutomationProperties.SetLiveSetting(progress, AutomationLiveSetting.Polite);
        var fallback = new TextBlock();
        AutomationProperties.SetLiveSetting(fallback, AutomationLiveSetting.Polite);
        loaded.ImageOpened += (_, args) => progress.Text = args.Origin == ImageLoadOrigin.DecodedMemory
            ? "Profile loaded from cache" : "Profile loaded";
        loaded.ImageFailed += (_, _) => progress.Text = "Profile unavailable";
        bad.ImageOpened += (_, args) => fallback.Text = args.IsFallback ? "Fallback image shown" : "Profile loaded";
        bad.ImageFailed += (_, _) => fallback.Text = "Showing initials";
        loaded.Source = image;
        bad.Source = new BytesImageSource(new byte[] { 0, 1, 2, 3 }, "Unavailable profile");
        bad.FallbackSource = ArcAvatarImages.BorrowDrawing(new DrawingImage
        {
            Drawing = new GeometryDrawing
            {
                Brush = Brushes.SeaGreen,
                Geometry = new EllipseGeometry(new Rect(0, 0, 24, 24))
            }
        });
        var again = Command("Load again");
        again.Click += (_, _) =>
        {
            loaded.Source = null;
            loaded.Source = image;
        };
        var badge = new DotBadge
        {
            DecoratedTarget = loaded, Status = DotBadgeStatus.Success,
            IsBordered = true, Offset = new Point(-4, 4)
        };
        var images = new WrapPanel
        {
            ItemSpacing = 14,
            Children = { badge, bad, Person("Theo Park", "TP", 88) }
        };
        return new StackPanel { Spacing = 10, Children = { images, again, progress, fallback } };
    }

    internal static Control AvatarGroup(GalleryPreviewContext _)
    {
        var group = new AvatarGroup { MaxDisplayCount = 2, HorizontalAlignment = HorizontalAlignment.Left };
        group.Children.Add(Person("Ada Sun", "AS"));
        group.Children.Add(Person("Morgan Lee", "ML"));
        group.Children.Add(Person("Theo Park", "TP"));
        var extra = Person("Remy Soto", "RS");
        var change = Command("Add member");
        change.Click += (_, _) =>
        {
            if (group.Children.Contains(extra))
            {
                group.Children.Remove(extra);
                change.Content = "Add member";
            }
            else
            {
                group.Children.Add(extra);
                change.Content = "Remove member";
            }
            UpdateName();
        };
        UpdateName();
        return new StackPanel { Spacing = 10, Children = { group, change } };

        void UpdateName() =>
            AutomationProperties.SetName(group, $"Team members, {group.Children.Count} total, {group.Children.Count - 2} more");
    }

    internal static Control Badge(GalleryPreviewContext _)
    {
        var word = new DotBadge { Status = DotBadgeStatus.Success, Text = "Published" };
        var count = new CountBadge { Count = 8, OverflowCount = 9 };
        var toggle = Command("Add notifications");
        toggle.Click += (_, _) =>
        {
            var next = count.Count == 8;
            count.Count = next ? 12 : 8;
            toggle.Content = next ? "Reset notifications" : "Add notifications";
            UpdateName();
        };
        UpdateName();
        return new StackPanel
        {
            Spacing = 10,
            Children =
            {
                new WrapPanel { ItemSpacing = 16, Children = { word, count } },
                toggle
            }
        };

        void UpdateName() => AutomationProperties.SetName(count, $"{count.Count} notifications");
    }

    internal static Control Card(GalleryPreviewContext _)
    {
        var details = Command("View details");
        var close = Command("Close details");
        var panel = new StackPanel
        {
            Spacing = 10,
            Children = { new TextBlock { Text = "Updated just now by the design team." }, close }
        };
        var flyout = new Flyout
        {
            Content = panel, ShouldUseOverlayPopup = true, RequestedPlacement = PlacementMode.BottomEdgeAlignedLeft
        };
        details.Flyout = flyout;
        flyout.Opened += (_, _) => close.Focus();
        close.Click += (_, _) => flyout.Hide();
        return new Card
        {
            Header = "Design review",
            IsHoverable = true,
            Width = 350,
            HorizontalAlignment = HorizontalAlignment.Left,
            Content = new StackPanel
            {
                Spacing = 12,
                Children =
                {
                    Person("Ada Sun", "AS"),
                    new TextBlock { Text = "Review proposed changes to the draft." },
                    details
                }
            }
        };
    }

    internal static Control ExpandableCard(GalleryPreviewContext _)
    {
        var details = new StackPanel
        {
            Spacing = 10,
            Children =
            {
                new TextBlock { Text = "Review the new navigation labels." },
                new TextBlock { Text = "Confirm all keyboard actions." },
                new TextBlock { Text = "Send the draft to the team." }
            }
        };
        var expander = new Expander { Name = "DraftCardDetails", Header = "Draft checklist", Content = details };
        var card = new Card
        {
            Name = "ExpandableDraftCard", Width = 366, HorizontalAlignment = HorizontalAlignment.Left, Content = expander
        };
        return new StackPanel
        {
            Spacing = 10,
            Children = { card, Command("Open next draft") }
        };
    }

    internal static Control EmptyState(GalleryPreviewContext _)
    {
        var host = new ContentControl();
        var add = Command("Restore sample drafts");
        var clear = Command("Clear sample drafts");
        var illustration = ArcIcons.Copy();
        illustration.Width = 46;
        illustration.Height = 46;
        var empty = new Empty
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            MinWidth = 260,
            Image = illustration,
            Description = new StackPanel
            {
                Spacing = 5,
                Children =
                {
                    new TextBlock { Text = "No drafts yet", FontWeight = FontWeight.SemiBold, TextAlignment = TextAlignment.Center },
                    new TextBlock { Text = "Saved drafts will appear here." }
                }
            },
            Footer = add
        };
        var items = new ListBox
        {
            ItemsSource = new[] { "Release notes", "Design review" }, Width = 260,
            HorizontalAlignment = HorizontalAlignment.Left
        };
        var list = new StackPanel { Spacing = 10, Children = { items, clear } };
        host.Content = empty;
        add.Click += (_, _) =>
        {
            host.Content = list;
            host.UpdateLayout();
            clear.Focus();
        };
        clear.Click += (_, _) =>
        {
            host.Content = empty;
            host.UpdateLayout();
            add.Focus();
        };
        return host;
    }

    private static Avatar Person(string name, string initials, double? size = null)
    {
        var avatar = new Avatar { Text = initials };
        if (size.HasValue)
        {
            avatar.Size = size.Value;
        }
        AutomationProperties.SetName(avatar, name);
        ToolTip.SetTip(avatar, name);
        return avatar;
    }

    private static Button Command(string label) => new()
    {
        Content = label, Variant = ButtonVariant.Outlined, HorizontalAlignment = HorizontalAlignment.Left
    };
}
