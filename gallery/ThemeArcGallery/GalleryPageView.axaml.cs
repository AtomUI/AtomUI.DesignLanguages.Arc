using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AtomUI.Toolkits.GalleryBase.Shell;
using AtomUI.Toolkits.GalleryBase.Configuration;
using AtomUI.Toolkits.GalleryBase.Controls;
using ReactiveUI;
using ThemeArcGallery.Features.Community;
using ThemeArcGallery.Features.Overview;
using ThemeArcGallery.ShowCases.ButtonGroups;
using ThemeArcGallery.ShowCases.Catalog;
using ThemeArcGallery.ShowCases.SplitButtons;

namespace ThemeArcGallery;

internal sealed partial class GalleryPageView : UserControl, IViewFor<ArcGalleryPageRoute>
{
    // GalleryBase uses 28 DIP side insets with the Arc size unit. Leave room for the adjacent tags.
    public static FuncValueConverter<double, double> ShowcaseTitleWidth { get; } = new(width =>
    {
        var contentWidth = width - 56;
        return contentWidth > 0 ? contentWidth - Math.Min(170, contentWidth * 0.40) : double.PositiveInfinity;
    });

    private CancellationTokenSource? _work;
    private GalleryWindow? _window;
    private string? _lastServiceStatus;

    public GalleryPageView()
    {
        InitializeComponent();
        CopyCodeButton.Click += async (_, _) =>
        {
            if (ViewModel is { Page: var page })
            {
                var code = CodeTabs.SelectedIndex == 1 ? page.CSharp : page.Axaml;
                await CopyAsync(code);
            }
        };
    }

    public ArcGalleryPageRoute? ViewModel { get; set; }

    internal SplitButtonShowcase? SplitButtonShowcase { get; private set; }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (ArcGalleryPageRoute?)value;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (TopLevel.GetTopLevel(this) is not GalleryWindow window || ViewModel is not { Page: var page })
        {
            return;
        }

