using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;
using ThemeArcGallery.Features.Community;
using ThemeArcGallery.Features.Overview;
using Button = AtomUI.Desktop.Controls.Button;
using CheckBox = AtomUI.Desktop.Controls.CheckBox;
using ComboBox = AtomUI.Desktop.Controls.ComboBox;
using ListBox = AtomUI.Desktop.Controls.ListBox;
using Menu = AtomUI.Desktop.Controls.Menu;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;
using SelectableTextBlock = Avalonia.Controls.SelectableTextBlock;
using TabControl = AtomUI.Desktop.Controls.TabControl;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Tests;

public sealed class GalleryShellTests
{
    [Fact]
    public void PageNamesAndAtomUIControlNamesUseTheSameCatalog()
    {
        var titleMatch = Assert.Single(GalleryCatalog.Find("Button group"), page => page.Slug == "button-group");
        var compactSpace = GalleryCatalog.Find("AtomUI.Desktop.Controls.CompactSpace");
        Assert.Contains(compactSpace, page => page.Slug == "desktop-layout");
        Assert.Contains(titleMatch, GalleryCatalog.Find("AtomUI.Desktop.Controls.Arc.ButtonGroup"));
        Assert.Contains(titleMatch, GalleryCatalog.Find("Button"));
        Assert.Equal("https://uiarc.dev/components/button-group", titleMatch.Reference?.AbsoluteUri);
    }

    [AvaloniaFact]
    public async Task OverviewBuildsAndCopiesTheSelectedInstallInstructions()
    {
        var services = new RecordingServices();
        using var scene = new GalleryScenario("start", services: services);
        var overview = Assert.Single(scene.Controls<OverviewPageView>());
        var core = overview.FindControl<CheckBox>("DesktopCoreCheck")!;
        var colorPicker = overview.FindControl<CheckBox>("IncludeColorPicker")!;
        var dataGrid = overview.FindControl<CheckBox>("IncludeDataGrid")!;
        var inter = overview.FindControl<CheckBox>("IncludeInter")!;
        var tabs = overview.FindControl<AtomUI.Desktop.Controls.TabStrip>("InstallTabs")!;
        var code = overview.FindControl<SelectableTextBlock>("InstallCode")!;

        Assert.True(core.IsChecked);
        Assert.False(core.IsEnabled);
        Assert.StartsWith("dotnet add package AtomUI.Desktop.Controls.Themes.Arc --version ", code.Text);
        Assert.Contains("AtomUI.Desktop.Controls.ColorPicker.Themes.Arc", code.Text);
        Assert.Contains("AtomUI.Desktop.Controls.DataGrid.Themes.Arc", code.Text);
        Assert.Contains("AtomUI.Fonts.Inter", code.Text);
        scene.Click(colorPicker);
        Assert.DoesNotContain("ColorPicker", code.Text);

        scene.Click(Assert.IsType<AtomUI.Desktop.Controls.TabStripItem>(tabs.Items[1]));
        await scene.Until(() => code.Text!.StartsWith("<PackageReference", StringComparison.Ordinal));
        Assert.Contains("Include=\"AtomUI.Desktop.Controls.DataGrid.Themes.Arc\"", code.Text);

        scene.Click(Assert.IsType<AtomUI.Desktop.Controls.TabStripItem>(tabs.Items[2]));
        await scene.Until(() => code.Text!.StartsWith("Install-Package", StringComparison.Ordinal));
        Assert.Contains("AtomUI.Fonts.Inter -Version ", code.Text);

        scene.Click(Assert.IsType<AtomUI.Desktop.Controls.TabStripItem>(tabs.Items[3]));
        await scene.Until(() => code.Text!.Contains("WithInitialDesignLanguage<ArcLanguage>", StringComparison.Ordinal));
        Assert.Contains("builder.UseDesktopDataGrid();", code.Text);
        Assert.Contains(".AddDesktopDataGrid()", code.Text);
        Assert.Contains(".WithFontInter()", code.Text);
        Assert.DoesNotContain("ColorPicker", code.Text);
        scene.Click(dataGrid);
        scene.Click(inter);
        Assert.Contains("builder.UseArc();", code.Text);
        Assert.DoesNotContain("DataGrid", code.Text);
        Assert.DoesNotContain("Inter", code.Text);

        scene.Click(overview.FindControl<Button>("CopyInstallButton")!);
        Assert.Equal(code.Text, services.CopiedText);
        Assert.Same(scene.Window, services.Owner);
    }

