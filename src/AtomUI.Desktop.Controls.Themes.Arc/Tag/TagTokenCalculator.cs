using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TagTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractTagToken token)
    {
        token.TagFontSize          = global.FontSizeSM;
        token.TagFontWeight        = FontWeight.Normal;
        token.TagLineHeight        = global.FontHeightSM;
        token.TagIconSize          = global.IconSizeXS;
        token.TagPadding           = new Thickness(Math.Max(4, global.SizeXS - 2), 1);
        token.TagTextPaddingInline = new Thickness(global.UniformlyPaddingXXS, 0);
    }
}
