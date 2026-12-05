using AtomUI.Theme.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Controls.DesignTokens;
using Avalonia.Controls;

namespace ThemeArcGallery.ShowCases.Catalog;

internal sealed partial class CatalogShowcase : UserControl
{
    internal CatalogShowcase(GalleryPage page, Control preview)
    {
        InitializeComponent();
        CardTheme.Config = new ThemeConfigBuilder()
            .WithControl(ShowCaseItemTokens.Identity, new ControlThemeConfigBuilder()
                .WithToken(nameof(ShowCaseItemToken.CardShadow), "none")
                .Build())
            .Build();
        Example.SourceKey = page.Slug;
        Example.Content = preview;
    }

    internal GalleryShowCaseHeader Header => ShowcaseHeader;

    internal void UpdateLanguage(Func<string, string> translate, GalleryPage page)
    {
        ShowcaseHeader.Title = translate(page.Title);
        ShowcaseHeader.Category = translate(ArcGalleryRoutes.CategoryLabel(page.Slug));
        ShowcaseHeader.Description = translate(page.Description);
        Example.Title = ShowcaseHeader.Title;
    }
}
