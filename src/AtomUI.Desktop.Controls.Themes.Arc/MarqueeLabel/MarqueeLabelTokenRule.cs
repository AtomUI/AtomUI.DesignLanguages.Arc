using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class MarqueeLabelTokenRule : IControlTokenRule<ArcToken, MarqueeLabelToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<MarqueeLabelToken> target)
    {
        var token = target.Own;
        token.CycleSpace   = 200;
        token.DefaultSpeed = 150;
    }
}
