using AtomUI.Theme.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using AtomUI.Toolkits.GalleryBase.Controls.DesignTokens;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using ThemeArcGallery.Features.Buttons;
using Popup = Avalonia.Controls.Primitives.Popup;
using SplitButton = AtomUI.Desktop.Controls.SplitButton;

namespace ThemeArcGallery.ShowCases.SplitButtons;

internal sealed partial class SplitButtonShowcase : UserControl
{
    private readonly Dictionary<ShowCaseItem, string> _titles;
    private SemanticPartPreview? _semanticPreview;

    internal SplitButtonShowcase(GalleryPreviewContext context)
    {
        InitializeComponent();
        CardTheme.Config = new ThemeConfigBuilder()
            .WithControl(ShowCaseItemTokens.Identity, new ControlThemeConfigBuilder()
                .WithToken(nameof(ShowCaseItemToken.CardShadow), "none")
                .Build())
            .Build();
        BasicExample.Content = ToolGroupsShowcase.Split(context);
        ArcExample.Content = CreateArcExample(context);
        SizeExample.Content = CreateSizeExample();
        StateExample.Content = CreateStateExample();
        CommandExample.Content = CreateCommandExample();
        FlyoutExample.Content = CreateFlyoutExample();
        MotionExample.Content = CreateMotionExample();
        _titles = Examples.Children.OfType<ShowCaseItem>().ToDictionary(item => item, item => item.Title);
    }

    internal GalleryShowCaseHeader Header => ShowcaseHeader;
    internal Control Preview => Examples;

    internal void UpdateLanguage(Func<string, string> translate, GalleryPage page)
    {
        ShowcaseHeader.Title = translate(page.Title);
        ShowcaseHeader.Category = translate(ArcGalleryRoutes.CategoryLabel(page.Slug));
        ShowcaseHeader.Description = translate(page.Description);
        foreach (var (item, title) in _titles)
        {
            item.Title = translate(title);
        }
    }

    private void OnSemanticLoaded(object? sender, RoutedEventArgs e)
    {
        if (sender is SemanticPartPreview preview && !ReferenceEquals(_semanticPreview, preview))
        {
            _semanticPreview = preview;
            preview.LayoutUpdated += RefreshSemanticRoots;
            RefreshSemanticRoots(null, EventArgs.Empty);
        }
    }

    private void OnSemanticUnloaded(object? sender, RoutedEventArgs e)
    {
        if (sender is SemanticPartPreview preview)
        {
            preview.LayoutUpdated -= RefreshSemanticRoots;
            preview.AdditionalRoots.Clear();
            _semanticPreview = null;
        }
    }

    private void RefreshSemanticRoots(object? sender, EventArgs e)
    {
        if (_semanticPreview is not { PreviewContent: SplitButton owner } preview)
        {
            return;
        }

        // Popup roots are outside the owner's visual tree. Keep the preview's observation roots in sync.
        var active = new List<Control>();
        if (owner.Flyout?.Popup is { IsOpen: true, Child: Control root })
        {
            active.Add(root);
            active.AddRange(root.GetVisualDescendants().OfType<Popup>()
                .Where(popup => popup.IsOpen).Select(popup => popup.Child).OfType<Control>());
        }

        for (var index = preview.AdditionalRoots.Count - 1; index >= 0; index--)
        {
            if (!active.Contains(preview.AdditionalRoots[index]))
            {
                preview.AdditionalRoots.RemoveAt(index);
            }
        }
        foreach (var popupRoot in active)
        {
            if (!preview.AdditionalRoots.Contains(popupRoot))
            {
                preview.AdditionalRoots.Add(popupRoot);
            }
        }
    }
}
