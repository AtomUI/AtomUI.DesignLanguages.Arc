using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TreePresentationTokenCalculator
{
    internal static (
        double HeaderHeight,
        Color NodeHoverBg,
        Color NodeSelectedBg,
        Color NodeSelectedColor,
        Thickness TreeItemMargin,
        Thickness TreeItemHeaderPadding,
        Thickness TreeItemHeaderMargin,
        Thickness TreeNodeSwitcherMargin,
        Thickness TreeNodeIconMargin,
        Color FilterHighlightColor)
        Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global)
    {

        var rowHeight = global.ControlHeightSM;
        return (
            rowHeight,
            context.Language.SurfaceMuted,
            context.Language.ControlOnSubtle,
            global.ColorText,
            new Thickness(0, 0, 0, 1),
            new Thickness(global.UniformlyPaddingXS, 0),
            new Thickness(global.UniformlyMarginXXS, 0, 0, 0),
            new Thickness(0, 0, global.UniformlyPaddingXXS, 0),
            new Thickness(global.UniformlyPaddingXXS, 0, 0, 0),
            global.ColorPrimary);
    }
}
