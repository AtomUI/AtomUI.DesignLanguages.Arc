using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CardTokenRule : IControlTokenRule<ArcToken, CardToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CardToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        global.ColorBgContainer = context.Language.Surface;
        global.BorderRadiusLG = new CornerRadius(context.Language.PanelRadius);

        token.HeaderBg         = Colors.Transparent;
        token.HeaderFontSizeLG = global.FontSizeLG;
        token.HeaderFontSize   = global.FontSize;
        token.HeaderFontSizeSM = global.FontSizeSM;

        token.HeaderHeightLG   = global.FontHeightLG + global.UniformlyPadding * 1.5;
        token.HeaderHeight     = global.FontHeight + global.UniformlyPaddingXS * 2;
        token.HeaderHeightSM   = global.FontHeightSM + global.UniformlyPaddingXXS * 2;
        token.ActionsBg        = global.ColorBgContainer;
        token.ActionsSpacing   = global.SpacingSM;
        token.TabsMarginBottom = new Thickness(0, 0, 0, -global.UniformlyPadding - global.LineWidth);
        token.ExtraColor       = global.ColorTextSecondary;

        token.BodyPaddingLG = global.PaddingLG;
        token.BodyPadding   = global.Padding;
        token.BodyPaddingSM = global.PaddingSM;

        token.HeaderPaddingLG = new Thickness(global.UniformlyPaddingLG, 0);
        token.HeaderPadding   = new Thickness(global.UniformlyPadding, 0);
        token.HeaderPaddingSM = new Thickness(global.UniformlyPaddingSM, 0);

        token.CardShadows = global.BoxShadowsSecondary;
        token.RestingShadows       = global.BoxShadows;
        token.CardGridHoverShadows = token.CardShadows;

        token.CardHeadPadding     = global.Padding;
        token.CardPaddingBase     = global.PaddingLG;
        token.CardActionsIconSize = global.IconSizeSM;
        token.CardGridItemShadows = new BoxShadows();
    }
}
