using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class RateTokenRule : IControlTokenRule<ArcToken, RateToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<RateToken> target)
    {
        var global = target.Global;
        var own = target.Own;
        own.StarColor = global.ColorWarning;
        own.StarBg = context.Language.ControlTrack;
        own.StarSize = 24;
        own.StarSizeSM = 20;
        own.StarSizeLG = 28;
        own.StarHoverScale = 1.1;
    }
}
