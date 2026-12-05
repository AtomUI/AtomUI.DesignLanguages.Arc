using AtomUI.Toolkits.GalleryBase.SourceCode;
using ThemeArcGallery.ShowCases.ButtonGroups;
using ThemeArcGallery.ShowCases.Catalog;
using ThemeArcGallery.ShowCases.SplitButtons;

namespace ThemeArcGallery.ShowCases;

internal sealed class ArcShowCaseCodeSnippets : IShowCaseCodeSnippetProvider
{
    private readonly SplitButtonCodeSnippets _splitButtons = new();

    public bool TryGetSnippetGroup(ShowCaseCodeSnippetKey key, out ShowCaseCodeSnippetGroup group)
    {
        if (key.PanelKey == "Examples" && FindCatalogPage(key) is { } page)
        {
            group = new ShowCaseCodeSnippetGroup(page.Title,
            [
                new ShowCaseCodeSnippet("AXAML", "xml", page.Axaml, null, 0, 0),
                new ShowCaseCodeSnippet("C#", "csharp", page.CSharp, null, 0, 0)
            ]);
            return true;
        }

        return _splitButtons.TryGetSnippetGroup(key, out group);
    }

    private static GalleryPage? FindCatalogPage(ShowCaseCodeSnippetKey key)
    {
        if (key.ViewTypeName == typeof(CatalogShowcase).FullName && key.SourceKey is { } slug)
        {
            return GalleryCatalog.Find(slug).FirstOrDefault(page => page.UseShowCaseItem && page.Slug == slug);
        }

        if (key.ViewTypeName == typeof(ButtonGroupShowcase).FullName && key.SourceKey == "reference")
        {
            return GalleryCatalog.Find("button-group").Single(page => page.Slug == "button-group");
        }

        return null;
    }
}
