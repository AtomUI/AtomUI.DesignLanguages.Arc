using AtomUI;
using AtomUI.Controls.Arc;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls.Arc;
using AtomUI.Desktop.Controls.Arc.DesignTokens;
using AtomUI.Theme;
using AtomUI.Theme.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcControlLanguagePackageTests
{
    [AvaloniaFact]
    public void DesktopArcControlsResolveArcValuesInTheirDefaultTemplates()
    {
        var manager = Application.Current!.GetThemeManager()!;
        Assert.Equal(ArcLanguage.LanguageId, Assert.Single(manager.Languages).Id);

        var action = new ActionButton { Label = "Save" };
        var swap = new ActionSwap
        {
            SizeType = SizeType.Small,
            States = { new ActionSwapState { Id = "a", Label = "First" }, new ActionSwapState { Id = "b", Label = "Second" } }
        };
        var segment = new ButtonGroupItem { Label = "List" };
        var copy = new CopyButton { Label = "Copy" };
        var expand = new ExpandingButtonGroupItem { Label = "Like" };
        var floating = new FloatingButtonGroupItem { Label = "Share" };
        var styledCopy = Assert.IsType<CopyButton>(AvaloniaXamlLoader.Load(
            new Uri("avares://ThemeArcGallery.Tests/ArcControlLanguagePackageFixture.axaml")));

        var overrideScope = new ThemeConfigProvider
        {
            Config = new ThemeConfigBuilder()
                .WithControl(CopyButtonTokens.Identity, new ControlThemeConfigBuilder()
                    .WithToken(nameof(CopyButtonToken.ButtonHeight), "45").Build())
                .Build(),
            Child = styledCopy
        };
        var scope = new ThemeConfigProvider
        {
            Child = new StackPanel
            {
                Children =
                {
                    action, swap, new ButtonGroup { Items = { segment } }, copy,
                    new ExpandingButtonGroup { SizeType = ButtonGroupSizeType.Small, Items = { expand } },
                    new FloatingButtonGroup { Items = { floating } }, overrideScope
                }
            }
        };
        var diagnostics = new List<ThemeDiagnostic>();
        scope.ThemeChangeFailed += (_, result) => diagnostics.AddRange(result.Diagnostics);
        overrideScope.ThemeChangeFailed += (_, result) => diagnostics.AddRange(result.Diagnostics);

        SetAppearance(ThemeAppearance.Light);
        using var host = new ArcTestWindow(scope, 1);
        host.Window.Height = 400;
        host.FlushLayout();
        VerifyControls();

        SetAppearance(ThemeAppearance.Dark);
        host.FlushLayout();
        VerifyControls();
        Assert.Empty(diagnostics);

        void SetAppearance(ThemeAppearance appearance) =>
            scope.Config = new ThemeConfigBuilder().WithLanguage(ArcLanguage.LanguageId).WithAppearance(appearance).Build();

        void VerifyControls()
        {
            foreach (var control in new TemplatedControl[] { action, swap, segment, copy, expand, floating, styledCopy })
            {
                Assert.NotNull(control.Template);
                Assert.NotEmpty(control.GetVisualChildren());
                Assert.True(control.Bounds.Height >= control.MinHeight);
            }

            Assert.Equal(44d, action.MinHeight);
            Assert.Equal(32d, swap.MinHeight);
            Assert.Equal(38d, segment.MinHeight);
            Assert.Equal(32d, copy.MinHeight);
            Assert.Equal(28d, expand.MinHeight);
            Assert.Equal(36d, floating.MinHeight);
            Assert.Equal(45d, styledCopy.MinHeight);
            Assert.Equal(7, FindGlyph(styledCopy).ZIndex);
            Assert.Equal(0, FindGlyph(copy).ZIndex);
        }
    }

    private static Grid FindGlyph(CopyButton button) =>
        Assert.Single(button.GetVisualDescendants().OfType<Grid>(), grid => grid.Classes.Contains("semantic-glyph"));
}
