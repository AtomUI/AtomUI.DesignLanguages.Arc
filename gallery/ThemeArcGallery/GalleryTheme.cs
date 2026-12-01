using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Desktop.Controls.Themes.Arc;
using AtomUI.Localization;
using AtomUI.Toolkits.GalleryBase;
using Avalonia;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace ThemeArcGallery;

/// <summary>Configures the same desktop and Arc registration for every Gallery host.</summary>
public static class GalleryTheme
{
    public static AppBuilder UseGalleryRouting(this AppBuilder builder) =>
        builder.UseReactiveUI(reactive =>
            reactive.ConfigureViewLocator(locator => locator.Map<ArcGalleryPageRoute, GalleryPageView>(() => new GalleryPageView())));

    public static void Configure(IAtomUIBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        builder.UseLanguages(LanguageTags.EnUS, [LanguageTags.EnUS, LanguageTags.ZhCN, LanguageTags.ZhTW, LanguageTags.PtBR]);
        builder.UseDesktopControls();
        builder.UseDesktopArcControls();
        builder.UseDesktopColorPicker();
        builder.UseDesktopDataGrid();
        builder.UseGalleryBase(ArcGalleryRoutes.Configure);
        builder.UseArc(language => language.AddDesktopColorPicker().AddDesktopDataGrid());
        builder.WithInitialDesignLanguage<ArcLanguage>();
    }
}