    [AvaloniaFact]
    public async Task OverviewOpensTheSelectedLearningResource()
    {
        var services = new RecordingServices();
        using var scene = new GalleryScenario("start", services: services);
        var links = scene.Controls<Button>().Where(button => button.DataContext is OverviewLearningLink).ToArray();
        Assert.Equal(new[] { "User Manual", "API Documentation" }, links.Select(AutomationProperties.GetName));
        var api = links[1];
        api.BringIntoView();
        await scene.Until(() => scene.Window.InputHitTest(scene.Center(api)) is Visual hit &&
            hit.GetVisualAncestors().Prepend(hit).Contains(api));
        scene.Click(api);
        Assert.Equal(new Uri("https://www.atomui.net/reference/AtomUIOSS/v6.0.1"), services.OpenedReference);
    }

    [AvaloniaFact]
    public void CommunityShowsTheAtomUiChannelsAndLinksToArc()
    {
        using var scene = new GalleryScenario("community");
        var view = Assert.Single(scene.Controls<CommunityPageView>());
        Assert.True(scene.Shows("About AtomUI"));
        Assert.True(scene.Shows("Arc UI Attribution & Licensing"));
        var images = view.GetVisualDescendants().OfType<Image>().ToArray();
        Assert.Equal(new[] { "WeChat Press", "Telegram", "WeChat Group", "QQ Group" },
            images.Select(AutomationProperties.GetName));
        Assert.All(images, image => Assert.True(image.Source?.Size.Width > 0));
        var arc = view.FindControl<HyperLinkButton>("ArcRepo")!;
        Assert.Equal(new Uri("https://github.com/AtomUI/AtomUI.DesignLanguages.Arc"), arc.NavigateUri);
    }

    [AvaloniaFact]
    public async Task SharedGalleryNavigationAndTitleBarMenuUseTheAtomUiWorkspaceContract()
    {
        var window = new GalleryWindow();
        window.Show();
        try
        {
            Flush(window);
            Assert.Single(window.GetVisualDescendants().OfType<GalleryShellView>());
            var navigation = window.NavigationView.SidebarNavMenu;
            Assert.Equal(new[] { "Overview", "Community", "Components" },
                navigation.Items.OfType<NavMenuNode>().Select(node => node.Header as string));
            var components = Assert.Single(navigation.Items.OfType<NavMenuNode>(), node => Equals(node.Header, "Components"));
            var general = Assert.Single(components.Children.OfType<NavMenuNode>(), node => Equals(node.Header, "General"));
            Assert.Equal(new[] { "button", "action-button", "split-button" },
                general.Children.OfType<NavMenuNode>().Take(3).Select(node => node.ItemKey?.Value));
            Click(window, await NavigationLabel(window, navigation, "General"));
            Click(window, await NavigationLabel(window, navigation, "Button group"));
            await WaitUntil(window, () => window.ActivePage?.ViewModel?.Page.Slug == "button-group");

            var titleBar = Assert.Single(window.GetVisualDescendants().OfType<GalleryWindowTitleBar>());
            var menu = Assert.IsType<Menu>(titleBar.Menu);
            Assert.Equal(new[] { "Settings", "Theme", "Language" },
                menu.Items.OfType<MenuItem>().Select(item => item.Header as string));
            var settings = Assert.Single(menu.Items.OfType<MenuItem>(), item => Equals(item.Header, "Settings"));
            var options = Assert.Single(settings.Items.OfType<MenuItem>());
            var pin = Assert.Single(options.Items.OfType<MenuItem>(), item => Equals(item.Header, "Enable Pin"));
            Assert.True(window.IsPinCaptionButtonVisible);
            pin.IsChecked = false;
            pin.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.False(window.IsPinCaptionButtonVisible);
            pin.IsChecked = true;
            pin.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
            Assert.True(window.IsPinCaptionButtonVisible);
        }
        finally
        {
            window.Close();
        }
    }

    private static async Task<TextBlock> NavigationLabel(GalleryWindow window, NavMenu navigation, string value)
    {
        await WaitUntil(window, () => navigation.GetVisualDescendants().OfType<TextBlock>().Any(label =>
            label.IsEffectivelyVisible && label.Text == value && NavRow(label) is { } row &&
            label.TranslatePoint(new Rect(label.Bounds.Size).Center, window) is { } point &&
            window.InputHitTest(point) is Visual hit && ReferenceEquals(row, NavRow(hit))));
        return Assert.Single(navigation.GetVisualDescendants().OfType<TextBlock>(),
            label => label.IsEffectivelyVisible && label.Text == value);

        static Visual? NavRow(Visual element) => element.GetVisualAncestors().Prepend(element)
            .FirstOrDefault(visual => visual.GetType().Name == "NavMenuItem");
    }

