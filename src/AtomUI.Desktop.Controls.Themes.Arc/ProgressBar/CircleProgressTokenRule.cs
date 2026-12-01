using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class CircleProgressTokenRule : IControlTokenRule<ArcToken, CircleProgressToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<CircleProgressToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CircleProgressTokenCalculator.Calculate(in context, global, token);
    }
}
