using AtomUI.DesignLanguages.Arc;
using AtomUI.Media;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TourTokenRule : IControlTokenRule<ArcToken, TourToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TourToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        token.CloseBtnSize          = global.FontSize * global.RelativeLineHeight;

        global.ColorWhite          = global.ColorTextLightSolid;
        var prevTint = ColorUtils.OnBackground(global.ColorTextLightSolid.SetAlphaF(0.15), global.ColorPrimary);
        var nextTint = ColorUtils.OnBackground(global.ColorPrimary.SetAlphaF(0.10), global.ColorWhite);
        token.PrimaryPrevBtnBg      = ColorContrast.FitForeground(prevTint, global.ColorTextLightSolid);
        token.PrimaryNextBtnHoverBg = ColorContrast.FitForeground(nextTint, global.ColorPrimary);
        token.IndicatorSize         = 6;
        token.TourBorderRadius      = overlay.CornerRadius;
        token.TourViewMinWidth      = 200;
        token.TourViewMinHeight     = 120;
        token.HeaderColor           = global.ColorTextHeading;
        token.PopupMarginToAnchor   = global.SpacingXXS;
    }
}
