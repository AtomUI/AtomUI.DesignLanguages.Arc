using AtomUI.DesignLanguages.Arc;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Arc;

[ControlTokenRule]
internal sealed class StatisticTokenRule : IControlTokenRule<ArcToken, StatisticToken>
{
    public void Apply(in TokenEvaluationContext<ArcToken> context, ControlTokenTarget<StatisticToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        StatisticTokenCalculator.Calculate(in context, global, token);
    }
}
