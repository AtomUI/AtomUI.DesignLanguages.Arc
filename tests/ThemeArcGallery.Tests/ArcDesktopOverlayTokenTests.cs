using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopOverlayTokenTests
{
    [Fact]
    public void OverlayFamilyHasAConcreteRuleForEachPlannedTerminal()
    {
        Type[] expected =
        [
            typeof(AdornerLayerToken), typeof(DialogToken), typeof(DrawerToken), typeof(FlyoutHostToken),
            typeof(MenuFlyoutPresenterToken), typeof(TreeViewFlyoutPresenterToken), typeof(ContextMenuToken),
            typeof(MenuItemGroupToken), typeof(MenuToken), typeof(MessageCardToken), typeof(MessageBoxToken),
            typeof(NotificationCardToken), typeof(PopupToken), typeof(PopupConfirmToken),
            typeof(ArrowDecoratedBoxToken), typeof(ToolTipToken), typeof(TourToken), typeof(WindowToken),
            typeof(WindowTitleBarButtonToken), typeof(WindowTitleBarToggleButtonToken), typeof(WindowTitleBarToken)
        ];
        foreach (var token in expected)
        {
            ArcDesktopTokenTestFixture.FindRule(token);
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void WindowAndOverlaySurfacesUseEachAppearancesEffectiveValues(ThemeAppearance appearance)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);

        var window = ArcDesktopTokenTestFixture.Evaluate<WindowToken>(in context, global);
        Assert.Equal(new CornerRadius(34), window.CornerRadius);
        Assert.Equal(global.ColorBgContainer, window.DefaultBackground);
        Assert.Equal(arc.BorderStrong, window.FrameBorderActive);
        Assert.Equal(arc.BorderSubtle, window.FrameBorderInactive);
        var dialog = ArcDesktopTokenTestFixture.Evaluate<DialogToken>(in context, global);
        Assert.Equal(global.ColorBgElevated, dialog.ContentBg);
        var menu = ArcDesktopTokenTestFixture.Evaluate<MenuFlyoutPresenterToken>(in context, global);
        Assert.Equal(36d, menu.ItemHeight);
        Assert.Equal(arc.SurfaceMuted, menu.ItemHoverBg);
        Assert.Equal(global.ColorBgElevated, menu.MenuPopupBgColor);
        var tooltip = ArcDesktopTokenTestFixture.Evaluate<ToolTipToken>(in context, global);
        Assert.Equal(240d, tooltip.ToolTipMaxWidth);
        Assert.Equal(global.ColorText, tooltip.ToolTipBackground);
        Assert.Equal(global.ColorBgLayout, tooltip.ToolTipColor);
    }
}
