using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class ListViewTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractListViewToken token)
    {

        token.ItemColor         = global.ColorText;
        token.ItemHoverColor    = global.ColorText;

        token.ItemBgColor         = global.ColorTransparent;
        token.ItemHoverBgColor    = context.Language.SurfaceMuted;
        token.ItemSelectedBgColor = context.Language.ControlOnSubtle;
        token.ItemSelectedColor = ColorContrast.OnSurface(global.ColorText,
            token.ItemSelectedBgColor, global.ColorBgContainer);

        token.ItemDisabledColor = global.ColorTextDisabled;

        token.ItemPaddingLG = new Thickness(global.UniformlyPaddingSM, 0);
        token.ItemPadding   = new Thickness(global.UniformlyPaddingXS, 0);
        token.ItemPaddingSM = new Thickness(global.UniformlyPaddingXXS, 0);

        token.ContentPadding   = new Thickness(0);
        token.ItemMargin       = new Thickness(0);
        token.GroupHeaderColor = global.ColorTextTertiary;
    }
}
