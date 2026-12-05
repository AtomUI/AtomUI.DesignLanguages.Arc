using System.Text.RegularExpressions;
using ArcDesktopExamples;
using AtomUI;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using Xunit;
using Button = AtomUI.Desktop.Controls.Button;
using TextBlock = Avalonia.Controls.TextBlock;

namespace ThemeArcGallery.Tests;

public sealed class GalleryIndexTests
{
    [Fact]
    public void EveryReferenceAndDesktopRoleCanBeFound()
    {
        var references = ReadIdentities("arc-coverage.md", @"^\| \[([a-z0-9-]+)\]\(https?://[^)]*registry/");
        Assert.Equal(145, references.Length);
        foreach (var identity in references)
        {
            var page = Assert.Single(GalleryCatalog.Find(identity), page => page.Slug == identity);
            Assert.NotNull(page.Reference);
            Assert.NotNull(page.Preview);
            Assert.True(!string.IsNullOrWhiteSpace(page.Axaml) || !string.IsNullOrWhiteSpace(page.CSharp), identity);
        }

        var roles = ReadIdentities("atomui-tokens.md", @"^\| ([A-Z][\w/]+) \| \[");
        Assert.NotEmpty(roles);
        Assert.DoesNotContain(roles, role => GalleryCatalog.Find(role).Count == 0);
    }

    [AvaloniaFact]
    public async Task EveryArcReferenceRendersThroughTheSharedGalleryRoute()
    {
        using var scene = new GalleryScenario("start");
        foreach (var identity in ReadIdentities("arc-coverage.md", @"^\| \[([a-z0-9-]+)\]\(https?://[^)]*registry/"))
        {
            scene.Window.NavigateToPage(identity);
            scene.Flush();
            await scene.Until(() => scene.Window.ActivePage?.ViewModel?.Page.Slug == identity);
            var page = scene.Window.ActivePage!;
            var showcase = page.GetVisualDescendants().OfType<GalleryShowCaseHost>().SingleOrDefault();
            var header = showcase?.Header as GalleryShowCaseHeader ?? page.FindControl<GalleryShowCaseHeader>("ShowcaseHeader")!;
            Assert.True(header.IsEffectivelyVisible && header.Bounds.Height > 0, identity);
            Assert.Equal(scene.Window.Label(page.ViewModel!.Page.Title), header.Title);
            var preview = showcase?.GetVisualDescendants().OfType<ShowCasePanel>().SingleOrDefault() as Control
                ?? page.FindControl<ContentControl>("PagePreview")!;
            Assert.True(preview.IsEffectivelyVisible && preview.Bounds.Width > 0 && preview.Bounds.Height > 0, identity);
            Assert.Null(page.FindControl<Button>("ReferenceButton"));
            Assert.True(showcase is null
                ? page.FindControl<Button>("CopyCodeButton")!.IsEffectivelyVisible
                : preview.GetVisualDescendants().OfType<Control>()
                    .Any(button => button.Name == "PART_ShowSourceButton" && button.IsEffectivelyVisible), identity);
            using var frame = scene.Window.CaptureRenderedFrame();
            Assert.True(frame is { PixelSize.Width: > 800, PixelSize.Height: > 600 }, identity);
        }
    }

    [AvaloniaFact]
    public async Task OverviewSearchRoutesByNativeControlUsingTheKeyboard()
    {
        using var scene = new GalleryScenario("start");
        scene.Click(Command(scene, "Search Gallery"));
        await scene.Until(() => scene.Window.GetVisualDescendants().OfType<SearchEdit>().Any(edit => edit.IsKeyboardFocusWithin));
        scene.Type("AtomUI.Desktop.Controls.TreeSelect");
        scene.Press(PhysicalKey.Enter);
        await scene.Until(() => scene.Window.ActivePage?.ViewModel?.Page.Slug == "desktop-selection");
        Assert.Single(scene.Controls<TreeSelect>());
    }

    [AvaloniaTheory]
    [InlineData("button", "<atom:Button ")]
    [InlineData("action-button", "<atom:ActionButton ")]
    public async Task CatalogButtonPagesUseAFullRowShowcaseAndTheStandardSourceDrawer(string route, string sourceMarkup)
    {
        using var scene = new GalleryScenario(route);
        var item = Assert.Single(scene.Controls<ShowCaseItem>());
        var masonry = Assert.Single(item.GetVisualAncestors().OfType<ShowCaseMasonryPanel>());
        Assert.True(item.IsOccupyEntireRow);
        Assert.Equal(masonry.Bounds.Width, item.Bounds.Width, precision: 1);
        var source = Assert.Single(item.GetVisualDescendants().OfType<Control>(),
            button => button.Name == "PART_ShowSourceButton");
        source.BringIntoView();
        scene.Flush();
        scene.Click(source);
        await scene.Until(() => scene.Controls<Drawer>().Any(drawer => drawer.IsOpen && drawer.Title == item.Title));
        var content = Assert.IsAssignableFrom<Control>(Assert.Single(scene.Controls<Drawer>(), drawer => drawer.IsOpen).Content);
        await scene.Until(() => content.GetVisualDescendants().OfType<GalleryCodeViewer>()
            .Any(viewer => viewer.CodeText?.Contains(sourceMarkup, StringComparison.Ordinal) == true));
    }

