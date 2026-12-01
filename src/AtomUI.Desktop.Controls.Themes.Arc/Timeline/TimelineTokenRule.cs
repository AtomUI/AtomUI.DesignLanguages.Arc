using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class TimelineTokenRule : IControlTokenRule<ArcToken, TimelineToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<TimelineToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        token.IndicatorTailColor      = global.ColorBorderSecondary;
        token.IndicatorTailWidth      = global.LineWidthBold;
        token.IndicatorDotBorderWidth = global.LineWidth * 2;
        token.ItemPaddingBottom       = new Thickness(0, 0, 0, global.UniformlyPadding);
        token.ItemPaddingBottomLG     = token.ItemPaddingBottom * 2;

        token.IndicatorStartModeMargin  = new Thickness(0, 0, global.UniformlyMarginSM, 0);
        token.IndicatorEndModeMargin    = new Thickness(global.UniformlyMarginSM, 0, 0, 0);
        token.IndicatorMiddleModeMargin = new Thickness(global.UniformlyMarginSM, 0);

        token.IndicatorSize    = global.SizeSM;
        token.IndicatorDotSize = 8;
    }
}
