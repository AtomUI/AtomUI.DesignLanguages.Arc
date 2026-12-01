using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TreeViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractTreeViewToken token)
    {
        TreePresentationLayerTokenCalculator.Calculate(in context, global, token);
        token.DragIndicatorLineWidth = global.LineWidthBold;
    }
}
