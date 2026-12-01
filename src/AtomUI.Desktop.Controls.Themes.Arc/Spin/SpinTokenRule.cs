using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class SpinTokenRule : IControlTokenRule<ArcToken, SpinToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<SpinToken> target)
    {
        var token           = target.Own;
        var global          = target.Global;
        var controlHeightLG = global.ControlHeightLG;
        var controlHeight   = global.ControlHeight;
        var indicatorSize   = controlHeightLG / 2;
        var indicatorSizeSM = controlHeightLG * 0.35;
        var indicatorSizeLG = controlHeight;

        token.IndicatorDuration = TimeSpan.FromMilliseconds(880);
        token.DotSize           = ((indicatorSize - global.UniformlyMarginXXS / 2) / 2) * 0.75;
        token.DotSizeLG         = ((indicatorSizeLG - global.UniformlyMarginXXS) / 2) * 0.75;
        token.DotSizeSM         = ((indicatorSizeSM - global.UniformlyMarginXXS / 2) / 2) * 0.75;
        token.IndicatorSize     = indicatorSize + 2;
        token.IndicatorSizeSM   = indicatorSizeSM + 1;
        token.IndicatorSizeLG   = indicatorSizeLG + 4;
    }
}
