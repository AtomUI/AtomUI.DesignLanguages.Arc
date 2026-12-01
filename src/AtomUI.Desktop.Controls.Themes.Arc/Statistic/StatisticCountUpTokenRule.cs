using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class StatisticCountUpTokenRule : IControlTokenRule<ArcToken, StatisticCountUpToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<StatisticCountUpToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticValueTokenCalculator.Calculate(in context, global, token);
    }
}
