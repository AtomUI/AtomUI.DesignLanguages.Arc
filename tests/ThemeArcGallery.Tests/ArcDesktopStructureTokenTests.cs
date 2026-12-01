using AtomUI.DesignLanguages.Arc;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia.Media;
using Xunit;

namespace ThemeArcGallery.Tests;

public sealed class ArcDesktopStructureTokenTests
{
    [Fact]
    public void StructuralFamilyHasAConcreteRuleForEachPlannedTerminal()
    {
        Type[] expected =
        [
            typeof(BreadcrumbToken), typeof(CollapseToken), typeof(ExpanderToken), typeof(GroupBoxToken),
            typeof(ListBoxToken), typeof(ListViewToken), typeof(NavMenuToken), typeof(PaginationToken),
            typeof(SimplePaginationToken), typeof(ScrollViewerToken), typeof(SeparatorToken), typeof(SplitterToken),
            typeof(SplitViewToken), typeof(StepsToken), typeof(CardTabControlToken), typeof(TabControlToken),
            typeof(CardTabStripToken), typeof(TabStripToken), typeof(ListTransferToken), typeof(TransferListViewToken),
            typeof(TransferTreeViewToken), typeof(TreeTransferToken), typeof(TreeViewToken)
        ];
        foreach (var token in expected)
        {
            ArcDesktopTokenTestFixture.FindRule(token);
        }
    }

    [Theory]
    [InlineData(ThemeAppearance.Light)]
    [InlineData(ThemeAppearance.Dark)]
    public void TreeNavigationAndScrollThumbsFollowTheArcRoles(ThemeAppearance appearance)
    {
        var language = new ArcLanguage();
        var variant = new DesignVariant(language.Axes.DefaultStyle, appearance, DesignDensity.Default, DesignIdiom.Desktop);
        var global = new DesignToken();
        var arc = new ArcToken();
        language.DefineSeeds(in variant, global, arc);
        global.ColorPrimary = ArcAccents.GetSeed(ArcAccent.Violet);
        language.DeriveLanguage(in variant, global, arc);
        var context = new TokenEvaluationContext<ArcToken>(variant, arc);
        language.DeriveGlobal(in context, global);

        var tree = ArcDesktopTokenTestFixture.Evaluate<TreeViewToken>(in context, global);
        Assert.Equal(36d, tree.HeaderHeight);
        Assert.Equal(arc.ControlOnSubtle, tree.NodeSelectedBg);
        Assert.Equal(arc.SurfaceMuted, tree.NodeHoverBg);
        var nav = ArcDesktopTokenTestFixture.Evaluate<NavMenuToken>(in context, global);
        Assert.Equal(36d, nav.ItemHeight);
        Assert.Equal(global.ColorBgElevated, nav.MenuPopupBg);
        Assert.Equal(arc.ControlOnSubtle, nav.ItemSelectedBg);

        var tab = ArcDesktopTokenTestFixture.Evaluate<TabStripToken>(in context, global);
        Assert.Equal(FontWeight.Medium, tab.TitleFontWeight);
        Assert.Equal(global.ColorPrimaryText, tab.InkBarColor);
        var scroll = ArcDesktopTokenTestFixture.Evaluate<ScrollViewerToken>(in context, global);
        Assert.Equal((5d, 7d), (scroll.LiteModeThumbThickness, scroll.NormalModeThumbThickness));
        Assert.Equal((global.ColorText.R, global.ColorText.G, global.ColorText.B),
                     (scroll.ThumbBg.R, scroll.ThumbBg.G, scroll.ThumbBg.B));
        Assert.True(scroll.ThumbBg.A < scroll.ThumbHoverBg.A);
        Assert.Equal(scroll.ThumbHoverBg, scroll.ThumbActiveBg);
    }
}
