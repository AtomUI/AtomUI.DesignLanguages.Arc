using System.Diagnostics;
using AtomUI.Controls;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.AntDesign;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Accounts;
using Button = AtomUI.Desktop.Controls.Button;
using Flyout = AtomUI.Desktop.Controls.Flyout;
using ScrollViewer = AtomUI.Desktop.Controls.ScrollViewer;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Features.Welcome;

internal static partial class WelcomeShowcases
{
    internal static Control LogoMarquee(GalleryPreviewContext _)
    {
        const double sequenceWidth = 440;
        var teams = new (string Label, Func<PathIcon> Artwork)[]
        {
            ("GitHub", () => new GithubOutlined()), ("Gitee", () => new GiteeOutlined()),
            ("Gallery", () => new AppstoreOutlined()), ("Source", () => new CodeOutlined())
        };
        var stage = new Canvas { Name = "LogoMarqueeViewport", Width = sequenceWidth, Height = 68, ClipToBounds = true };
        var first = Sequence();
        var duplicate = Sequence();
        duplicate.IsHitTestVisible = false;
        AutomationProperties.SetAccessibilityView(duplicate, AccessibilityView.Raw);
        var offset = new TranslateTransform();
        var track = new StackPanel
        {
            Name = "LogoMarqueeTrack", Orientation = Orientation.Horizontal, RenderTransform = offset,
            Children = { first, duplicate }
        };
        stage.Children.Add(track);
        var pause = Command("Pause marquee");
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        var readout = Status();
        var running = true;
        var visible = false;
        var timestamp = Stopwatch.GetTimestamp();
        stage.EffectiveViewportChanged += (_, args) =>
        {
            visible = args.EffectiveViewport.Intersect(new Rect(stage.Bounds.Size)).Width > 0 &&
                      args.EffectiveViewport.Intersect(new Rect(stage.Bounds.Size)).Height > 0;
            Refresh();
        };
        stage.GetObservable(ArcMotion.ModeProperty).Subscribe(_ => Refresh());
        stage.DetachedFromVisualTree += (_, _) =>
        {
            visible = false;
            timer.Stop();
        };
        pause.Click += (_, _) =>
        {
            running = !running;
            pause.Content = running ? "Pause marquee" : "Resume marquee";
            Refresh();
        };
        timer.Tick += (_, _) =>
        {
            var now = Stopwatch.GetTimestamp();
            offset.X = (offset.X - Stopwatch.GetElapsedTime(timestamp, now).TotalSeconds * 48) % sequenceWidth;
            timestamp = now;
        };
        return Column(stage, pause, readout);

        void Refresh()
        {
            var animated = ArcMotion.GetMode(stage) == ArcMotionMode.Standard;
            if (!animated)
            {
                offset.X = 0;
            }
            duplicate.IsVisible = animated;
            pause.IsEnabled = animated;
            readout.Text = !animated ? "Static sequence" : running ? "Marquee running" : "Marquee paused";
            if (animated && running && visible && stage.IsAttachedToVisualTree())
            {
                if (!timer.IsEnabled)
                {
                    timestamp = Stopwatch.GetTimestamp();
                    timer.Start();
                }
            }
            else
            {
                timer.Stop();
            }
        }

        StackPanel Sequence()
        {
            var row = new StackPanel { Width = sequenceWidth, Orientation = Orientation.Horizontal };
            foreach (var (label, artwork) in teams)
            {
                var icon = artwork();
                icon.Width = 17;
                icon.Height = 17;
                var block = new Border
                {
                    Width = 104, Height = 53, Margin = new Thickness(3, 6),
                    CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 8),
                    Child = Row(icon, new TextBlock { Text = label, FontWeight = FontWeight.SemiBold })
                };
                block.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
                row.Children.Add(block);
            }
            return row;
        }
    }

    internal static Control SiteHeader(GalleryPreviewContext context)
    {
        var sections = new[] { "Outline", "Drafts", "Activity" };
        var navigation = new Segmented { ItemsSource = sections, SelectedIndex = 0 };
        var menu = Command("Workspace menu");
        var settings = Command("Workspace settings");
        var reset = Command("Return to outline");
        var flyout = new Flyout { ShouldUseOverlayPopup = true, Content = Column(settings, reset) };
        menu.Flyout = flyout;
        var backdrop = new Border { Name = "WelcomeNavigationBackdrop", IsVisible = false, IsHitTestVisible = false };
        backdrop.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorBgContainer));
        var menuBar = new Grid
        {
            Children =
            {
                backdrop,
                new WrapPanel
                {
                    ItemSpacing = 6, Margin = new Thickness(8),
                    Children = { new TextBlock { Text = "Arc Studio", FontWeight = FontWeight.Bold,
                        VerticalAlignment = VerticalAlignment.Center }, navigation, menu }
                }
            }
        };
        var items = new StackPanel { Spacing = 6, Margin = new Thickness(8, 5, 14, 5) };
        var viewport = new ScrollViewer
        {
            Name = "SiteHeaderViewport", Content = items, VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
        var frame = new Grid { Height = 330, MaxWidth = 535, RowDefinitions = new RowDefinitions("Auto,*"), Children = { menuBar, viewport } };
        Grid.SetRow(viewport, 1);
        var outer = new Border { Child = frame, CornerRadius = new CornerRadius(12), ClipToBounds = true };
        outer.Bind(Border.BackgroundProperty, new DynamicResourceExtension(SharedTokenKind.ColorFillSecondary));
        var result = Status();
        navigation.SelectionChanged += (_, _) => Refresh();
        viewport.GetObservable(ScrollViewer.OffsetProperty).Subscribe(offset => backdrop.IsVisible = offset.Y > 34);
        flyout.Opened += (_, _) => settings.Focus();
        flyout.Closed += (_, _) =>
        {
            if (!context.Cancellation.IsCancellationRequested)
            {
                menu.Focus();
            }
        };
        settings.Click += (_, _) =>
        {
            flyout.Hide();
            result.Text = "Workspace settings opened";
            var panel = new TextBlock { Text = "Workspace settings · Demo preferences" };
            items.Children.Insert(0, panel);
            viewport.Offset = default;
        };
        reset.Click += (_, _) =>
        {
            flyout.Hide();
            navigation.SelectedIndex = 0;
            viewport.Offset = default;
            Refresh();
        };
        Refresh();
        return new StackPanel { Spacing = 9, Children = { outer, result } };

        void Refresh()
        {
            var section = sections[Math.Max(0, navigation.SelectedIndex)];
            result.Text = $"{section} active";
            items.Children.Clear();
            for (var index = 1; index <= 16; index++)
            {
                items.Children.Add(new Border
                {
                    Padding = new Thickness(9, 6),
                    Child = new TextBlock { Text = $"{section} entry {index:00}" }
                });
            }
        }
    }

    internal static Control SiteFooter(GalleryPreviewContext _)
    {
        var layout = new Segmented { ItemsSource = new[] { "Columns", "Stacked" }, SelectedIndex = 0 };
        var groups = new ContentControl();
        var receipt = Status();
        var detail = new ContentControl();
        var email = new LineEdit { Width = 257, PlaceholderText = "Email address" };
        AutomationProperties.SetName(email, "Footer subscription email");
        var subscribe = Command("Subscribe to the digest");
        var subscribers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        subscribe.Click += (_, _) =>
        {
            var address = email.Text?.Trim() ?? string.Empty;
            if (!AccountShowcases.ValidEmail(address))
            {
                email.Status = InputControlStatus.Error;
                receipt.Text = "Enter a valid email address";
                email.Focus();
                return;
            }
            receipt.Text = subscribers.Add(address) ? "Demo digest subscription saved" : "This address is already subscribed";
        };
        email.TextChanged += (_, _) => email.ClearValue(LineEdit.StatusProperty);
        layout.SelectionChanged += (_, _) => BuildGroups();
        BuildGroups();
        return Column(layout, new TextBlock { Text = "Arc Studio", FontWeight = FontWeight.SemiBold, FontSize = 18 },
            groups, detail, email, subscribe, receipt);

        void BuildGroups()
        {
            var headings = new[]
            {
                (Name: "Workspace", Links: new[] { "Drafts", "Review queue" }),
                (Name: "Resources", Links: new[] { "Component guide", "Keyboard help" }),
                (Name: "Project", Links: new[] { "Source", "Release notes" })
            };
            var panel = new StackPanel
            {
                Name = "FooterLinkGroups", Orientation = layout.SelectedIndex == 0 ? Orientation.Horizontal : Orientation.Vertical,
                Spacing = 19
            };
            foreach (var heading in headings)
            {
                var group = Column(new TextBlock { Text = heading.Name, FontWeight = FontWeight.SemiBold });
                foreach (var link in heading.Links)
                {
                    var item = Command(link);
                    item.Click += (_, _) => detail.Content = new TextBlock
                    {
                        Text = $"{link} opened in the demo workspace"
                    };
                    group.Children.Add(item);
                }
                panel.Children.Add(group);
            }
            groups.Content = panel;
        }
    }

    private static Button Command(string caption) => new() { Content = caption, HorizontalAlignment = HorizontalAlignment.Left };

    private static Segmented Variants(params string[] names) => new() { ItemsSource = names, SelectedIndex = 0 };

    private static WrapPanel Row(params Control[] items)
    {
        var row = new WrapPanel { ItemSpacing = 8 };
        row.Children.AddRange(items);
        return row;
    }

    private static StackPanel Column(params Control[] items)
    {
        var panel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Left, Spacing = 9 };
        panel.Children.AddRange(items);
        return panel;
    }

    private static TextBlock Status()
    {
        var status = new TextBlock();
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        return status;
    }
}
