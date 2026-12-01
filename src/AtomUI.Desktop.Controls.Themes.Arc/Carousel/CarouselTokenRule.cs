using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CarouselTokenRule : IControlTokenRule<ArcToken, CarouselToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CarouselToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        token.IndicatorActiveWidth = 24;
        token.ArrowSize            = 16;
        token.ArrowOffset          = global.SpacingXS;
        token.ArrowOpacity         = 0.35;
        token.IndicatorWidth       = 16;
        token.IndicatorHeight      = 3;
        token.IndicatorGap         = global.UniformlyMarginXS;
        token.PaginationOffset     = global.SpacingSM;
    }
}