    [AvaloniaTheory]
    [InlineData("desktop-layout")]
    [InlineData("desktop-selection")]
    [InlineData("desktop-feedback")]
    [InlineData("desktop-content")]
    public void DesktopRolePreviewsHostTheirDeclaredControls(string route)
    {
        using var scene = new GalleryScenario(route);
        var descendants = scene.Controls<Control>().ToArray();
        Assert.Single(descendants.OfType<GalleryShowCaseHeader>());
        foreach (var type in scene.Window.ActivePage!.ViewModel!.Page.Controls)
        {
            Assert.Contains(descendants, type.IsInstanceOfType);
        }
    }

    [AvaloniaFact]
    public async Task ShowcaseHeaderKeepsLongTitlesAndTagsWithinANarrowWindow()
    {
        using var scene = new GalleryScenario("desktop-selection", width: 600);
        var header = Assert.Single(scene.Controls<GalleryShowCaseHeader>());
        var title = Assert.Single(header.GetVisualDescendants().OfType<TextBlock>(), item => item.Text == header.Title);
        await scene.Until(() => title.Bounds.Height > 40);
        AssertFits(title);
        var tags = header.GetVisualDescendants().OfType<Tag>().Where(tag => tag.IsEffectivelyVisible).ToArray();
        Assert.Equal(2, tags.Length);
        Assert.All(tags, AssertFits);

        void AssertFits(Control control)
        {
            Assert.True(control.Bounds.Width > 0);
            var right = control.TranslatePoint(new Point(control.Bounds.Width, 0), scene.Window)!.Value.X;
            Assert.InRange(right, 0, scene.Window.ClientSize.Width);
        }
    }

    [AvaloniaFact]
    public async Task FoundationResolvesLiveAppearanceAndAccentAndMotionHonorsItsScope()
    {
        using var scene = new GalleryScenario("arc-foundation");
        var window = scene.Window;
        var cancellation = TestContext.Current.CancellationToken;
        var manager = Avalonia.Application.Current!.GetThemeManager()!;
        var original = manager.CurrentSelection!;
        try
        {
            await GalleryShellTests.ChangeAppearanceAsync(window, ThemeAppearance.Light, cancellation);
            scene.Click(Command(scene, "Neutral"));
            var layout = ColorOf(scene, SharedTokenKind.ColorBgLayout);
            var info = ColorOf(scene, SharedTokenKind.ColorInfo);
            scene.Click(Command(scene, "Violet"));
            await scene.Until(() => ColorOf(scene, SharedTokenKind.ColorPrimary) == ArcAccents.GetSeed(ArcAccent.Violet));
            Assert.Equal(info, ColorOf(scene, SharedTokenKind.ColorInfo));
            scene.Click(Command(scene, "Dark"));
            await scene.Until(() => ColorOf(scene, SharedTokenKind.ColorBgLayout) != layout);

            window.NavigateToPage("arc-motion-tokens");
            scene.Flush();
            var motion = Assert.Single(scene.Controls<ArcMotionText>());
            var modes = Assert.Single(scene.Controls<Segmented>());
            scene.Click(Command(scene, "Replay text reveal"));
            Assert.True(motion.IsPlaying);
            modes.SelectedIndex = 1;
            scene.Flush();
            Assert.Equal(ArcMotionMode.Reduced, ArcMotion.GetMode(motion));
            await scene.Until(() => !motion.IsPlaying);
            modes.SelectedIndex = 2;
            scene.Flush();
            scene.Click(Command(scene, "Replay text reveal"));
            Assert.Equal(ArcMotionMode.Off, ArcMotion.GetMode(motion));
            Assert.False(motion.IsPlaying);
        }
        finally
        {
            await manager.ApplyAsync(original, cancellation);
        }
    }

    [AvaloniaTheory]
    [InlineData("zh-CN", "示例代码", "Arc 设计令牌")]
    [InlineData("zh-TW", "範例程式碼", "Arc 設計令牌")]
    [InlineData("pt-BR", "Código de exemplo", "Tokens de design do Arc")]
    public async Task LanguageUpdatesTheActivePageChrome(string tag, string heading, string title)
    {
        using var scene = new GalleryScenario("arc-foundation");
        try
        {
            var workspace = scene.Window.Workspace;
            using var selectLanguage = tag switch
            {
                "zh-CN" => workspace.SwitchToZhCNCommand.Execute().Subscribe(),
                "zh-TW" => workspace.SwitchToZhTWCommand.Execute().Subscribe(),
                "pt-BR" => workspace.SwitchToPtBRCommand.Execute().Subscribe(),
                _ => throw new ArgumentOutOfRangeException(nameof(tag))
            };
            await scene.Until(() => scene.Window.ActivePage!.FindControl<TextBlock>("CodeHeading")!.Text == heading);
            Assert.True(scene.Shows(title));
        }
        finally
        {
            using var selectLanguage = scene.Window.Workspace.SwitchToEnUSCommand.Execute().Subscribe();
            await scene.Until(() => scene.Window.ActivePage!.FindControl<TextBlock>("CodeHeading")!.Text == "Example code");
        }
    }

    private static Color ColorOf(GalleryScenario scene, SharedTokenKind key) =>
        Assert.IsAssignableFrom<ISolidColorBrush>(Assert.Single(scene.Controls<Border>(), border => border.Name == key.ToString()).Background).Color;

    private static Button Command(GalleryScenario scene, string label) =>
        Assert.Single(scene.Controls<Button>(), button => Equals(button.Content, label));

    private static string[] ReadIdentities(string resource, string pattern)
    {
        using var stream = typeof(GalleryIndexTests).Assembly.GetManifestResourceStream(resource)!;
        using var reader = new StreamReader(stream);
        return Regex.Matches(reader.ReadToEnd(), pattern, RegexOptions.Multiline).Select(row => row.Groups[1].Value).Distinct().ToArray();
    }
}
