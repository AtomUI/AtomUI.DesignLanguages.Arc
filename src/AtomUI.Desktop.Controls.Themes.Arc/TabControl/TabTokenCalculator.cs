using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

internal static class TabTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<ArcToken> context, DesignToken global, AbstractTabToken token)
    {
        var shadowAlpha = context.Variant.IsDark ? 0.24 : 0.08;
        var shadowColor = ColorUtils.FromRgbF(shadowAlpha, 0, 0, 0);

        token.TitleFontSize                  = global.FontSize;
        token.TitleFontSizeLG                = global.FontSizeLG;
        token.TitleFontSizeSM                = global.FontSizeSM;
        token.TitleFontWeight                = FontWeight.Medium;
        token.HorizontalItemMargin           = new Thickness();
        token.ItemColor                      = global.ColorTextTertiary;
        token.ItemHoverColor                 = global.ColorText;
        token.ItemSelectedColor              = global.ColorPrimaryTextActive;
        token.ItemIconMargin                 = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.MenuIndicatorPaddingHorizontal = new Thickness(global.UniformlyPaddingXS, 0, 0, 0);
        token.MenuIndicatorPaddingVertical   = new Thickness(0, global.UniformlyPaddingXS, 0, 0);
        token.BoxShadowTabsOverflowLeft      = new BoxShadows(new BoxShadow
        {
            OffsetX = 10,
            Blur    = 8,
            Spread  = -8,
            Color   = shadowColor
        });
        token.BoxShadowTabsOverflowRight = new BoxShadows(new BoxShadow
        {
            OffsetX = -10,
            Blur    = 8,
            Spread  = -8,
            Color   = shadowColor
        });
        token.BoxShadowTabsOverflowTop = new BoxShadows(new BoxShadow
        {
            OffsetY = 10,
            Blur    = 8,
            Spread  = -8,
            Color   = shadowColor
        });
        token.BoxShadowTabsOverflowBottom = new BoxShadows(new BoxShadow
        {
            OffsetY = -10,
            Blur    = 8,
            Spread  = -8,
            Color   = shadowColor
        });
        token.CloseIconMargin = new Thickness(global.UniformlyMarginXXS, 0, 0, 0);
    }
}
