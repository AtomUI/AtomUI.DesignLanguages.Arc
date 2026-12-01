using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TreePresentationLayerTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractTreePresentationToken token)
    {
        var presentation = TreePresentationTokenCalculator.Calculate(in context, global);

        token.HeaderHeight           = presentation.HeaderHeight;
        token.NodeHoverBg            = presentation.NodeHoverBg;
        token.NodeSelectedBg         = presentation.NodeSelectedBg;
        token.NodeSelectedColor = ColorContrast.OnSurface(presentation.NodeSelectedColor,
            token.NodeSelectedBg, global.ColorBgContainer);
        token.TreeItemMargin         = presentation.TreeItemMargin;
        token.TreeItemHeaderPadding  = presentation.TreeItemHeaderPadding;
        token.TreeItemHeaderMargin   = presentation.TreeItemHeaderMargin;
        token.TreeNodeSwitcherMargin = presentation.TreeNodeSwitcherMargin;
        token.TreeNodeIconMargin     = presentation.TreeNodeIconMargin;
        token.FilterHighlightColor   = presentation.FilterHighlightColor;
    }
}