    private static async Task WaitUntil(GalleryWindow window, Func<bool> condition)
    {
        var start = System.Diagnostics.Stopwatch.StartNew();
        while (!condition() && start.Elapsed < TimeSpan.FromSeconds(2))
        {
            await Task.Delay(16, TestContext.Current.CancellationToken);
            Flush(window);
            using var frame = window.CaptureRenderedFrame();
            Assert.NotNull(frame);
        }
        Assert.True(condition());
    }

    [AvaloniaFact]
    public async Task GalleryUsesTheWindowForInputAndCancelsPageOwnedServices()
    {
        var services = new RecordingServices();
        var window = new GalleryWindow(services);
        window.Show();
        try
        {
            Flush(window);
            var scope = window.FindControl<ThemeConfigProvider>("GalleryScope")!;
            var overview = Assert.IsType<OverviewPageView>(window.ActivePage!.FindControl<ContentControl>("OverviewHost")!.Content);
            var image = overview.FindControl<Image>("BannerImage")!;
            Assert.True(image.IsVisible);
            Assert.Equal(2172d, image.Source!.Size.Width);
            Assert.Equal(724d, image.Source.Size.Height);
            var navigation = window.NavigationView.SidebarNavMenu;
            Assert.Equal(NavMenuMode.Inline, navigation.Mode);
            var toggle = window.NavigationView.SidebarHeaderAction;
            var before = navigation.IsInlineCollapsed;
            Click(window, toggle);
            Assert.Equal(!before, navigation.IsInlineCollapsed);
            await Task.Delay(400, TestContext.Current.CancellationToken);
            Flush(window);
            Click(window, toggle);
            Assert.Equal(before, navigation.IsInlineCollapsed);
            window.NavigateToPage("button-group");
            Flush(window);
            var page = window.ActivePage!;
            Assert.Equal("button-group", page.ViewModel!.Page.Slug);
            Assert.False(page.FindControl<ContentControl>("OverviewHost")!.IsVisible);

            await ChangeAppearanceAsync(window, ThemeAppearance.Dark, TestContext.Current.CancellationToken);
            window.SetMotionMode(ArcMotionMode.Reduced);
            Flush(window);
            Assert.Equal(ThemeVariant.Dark, scope.ActualThemeVariant);
            Assert.Equal(ThemeVariant.Dark, window.ActualThemeVariant);
            Assert.Equal(ArcMotionMode.Reduced, ArcMotion.GetMode(navigation));

            var share = Assert.Single(page.GetVisualDescendants().OfType<ButtonGroupItem>(), item => item.Label == "Share");
            Assert.True(share.Focus());
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            Flush(window);
            Assert.Equal("https://uiarc.dev/components/button-group", services.CopiedText);
            Assert.Same(window, services.Owner);

            window.NavigateToPage("start");
            Flush(window);
            Assert.True(services.CopyCancellation.IsCancellationRequested);
            Assert.Equal("start", window.ActivePage!.ViewModel!.Page.Slug);

            var desktop = new GalleryDesktopServices();
            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(
                () => desktop.PickFilesAsync(window, allowMultiple: false, cancelled.Token));
        }
        finally
        {
            window.Close();
        }
    }

    private static void Flush(Avalonia.Controls.Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    internal static async Task ChangeAppearanceAsync(GalleryWindow window, ThemeAppearance appearance, CancellationToken cancellation)
    {
        Assert.True(await window.SelectAppearanceAsync(appearance, cancellation));
        Flush(window);
    }

    private static void Click(GalleryWindow window, Control control)
    {
        var location = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
        window.MouseDown(location, MouseButton.Left);
        window.MouseUp(location, MouseButton.Left);
        Flush(window);
    }

    private sealed class RecordingServices : IGalleryDesktopServices
    {
        private readonly TaskCompletionSource<bool> _copy = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public string? CopiedText { get; private set; }

        public TopLevel? Owner { get; private set; }

        public Uri? OpenedReference { get; private set; }

        public CancellationToken CopyCancellation { get; private set; }

        public Task<bool> CopyTextAsync(TopLevel owner, string text, CancellationToken cancellationToken)
        {
            Owner = owner;
            CopiedText = text;
            CopyCancellation = cancellationToken;
            return _copy.Task.WaitAsync(cancellationToken);
        }

        public Task<IReadOnlyList<IStorageFile>> PickFilesAsync(TopLevel owner, bool allowMultiple, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<IStorageFile>>([]);

        public Task<bool> OpenReferenceAsync(TopLevel owner, Uri reference, CancellationToken cancellationToken)
        {
            OpenedReference = reference;
            return Task.FromResult(true);
        }
    }
}
