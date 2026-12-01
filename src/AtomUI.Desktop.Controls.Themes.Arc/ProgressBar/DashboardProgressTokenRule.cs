using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class DashboardProgressTokenRule : IControlTokenRule<ArcToken, DashboardProgressToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<DashboardProgressToken> target)
    {
        var token  = target.Own;
        var global = target.Global;

        CircleProgressTokenCalculator.Calculate(in context, global, token);
    }
}
