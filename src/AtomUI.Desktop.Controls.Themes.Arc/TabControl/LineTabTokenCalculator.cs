using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class LineTabTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractLineTabToken token)
    {
        TabTokenCalculator.Calculate(in context, global, token);

        global.ColorBgTextHover       = context.Language.SurfaceMuted;
        token.InkBarColor             = global.ColorPrimaryText;
        token.InkBarThickness         = global.LineWidthFocus;
        token.HorizontalItemGutter    = global.SpacingXXS;
        token.HorizontalItemPadding   = new Thickness(global.SizeSM, global.SizeXS);
        token.HorizontalItemPaddingLG = new Thickness(global.Size, global.SizeXS);
        token.HorizontalItemPaddingSM = new Thickness(0, global.SizeXS);
        token.VerticalItemGutter      = global.SpacingXXS;
    }
}