        _work = CancellationTokenSource.CreateLinkedTokenSource(window.Lifetime);
        _window = window;
        _window.Workspace.PropertyChanged += OnLanguageChanged;
        var preview = page.Preview?.Invoke(new GalleryPreviewContext(window, window.Services, _work.Token));
        if (page.UseShowCaseItem && preview is not null)
        {
            var showcase = new CatalogShowcase(page, preview);
            ConfigureShowcaseMetadata(page, showcase.Header);
            preview = showcase;
        }
        var isOverview = page.Slug == "start";
        var isCommunity = page.Slug == "community";
        SplitButtonShowcase = preview as SplitButtonShowcase;
        var hasDedicatedShowcase = SplitButtonShowcase is not null || preview is ButtonGroupShowcase or CatalogShowcase;
        ExampleScroll.IsVisible = !isOverview && !isCommunity && !hasDedicatedShowcase;
        DedicatedShowcaseHost.IsVisible = hasDedicatedShowcase;
        OverviewHost.IsVisible = isOverview;
        CommunityHost.IsVisible = isCommunity;
        if (isOverview)
        {
            OverviewHost.Content = new OverviewPageView(window.Banner, preview, CopyAsync, OpenReferenceAsync);
        }
        else if (isCommunity)
        {
            CommunityHost.Content = new CommunityPageView();
        }
        else if (hasDedicatedShowcase)
        {
            DedicatedShowcaseHost.Content = new GalleryShowCaseCodeDrawerHost(
                GalleryBaseConfigurationProvider.Current ?? ArcGalleryRoutes.CreateConfiguration())
            {
                PageContent = preview
            };
        }
        else
        {
            ConfigureExample(page, preview);
        }
        UpdateLanguage();
        window.SetActivePage(this);
    }

    private void ConfigureExample(GalleryPage page, Control? preview)
    {
        ConfigureShowcaseMetadata(page, ShowcaseHeader);
        PagePreview.Content = preview;
        PagePreview.IsVisible = preview is not null;
        AxamlTab.IsVisible = !string.IsNullOrWhiteSpace(page.Axaml);
        CSharpTab.IsVisible = !string.IsNullOrWhiteSpace(page.CSharp);
        CodePanel.IsVisible = AxamlTab.IsVisible || CSharpTab.IsVisible;
        AxamlCode.Text = page.Axaml;
        CSharpCode.Text = page.CSharp;
        CodeTabs.SelectedIndex = AxamlTab.IsVisible ? 0 : 1;
    }

    private static void ConfigureShowcaseMetadata(GalleryPage page, GalleryShowCaseHeader header)
    {
        // Pages that cover several controls can share a namespace or package without sharing a base class.
        var control = page.Controls.Count == 1
            ? page.Controls[0]
            : page.Controls.FirstOrDefault(type => type.Name.Equals(page.Title, StringComparison.OrdinalIgnoreCase));
        var types = control is null ? page.Controls : [control];
        header.Namespace = SharedValue(types.Select(type => type.Namespace));
        header.Package = SharedValue(types.Select(type => type.Assembly.GetName().Name switch
        {
            "Avalonia.Base" or "Avalonia.Controls" => "Avalonia",
            "ThemeArcGallery" => null,
            var package => package
        }));
        header.BaseClass = control is not null && typeof(Control).IsAssignableFrom(control)
            ? control.BaseType?.Name
            : null;

        static string? SharedValue(IEnumerable<string?> values)
        {
            var distinct = values.Distinct().Take(2).ToArray();
            return distinct.Length == 1 ? distinct[0] : null;
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (_window is not null)
        {
            _window.Workspace.PropertyChanged -= OnLanguageChanged;
            _window = null;
        }
        _work?.Cancel();
        _work?.Dispose();
        _work = null;
        SplitButtonShowcase = null;
        base.OnDetachedFromVisualTree(e);

        // Descendant controls close their popups during visual detachment. Clearing
        // logical content here can re-evaluate popup placement before that cleanup.
        Dispatcher.UIThread.Post(ClearDetachedContent);
    }

    private void ClearDetachedContent()
    {
        if (this.IsAttachedToVisualTree())
        {
            return;
        }

        OverviewHost.Content = null;
        CommunityHost.Content = null;
        DedicatedShowcaseHost.Content = null;
        PagePreview.Content = null;
    }

    private Task CopyAsync(string text) =>
        UseServiceAsync((window, token) => window.Services.CopyTextAsync(window, text, token), "Copied", "Clipboard unavailable");

    private Task OpenReferenceAsync(Uri reference) =>
        UseServiceAsync((window, token) => window.Services.OpenReferenceAsync(window, reference, token), string.Empty, "Reference unavailable");

    private async Task UseServiceAsync(Func<GalleryWindow, CancellationToken, Task<bool>> useService, string success, string failure)
    {
        if (TopLevel.GetTopLevel(this) is not GalleryWindow window || _work is null)
        {
            return;
        }
        var cancellation = _work.Token;
        try
        {
            var completed = await useService(window, cancellation);
            if (!cancellation.IsCancellationRequested)
            {
                _lastServiceStatus = completed ? success : failure;
                UpdateServiceStatus(window);
            }
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        catch (Exception)
        {
            if (!cancellation.IsCancellationRequested)
            {
                _lastServiceStatus = failure;
                UpdateServiceStatus(window);
            }
        }
    }

    private void OnLanguageChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs args)
    {
        if (args.PropertyName is nameof(GalleryWorkspaceViewModel.IsZhCN) or nameof(GalleryWorkspaceViewModel.IsZhTW) or
            nameof(GalleryWorkspaceViewModel.IsPtBR) or nameof(GalleryWorkspaceViewModel.IsEnUS))
        {
            UpdateLanguage();
        }
    }

    private void UpdateLanguage()
    {
        if (_window is not { } window || ViewModel is not { Page: var page })
        {
            return;
        }
        if (OverviewHost.Content is OverviewPageView overview)
        {
            overview.UpdateLanguage(window.Label);
        }
        else if (CommunityHost.Content is CommunityPageView community)
        {
            community.UpdateLanguage(window.Label);
        }
        else if (SplitButtonShowcase is { } splitButton)
        {
            splitButton.UpdateLanguage(window.Label, page);
        }
        else if (DedicatedShowcaseHost.Content is GalleryShowCaseCodeDrawerHost { PageContent: ButtonGroupShowcase buttonGroup })
        {
            buttonGroup.UpdateLanguage(window.Label, page);
        }
        else if (DedicatedShowcaseHost.Content is GalleryShowCaseCodeDrawerHost { PageContent: CatalogShowcase showcase })
        {
            showcase.UpdateLanguage(window.Label, page);
        }
        else
        {
            ShowcaseHeader.Title = window.Label(page.Title);
            ShowcaseHeader.Category = window.Label(ArcGalleryRoutes.CategoryLabel(page.Slug));
            ShowcaseHeader.Description = window.Label(page.Description);
            CodeHeading.Text = window.Label("Example code");
            CopyCodeButton.Content = window.Label("Copy code");
        }
        UpdateServiceStatus(window);
    }

    private void UpdateServiceStatus(GalleryWindow window)
    {
        var status = string.IsNullOrEmpty(_lastServiceStatus) ? null : window.Label(_lastServiceStatus);
        if (OverviewHost.Content is OverviewPageView overview)
        {
            overview.UpdateServiceStatus(status);
        }
        else
        {
            ServiceStatus.Text = status;
        }
    }
}
