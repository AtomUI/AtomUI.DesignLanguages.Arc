using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class BorderBeamTokenRule : IControlTokenRule<ArcToken, BorderBeamToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<BorderBeamToken> target)
    {
        var token = target.Own;
        token.BeamSize              = 100d;
        token.BeamOpacity           = 0.90d;
        token.MotionDuration        = TimeSpan.FromSeconds(6);
        token.MaxVisibleStopPercent = 70d;
    }
}
