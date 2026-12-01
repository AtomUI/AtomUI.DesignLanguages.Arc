using AtomUI.Media;
using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MenuTokenRule : IControlTokenRule<ArcToken, MenuToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MenuToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var lang   = context.Language;

        MenuPopupTokenCalculator.Calculate(in context, global, token);

        token.TopLevelItemBg         = Colors.Transparent;
        token.TopLevelItemHoverBg    = lang.SurfaceMuted;
        token.TopLevelItemSelectedBg = lang.ControlOnSubtle;
        token.TopLevelItemSelectedColor = ColorContrast.OnSurface(global.ColorText,
            token.TopLevelItemSelectedBg, global.ColorBgContainer);

        token.TopLevelItemColor         = global.ColorText;
        token.TopLevelItemHoverColor    = global.ColorText;

        token.TopLevelItemBorderRadiusSM = global.BorderRadiusSM;
        token.TopLevelItemBorderRadius   = global.BorderRadius;
        token.TopLevelItemBorderRadiusLG = global.BorderRadius;

        token.TopLevelItemFontSize   = global.FontSize;
        token.TopLevelItemFontSizeSM = global.FontSizeSM;
        token.TopLevelItemFontSizeLG = global.FontSizeLG;

        token.TopLevelItemLineHeight   = global.FontHeight;
        token.TopLevelItemLineHeightSM = global.FontHeightSM;
        token.TopLevelItemLineHeightLG = global.FontHeightLG;

        token.TopLevelItemPaddingSM = new Thickness(
            global.UniformlyPaddingXXS,
            Math.Max((global.ControlHeightSM - token.TopLevelItemLineHeightSM) / 2, 0));
        token.TopLevelItemPadding = new Thickness(
            global.UniformlyPaddingXS,
            Math.Max((global.ControlHeight - token.TopLevelItemLineHeight) / 2, 0));
        token.TopLevelItemPaddingLG = new Thickness(
            global.UniformlyPaddingSM,
            Math.Max((global.ControlHeightLG - token.TopLevelItemLineHeightLG) / 2, 0));

        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;
    }
}
