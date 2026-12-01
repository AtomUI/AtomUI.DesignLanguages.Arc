using AtomUI.Icons.AntDesign;
using AtomUI.Toolkits.GalleryBase.Configuration;
using ReactiveUI;
using ThemeArcGallery.ShowCases.SplitButtons;

namespace ThemeArcGallery;

internal static class ArcGalleryRoutes
{
    internal static GalleryBaseConfiguration CreateConfiguration()
    {
        var options = new GalleryBaseOptions();
        Configure(options);
        return options.BuildConfiguration();
    }

    internal static void Configure(GalleryBaseOptions options)
    {
        options.Branding.AppName = "AtomUI Arc Gallery";
        options.Branding.Logo = "avares://ThemeArcGallery/Assets/atomui-arc.svg";
        options.Branding.VersionText = typeof(AtomUI.DesignLanguages.Arc.ArcLanguage).Assembly.GetName().Version?.ToString(3);
        options.Branding.Links.Add(new GalleryLink("Website", "https://www.atomui.net",
            (Func<Avalonia.Controls.PathIcon>)(() => new GlobalOutlined())));
        options.Branding.Links.Add(new GalleryLink("Gitee", "https://gitee.com/chinware/AtomUI",
            (Func<Avalonia.Controls.PathIcon>)(() => new GiteeOutlined())));
        options.Branding.Links.Add(new GalleryLink("GitHub", "https://github.com/chinware/atomui",
            (Func<Avalonia.Controls.PathIcon>)(() => new GithubOutlined())));
        options.Shell.SidebarWidth = 280;
        options.SourceCodeDisplay.IsEnabled = true;
        options.SourceCodeDisplay.SnippetProvider = new SplitButtonCodeSnippets();
        options.Navigation.DefaultRoute = "start";
        options.Navigation.DefaultOpenKeys.Add("Components");
        options.Navigation.AddPage("start", "Overview", (Func<Avalonia.Controls.PathIcon>)(() => new HomeOutlined()));
        options.Navigation.AddPage("community", "Community", (Func<Avalonia.Controls.PathIcon>)(() => new TeamOutlined()));
        var components = options.Navigation.AddGroup("Components", "Components",
            (Func<Avalonia.Controls.PathIcon>)(() => new AppstoreOutlined()));
        var groups = new Dictionary<string, AtomUI.Toolkits.GalleryBase.Navigation.GalleryNavigationGroupBuilder>
        {
            ["General"] = components.AddGroup("General", "General", (Func<Avalonia.Controls.PathIcon>)(() => new ControlOutlined())),
            ["Layout"] = components.AddGroup("Layout", "Layout", (Func<Avalonia.Controls.PathIcon>)(() => new LayoutOutlined())),
            ["Navigation"] = components.AddGroup("Navigation", "Navigation", (Func<Avalonia.Controls.PathIcon>)(() => new MenuOutlined())),
            ["DataEntry"] = components.AddGroup("DataEntry", "Data Entry", (Func<Avalonia.Controls.PathIcon>)(() => new FormOutlined())),
            ["DataDisplay"] = components.AddGroup("DataDisplay", "Data Display", (Func<Avalonia.Controls.PathIcon>)(() => new DatabaseOutlined())),
            ["Feedback"] = components.AddGroup("Feedback", "Feedback", (Func<Avalonia.Controls.PathIcon>)(() => new BellOutlined())),
            ["Other"] = components.AddGroup("Other", "Other", (Func<Avalonia.Controls.PathIcon>)(() => new BlockOutlined()))
        };
        foreach (var page in GalleryCatalog.Find(null))
        {
            options.Routes.Map<ArcGalleryPageRoute, GalleryPageView>(page.Slug, screen => new ArcGalleryPageRoute(screen, page));
            if (page.Slug is not ("start" or "community"))
            {
                groups[Category(page.Slug)].AddPage(page.Slug, page.Title);
            }
        }
    }

    internal static string CategoryLabel(string slug) => Category(slug) switch
    {
        "DataDisplay" => "Data Display",
        "DataEntry" => "Data Entry",
        var label => label
    };

    internal static string Category(string slug) => slug switch
    {
        "accordion" or "resizable-panels" or "scroll-area" or "expandable-text" or "expandable-card" or
            "in-view-title" or "site-footer" or "hero-section" or "cta-section" => "Layout",
        "breadcrumb" or "tabs" or "dropdown-menu" or "context-menu" or "user-menu" or "pagination" or "command-palette" or
            "site-header" => "Navigation",
        "input" or "textarea" or "number-field" or "password-field" or "search-field" or "tag-input" or
            "inline-edit" or "expanding-search" or "password-strength" or "phone-input" or "money-input" or
            "scrub-input" or "shortcut-recorder" or "select" or "combobox" or "multi-select" or "morph-select" or
            "chip-group" or "checkbox" or "switch" or "radio-group" or "segmented-control" or "rating" or
            "radio-cards" or "toggle-group" or "date-picker" or "date-range-picker" or "time-picker" or "slider" or
            "elastic-slider" or "range-histogram-slider" or "ruler-slider" or "mention-input" or "rich-text-editor" or
            "signature-pad" or "billing-toggle" or "color-picker" or "file-dropzone" or "file-upload" or "otp-input" or
            "signup-form" or "sign-in" or "login-centered" or "contact-section" or "newsletter-signup" => "DataEntry",
        "avatar" or "avatar-group" or "badge" or "card" or "empty-state" or "reactions" or "calendar" or "tree-view" or
            "filter-toolbar" or "sortable-data-table" or "tree-table" or "code-block" or "json-viewer" or
            "animated-counter" or "metric-card" or "countdown" or "sparkline" or "gauge" or "bar-chart" or
            "activity-heatmap" or "line-chart" or "donut-chart" or "streamgraph" or "brush-chart" or "ridgeline" or
            "treemap" or "waffle-chart" or "slope-chart" or "reorderable-list" or "image-compare" or "carousel" or
            "card-stack" or "timeline" or "chat-thread" or "comment-thread" or "plan-comparison" or "changelog-feed" or
            "page-header" or "empty-states" or "comparison-table" or "logo-marquee" or "stats-band" or "faq-section" or
            "blog-grid" => "DataDisplay",
        "dialog" or "drawer" or "popover" or "tooltip" or "bottom-sheet" or "hover-card" or "alert" or "toast" or
            "progress" or "skeleton" or "toast-stack" or "usage-meter" or "onboarding-checklist" or "stepper" or
            "cookie-consent" or "announcement-bar" or "notification-center" => "Feedback",
        "theme-switch" or "theme-switch-eclipse" or "theme-switch-split" or "theme-switch-rise" or
            "arc-foundation" or "arc-motion-tokens" or "desktop-layout" or "desktop-selection" or "desktop-feedback" or
            "desktop-content" => "Other",
        _ => "General"
    };
}

internal sealed class ArcGalleryPageRoute(IScreen hostScreen, GalleryPage page) : ReactiveObject, IRoutableViewModel
{
    public string UrlPathSegment => Page.Slug;
    public IScreen HostScreen { get; } = hostScreen;
    public GalleryPage Page { get; } = page;
}
