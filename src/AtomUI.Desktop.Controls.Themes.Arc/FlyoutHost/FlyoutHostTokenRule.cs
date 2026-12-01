using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class FlyoutHostTokenRule : IControlTokenRule<ArcToken, FlyoutHostToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<FlyoutHostToken> target)
    {
        var token   = target.Own;
        var global  = target.Global;
        var overlay = ArcOverlayValues.From(context.Language, global);

        token.MarginToAnchor    = global.UniformlyMarginXXS;
        token.OverlayHostShadow = overlay.Shadow;
        token.PopupRootShadow   = overlay.Shadow;
        token.HorizontalOffset  = global.UniformlyMarginXS;
        token.VerticalOffset    = global.UniformlyMarginXS;
    }
}
