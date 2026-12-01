using AtomUI;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Window = AtomUI.Desktop.Controls.Window;
using WindowTitleBar = AtomUI.Desktop.Controls.WindowTitleBar;

namespace ThemeArcGallery;

/// <summary>The Arc workspace using the shared AtomUI Gallery shell and title bar.</summary>
public sealed partial class GalleryWindow : Window
{
    private readonly CancellationTokenSource _lifetime = new();
    private readonly GalleryWorkspaceViewModel _workspace;
    private readonly GalleryShellView _shell;
    private readonly ArcThemeReveal _appearanceReveal;
    private ResourceDictionary? _overlayOverrides;
    private GalleryWindowMenu? _mainMenu;

    internal IGalleryDesktopServices Services { get; }
    internal GalleryWorkspaceViewModel Workspace => _workspace;

    internal string Label(string source) => GalleryShellText.Translate(_workspace, source);
    internal Bitmap Banner { get; }
    internal CancellationToken Lifetime => _lifetime.Token;
    internal GalleryPageView? ActivePage { get; private set; }
    internal ArcGalleryNavigation NavigationView { get; }

    public GalleryWindow() : this(new GalleryDesktopServices())
    {
    }

    public GalleryWindow(IGalleryDesktopServices services)
    {
        ArgumentNullException.ThrowIfNull(services);
        Services = services;
        var configuration = GalleryBaseConfigurationProvider.Current ?? ArcGalleryRoutes.CreateConfiguration();
        _workspace = new GalleryWorkspaceViewModel(configuration);
        InitializeComponent();
        using var source = AssetLoader.Open(new Uri("avares://ThemeArcGallery/Assets/arc-banner.webp"));
        Banner = new Bitmap(source);
        _appearanceReveal = new ArcThemeReveal(GallerySurface, AppearanceSnapshot);
        NavigationView = new ArcGalleryNavigation(configuration, _workspace, NavigateToPage);
        _shell = new GalleryShellView(configuration, NavigationView, _workspace.Router);
        ShellHost.Children.Add(_shell);
        SetMotionMode(ArcMotionMode.Standard);
        NavigateToPage(configuration.DefaultRoute.Value);
    }

    internal void NavigateToPage(string slug)
    {
        _appearanceReveal.Cancel();
        _workspace.Navigation.NavigateToCommand.Execute(slug).Subscribe();
    }

    internal void SetActivePage(GalleryPageView view)
    {
        ActivePage = view;
        if (view.ViewModel is { } route)
        {
            NavigationView.Select(route.Page.Slug);
        }
    }

    protected override WindowTitleBar? NotifyCreateTitleBar(WindowTitleBar? oldTitleBar) =>
        new GalleryWindowTitleBar { Name = "PART_TitleBar" };

    protected override void NotifyConfigureTitleBar(WindowTitleBar titleBar)
    {
        base.NotifyConfigureTitleBar(titleBar);
        if (titleBar is GalleryWindowTitleBar galleryTitleBar)
        {
            _mainMenu ??= new GalleryWindowMenu(this, _workspace);
            galleryTitleBar.Menu = _mainMenu.Menu;
        }
    }

    internal async Task SwitchAppearanceAsync(ArcThemeRevealKind kind, Control trigger, CancellationToken cancellation)
    {
        if (Application.Current?.GetThemeManager() is not { } manager)
        {
            return;
        }

        var appearance = manager.CurrentTheme?.Variant.Appearance == ThemeAppearance.Dark
            ? ThemeAppearance.Light : ThemeAppearance.Dark;
        var selection = manager.CurrentSelection ?? ThemeSelection.Of<ArcLanguage>();
        try
        {
            await _appearanceReveal.PlayAsync(kind, appearance, trigger,
                token => manager.ApplyAsync(selection.WithAppearance(appearance), token), cancellation);
        }
        catch (OperationCanceledException)
        {
        }
    }

    internal async Task<bool> SelectAppearanceAsync(ThemeAppearance? appearance, CancellationToken cancellation)
    {
        if (Application.Current?.GetThemeManager() is not { } manager)
        {
            return false;
        }

        _appearanceReveal.Cancel();
        var current = manager.CurrentSelection ?? ThemeSelection.Of<ArcLanguage>();
        var selection = appearance.HasValue ? current.WithAppearance(appearance.Value) : current.FollowSystemAppearance();
        try
        {
            var result = await manager.ApplyAsync(selection, cancellation);
            return !cancellation.IsCancellationRequested &&
                result.Status is ThemeTransitionStatus.Committed or ThemeTransitionStatus.NoOp;
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            return false;
        }
    }

    internal void SetMotionMode(ArcMotionMode mode)
    {
        ArcMotion.SetMode(GalleryScope, mode);
        InteractionEffect.SetEffect(GalleryScope, mode == ArcMotionMode.Standard ? null : InteractionEffect.None);
        if (_overlayOverrides is not null)
        {
            GalleryScope.Resources.MergedDictionaries.Remove(_overlayOverrides);
        }
        _overlayOverrides = mode == ArcMotionMode.Standard ? null : ArcMotion.CreateOverlayOverrides(mode);
        if (_overlayOverrides is not null)
        {
            GalleryScope.Resources.MergedDictionaries.Add(_overlayOverrides);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _appearanceReveal.Dispose();
        _lifetime.Cancel();
        _mainMenu?.Dispose();
        NavigationView.Dispose();
        _shell.Dispose();
        _workspace.Dispose();
        _lifetime.Dispose();
        Banner.Dispose();
        base.OnClosed(e);
    }
}
