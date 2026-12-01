using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class PopupTokenRule : IControlTokenRule<ArcToken, PopupToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<PopupToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        PopupCornerTokenCalculator.Calculate(in context, global, token);

        var popupShadows        = DialogTokenCalculator.WithOutlineRing(overlay.BorderColor, overlay.Shadow);
        token.OverlayHostShadow = popupShadows;
        token.PopupRootShadow   = popupShadows;
        token.MarginToAnchor    = global.UniformlyMarginXXS;
    }
}
